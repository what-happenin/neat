using AutoMapper;
using Core.Constants;
using Core.Enums;
using Core.Extensions;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using DataAccess.Database;
using Contracts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Services.Modules.System
{
    /// <summary>
    /// 站点频道接口实现
    /// </summary>
    public class SiteChannelService(AppDbContext context, ICacheService cacheService,
        IEnumerable<IChannelMenuProvisioner> menuProvisioners, IUserService userService, IMapper mapper)
        : BaseService(context, cacheService), ISiteChannelService
    {
        private readonly IChannelMenuProvisioner? _menuProvisioner = menuProvisioners.FirstOrDefault();
        private readonly IUserService _userService = userService;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// 添加频道(含菜单导航)
        /// </summary>
        public async Task<SiteChannels> AddAsync(SiteChannelsEditDto modelDto)
        {
            //连接数据库

            if (modelDto.Name == null)
            {
                throw new ResponseException($"频道英文名称不能为空");
            }
            //检查频道名称是否重复(同一点站点频道名不能重复)
            if (await _context.Set<SiteChannels>().FirstOrDefaultAsync(
                x => x.SiteId == modelDto.SiteId
                && x.Name != null
                && x.Name.ToLower().Equals(modelDto.Name.ToLower())) != null)
            {
                throw new ResponseException($"频道名称[{modelDto.Name}]已重复", ErrorCode.RepeatField);
            }
            //检查站点信息是否正确
            if (await _context.Set<Sites>().FirstOrDefaultAsync(x => x.Id == modelDto.SiteId) == null)
            {
                throw new ResponseException($"站点不存在或已删除");
            }
            //映射成实体
            var model = _mapper.Map<SiteChannels>(modelDto);
            model.CreatedBy = _userService.GetUserName();
            model.CreatedTime = DateTime.Now;

            //开启事务
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    //1.添加频道
                    await _context.Set<SiteChannels>().AddAsync(model);
                    await SaveAsync();
                    //2.由内容侧同步频道菜单（未接入内容模块时跳过）
                    if (_menuProvisioner != null)
                    {
                        await _menuProvisioner.ProvisionAsync(model);
                    }
                    //提交事务
                    await transaction.CommitAsync();
                }
                catch
                {
                    //回滚事务
                    await transaction.RollbackAsync();
                    throw new ResponseException("保存频道时发生意外错误");
                }
            }

            //删除频道和菜单缓存
            await RemoveCacheAsync<SiteChannels>();
            await RemoveCacheAsync<ManagerMenus>();

            return model;
        }

        /// <summary>
        /// 修改一条记录
        /// </summary>
        public async Task<bool> UpdateAsync(int id, SiteChannelsEditDto modelDto)
        {
            //连接数据库

            //检查数据是否存在
            var model = await _context.Set<SiteChannels>().Include(x => x.Fields).FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new ResponseException($"数据不存在或已删除");

            //频道名称不可更改
            if (model.Name != modelDto.Name)
            {
                throw new ResponseException($"频道名称不可更改", ErrorCode.ParamError);
            }
            //所属站点不可更改
            if (model.SiteId != modelDto.SiteId)
            {
                throw new ResponseException($"所属站点不可更改", ErrorCode.ParamError);
            }
            //将DTO映射到源数据,修改站点信息
            _mapper.Map(modelDto, model);
            _context.Set<SiteChannels>().Update(model);
            //由内容侧同步菜单显示名（未接入内容模块时跳过）
            if (_menuProvisioner != null)
            {
                await _menuProvisioner.SyncAsync(model);
            }
            //保存到数据库
            var result = await SaveAsync();

            //删除频道和菜单缓存
            if (result)
            {
                await RemoveCacheAsync<SiteChannels>(true);
                await RemoveCacheAsync<ManagerMenus>(true);
            }

            return result;
        }

        /// <summary>
        /// 删除频道(含扩展字段及菜单)
        /// </summary>
        public async Task<bool> DeleteAsync(Expression<Func<SiteChannels, bool>> funcWhere)
        {
            //连接数据库

            var list = await _context.Set<SiteChannels>()
                .Include(x => x.Fields).Where(funcWhere).ToListAsync();
            if (list == null)
            {
                return false;
            }

            foreach (var modelt in list)
            {
                //删除菜单
                var navModel = await _context.Set<ManagerMenus>().FirstOrDefaultAsync(x => x.ChannelId == modelt.Id);
                if (navModel != null)
                {
                    _context.Set<ManagerMenus>().Remove(navModel);
                }
                //加入追踪列表
                _context.Set<SiteChannels>().Attach(modelt);
            }
            //删除频道
            _context.Set<SiteChannels>().RemoveRange(list);
            //一次保存到数据库
            var result = await SaveAsync();

            //删除频道和菜单缓存
            if (result)
            {
                await RemoveCacheAsync<SiteChannels>(true);
                await RemoveCacheAsync<ManagerMenus>(true);
            }

            return result;
        }

    }
}
