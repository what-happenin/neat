using AutoMapper;
using Core.Extensions;
using Core.Exceptions;
using Core.Infrastructure.Security.Crypto;
using Core.Infrastructure.Security.OpenApi;
using DataAccess.Extensions;
using Contracts.Modules.System;
using Microsoft.EntityFrameworkCore;
using Server.Core.Infrastructure.Localization.Abstractions;
using System.Linq.Expressions;
using Microsoft.AspNetCore.JsonPatch;
using System.ComponentModel.DataAnnotations;

using DataAccess.Repositories;
using Core.Models;

namespace Services.Modules.System
{
    /// <summary>
    /// 开放平台客户端服务实现
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 负责开放平台客户端凭据（AppKey/AppSecret）的管理
    /// 2. 严禁引用 L1 业务模块
    /// 3. AppSecret 落库前经 <see cref="OpenApiSecretProtector"/> 对称加密；
    ///    明文只在创建/重置接口经 CreatedSecret 返回一次，详情/列表永不回显。
    /// </remarks>
    public class OpenApiClientService : IOpenApiClientService
    {
        private readonly IMapper _mapper;
        private readonly ITextProvider _textProvider;
        private readonly OpenApiSecretProtector _protector;
        private readonly Repository _repository;
        private const string DefaultSortOrder = "SortOrder,-Id";

        public OpenApiClientService(IMapper mapper, ITextProvider textProvider, OpenApiSecretProtector protector, Repository repository)
        {
            _mapper = mapper;
            _textProvider = textProvider;
            _protector = protector;
            _repository = repository;
        }

        /// <summary>
        /// 获取客户端列表（可筛选）
        /// </summary>
        public async Task<IEnumerable<OpenApiClientDto>> GetListAsync(OpenApiClientParameter searchParam)
        {
            var query = _repository.Query<OpenApiClient>().ApplyFilters(searchParam);

            // 默认排序
            query = LinqExtensions.OrderByBatch(query, DefaultSortOrder);

            var list = await query.ToListAsync();
            return _mapper.Map<IEnumerable<OpenApiClientDto>>(list);
        }

        /// <summary>
        /// 分页获取客户端列表（对象化查询参数）
        /// </summary>
        public async Task<PaginationList<OpenApiClientDto>> GetPageAsync(PageParameter pageParam, OpenApiClientParameter searchParam)
        {
            var query = _repository.Query<OpenApiClient>().ApplyFilters(searchParam);

            // 排序
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : DefaultSortOrder;
            query = LinqExtensions.OrderByBatch(query, orderBy);

            var page = await PaginationList<OpenApiClient>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);
            var dtoItems = _mapper.Map<List<OpenApiClientDto>>(page.Items);
            return PaginationList<OpenApiClientDto>.Create(page.PageIndex, page.PageSize, page.TotalCount, dtoItems);
        }

        /// <summary>
        /// 客户端下拉/选择（轻量，不分页，受 limit 约束）
        /// </summary>
        public async Task<OptionsResult<OptionDto>> GetOptionsAsync(OpenApiClientParameter searchParam)
        {
            var q = _repository.Query<OpenApiClient>().ApplyFilters(searchParam);

            // 排序与数量限制（多取 1 条用于判断 HasMore）
            q = LinqExtensions.OrderByBatch(q, DefaultSortOrder);
            var finalLimit = Math.Min(Math.Max(searchParam.Limit, 1), 100);
            var take = finalLimit + 1;

            var rows = await q.Select(static a => new OptionDto { Id = a.Id, Name = a.Name })
                              .Take(take)
                              .AsNoTracking()
                              .ToListAsync();

            var hasMore = rows.Count > finalLimit;
            var items = hasMore ? rows.Take(rows.Count - 1).ToList() : rows;

            return new OptionsResult<OptionDto>
            {
                Items = items,
                HasMore = hasMore
            };
        }

        /// <summary>
        /// 根据ID获取客户端详情
        /// </summary>
        public async Task<OpenApiClientDto> GetByIdAsync(long id)
        {
            var app = await _repository.QueryAsync<OpenApiClient>(q => q.Id == id)
                     ?? throw new ResponseException(_textProvider.Get("System.OpenApiClient.NotFound", id));
            return _mapper.Map<OpenApiClientDto>(app);
        }

        /// <summary>
        /// 新增客户端：AppSecret 留空自动生成；落库前 AES-GCM 加密，明文仅经 CreatedSecret 返回一次
        /// </summary>
        public async Task<OpenApiClientDto> AddAsync(OpenApiClientReqDto reqDto)
        {
            if (await _repository.ExistsAsync<OpenApiClient>(x => x.AppKey == reqDto.AppKey))
            {
                throw new ResponseException(_textProvider.Get("System.OpenApiClient.AppKeyExists"));
            }

            var secret = string.IsNullOrWhiteSpace(reqDto.AppSecret)
                ? OpenApiSecretProtector.GenerateSecret()
                : reqDto.AppSecret;

            var entity = _mapper.Map<OpenApiClient>(reqDto);
            entity.AppSecret = _protector.Encrypt(secret);
            await _repository.AddAsync(entity);

            // 同步动态限流额度缓存：新增后限流中间件即可读到该客户端额度
            OpenApiRateLimitCache.Set(entity.AppKey, entity.RateLimitPerMinute);

            var dto = _mapper.Map<OpenApiClientDto>(entity);
            dto.CreatedSecret = secret;
            return dto;
        }

