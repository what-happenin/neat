using System.Linq.Expressions;
using Core.Models;
using Domain.Abstractions.Dtos;
using Domain.Dtos.System;
using Domain.Entities.System;

namespace Contracts.Modules.System
{
    /// <summary>
    /// 字典服务接口（两级字典：类型 DictType + 数据 DictData）
    /// </summary>
    public interface IDictService
    {
        // ---------- 字典类型 CRUD ----------

        /// <summary>
        /// 分页查询字典类型（名称/编码模糊 + 状态筛选）
        /// </summary>
        Task<PaginationList<DictTypeDto>> GetTypePageAsync(PageParameter pageParam, DictTypeParameter searchParam);

        /// <summary>
        /// 按 ID 查询字典类型详情
        /// </summary>
        Task<DictTypeDto> GetTypeByIdAsync(int id);

        /// <summary>
        /// 新增字典类型（编码唯一校验）
        /// </summary>
        Task<DictTypeDto> AddTypeAsync(DictTypeReqDto reqDto);

        /// <summary>
        /// 更新字典类型（编码唯一校验，排除自身）
        /// </summary>
        Task UpdateTypeAsync(int id, DictTypeReqDto reqDto);

        /// <summary>
        /// 删除字典类型（有数据时拒绝删除，需先清数据）
        /// </summary>
        Task DeleteTypeAsync(Expression<Func<DictType, bool>> funcWhere);

        /// <summary>
        /// 批量删除字典类型（一次事务：任一类型下有数据则整批拒绝，保证 all-or-nothing）
        /// </summary>
        Task DeleteTypeBatchAsync(IEnumerable<int> ids);

        // ---------- 字典数据 CRUD ----------

        /// <summary>
        /// 分页查询字典数据（按类型码过滤 + 标签模糊 + 状态筛选）
        /// </summary>
        Task<PaginationList<DictDataDto>> GetDataPageAsync(PageParameter pageParam, DictDataParameter searchParam);

        /// <summary>
        /// 按 ID 查询字典数据详情
        /// </summary>
        Task<DictDataDto> GetDataByIdAsync(int id);

        /// <summary>
        /// 新增字典数据（同类型下 value 唯一校验）
        /// </summary>
        Task<DictDataDto> AddDataAsync(DictDataReqDto reqDto);

        /// <summary>
        /// 更新字典数据（value 唯一校验，排除自身）
        /// </summary>
        Task UpdateDataAsync(int id, DictDataReqDto reqDto);

        /// <summary>
        /// 删除字典数据
        /// </summary>
        Task DeleteDataAsync(Expression<Func<DictData, bool>> funcWhere);

        /// <summary>
        /// 批量删除字典数据（一次事务，all-or-nothing）
        /// </summary>
        Task DeleteDataBatchAsync(IEnumerable<int> ids);

        // ---------- 公共查询（业务页下拉/标签） ----------

        /// <summary>
        /// 按类型码取选项列表（仅启用类型 + 启用数据，按排序升序；类型不存在或停用返回空）
        /// </summary>
        Task<List<DictOptionDto>> GetOptionsAsync(string typeCode);

        /// <summary>
        /// 按多个类型码批量取选项列表（缺省/停用类型不到结果 key；一次查询聚合，避免 N+1）
        /// </summary>
        Task<Dictionary<string, List<DictOptionDto>>> GetOptionsBatchAsync(IEnumerable<string> typeCodes);
    }
}