        /// <summary>
        /// 按ID更新客户端（AppKey 与 AppSecret 均锁定不可改，仅更新其它配置字段）
        /// </summary>
        public async Task<bool> UpdateAsync(long id, OpenApiClientReqDto reqDto)
        {
            if (await _repository.ExistsAsync<OpenApiClient>(x => x.AppKey == reqDto.AppKey && x.Id != id))
            {
                throw new ResponseException(_textProvider.Get("System.OpenApiClient.AppKeyExists"));
            }

            var model = await _repository.QueryAsync<OpenApiClient>(q => q.Id == id)
                        ?? throw new ResponseException(_textProvider.Get("System.OpenApiClient.NotFound", id));

            // 凭据锁定：AppKey 是签名身份凭据、AppSecret 仅可经重置流程更换，编辑一律不触碰
            var lockedAppKey = model.AppKey;
            var lockedAppSecret = model.AppSecret;
            _mapper.Map(reqDto, model);
            model.AppKey = lockedAppKey;
            model.AppSecret = lockedAppSecret;

            var result = await _repository.SaveAsync();
            if (result)
            {
                await _repository.RemoveCacheAsync<OpenApiClient>(true);
            }
            // 编辑可能调整了 RateLimitPerMinute，移除限流额度缓存强制回源
            OpenApiRateLimitCache.Remove(model.AppKey);
            return result;
        }

        /// <summary>
        /// 局部更新客户端（JSON Patch；AppKey / AppSecret 路径拒绝修改）
        /// </summary>
        public async Task<bool> PatchAsync(long id, JsonPatchDocument<OpenApiClientReqDto> patchDoc)
        {
            var model = await _repository.QueryAsync<OpenApiClient>(q => q.Id == id)
                     ?? throw new ResponseException(_textProvider.Get("System.OpenApiClient.NotFound", id));

            // 凭据路径（/appkey、/appsecret）不允许出现在 patch 操作中，直接拒绝
            var forbidden = patchDoc.Operations.Any(op =>
                !string.IsNullOrWhiteSpace(op.path)
                && (op.path.Contains("appkey", StringComparison.OrdinalIgnoreCase)
                    || op.path.Contains("appsecret", StringComparison.OrdinalIgnoreCase)));
            if (forbidden)
            {
                throw new ResponseException(_textProvider.Get("System.OpenApiClient.SecretLocked"));
            }

            var dtoToPatch = _mapper.Map<OpenApiClientReqDto>(model);
            var lockedAppSecret = model.AppSecret;
            patchDoc.ApplyTo(dtoToPatch);

            var validationContext = new ValidationContext(dtoToPatch);
            var validationResults = new List<ValidationResult>();
            if (!Validator.TryValidateObject(dtoToPatch, validationContext, validationResults, true))
            {
                var errors = string.Join("; ", validationResults.Select(r => r.ErrorMessage));
                throw new ResponseException(errors);
            }

            var lockedAppKey = model.AppKey;
            _mapper.Map(dtoToPatch, model);
            model.AppKey = lockedAppKey;
            model.AppSecret = lockedAppSecret;

            var result = await _repository.SaveAsync();
            if (result)
            {
                await _repository.RemoveCacheAsync<OpenApiClient>(true);
            }
            // Patch 可能调整了 RateLimitPerMinute，移除限流额度缓存强制回源
            OpenApiRateLimitCache.Remove(model.AppKey);
            return result;
        }

        /// <summary>
        /// 根据条件删除客户端（物理删除/硬删）
        /// 注意：本方法将直接从数据库中移除记录，不保留删除标记。
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<OpenApiClient, bool>> funcWhere)
        {
            var list = await _repository.Query<OpenApiClient>().Where(funcWhere).ToListAsync();
            if (!list.Any())
            {
                return false;
            }

            await _repository.DeleteRangeAsync(list, autoSave: false);
            var result = await _repository.SaveAsync();
            if (result)
            {
                await _repository.RemoveCacheAsync<OpenApiClient>(true);
            }
            return result;
        }

        /// <summary>
        /// 重置客户端密钥：重新生成并 AES-GCM 加密写库，明文仅经 CreatedSecret 返回一次
        /// </summary>
        public async Task<OpenApiClientDto> ResetSecretAsync(long id)
        {
            var model = await _repository.QueryAsync<OpenApiClient>(q => q.Id == id)
                     ?? throw new ResponseException(_textProvider.Get("System.OpenApiClient.NotFound", id));

            var secret = OpenApiSecretProtector.GenerateSecret();
            model.AppSecret = _protector.Encrypt(secret);

            var result = await _repository.SaveAsync();
            if (result)
            {
                await _repository.RemoveCacheAsync<OpenApiClient>(true);
            }

            var dto = _mapper.Map<OpenApiClientDto>(model);
            dto.CreatedSecret = secret;
            return dto;
        }

        /// <summary>
        /// 取启用客户端的加密集身份（解密后明文密钥 + 权限声明），供开放接口 V3 验签使用
        /// </summary>
        /// <remarks>客户端不存在 / 未启用 / 无法解密（历史明文或密钥不匹配）时 AppSecret 返回 null，调用方按"凭据无效"处理。</remarks>
        public async Task<OpenApiClientSecretResult?> GetActiveClientSecretByAppKeyAsync(string appKey)
        {
            var client = await _repository.Query<OpenApiClient>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.AppKey == appKey && x.IsActive);
            if (client == null)
            {
                return null;
            }

            // 验签查询已定位到客户端，顺带把动态限流额度写入内存缓存，
            // 供限流中间件同步读取（策略回调为同步委托，无法 await 查库），避免每请求重复查库。
            OpenApiRateLimitCache.Set(client.AppKey, client.RateLimitPerMinute);

            return new OpenApiClientSecretResult
            {
                Id = client.Id,
                AppSecret = _protector.Decrypt(client.AppSecret),
                Scope = client.Permissions
            };
        }
    }
}
