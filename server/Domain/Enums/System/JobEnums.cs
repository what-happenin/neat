using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.System;

namespace Domain.Enums.System
{
    /// <summary>
    /// 任务状态：
    /// - Pending：待处理（任务已创建但尚未开始执行）
    /// - Running：进行中（任务正在由后台处理器执行）
    /// - Succeeded：全部成功（所有 JobItem 成功或任务整体判定成功）
    /// - Failed：全部失败（无成功项或发生致命错误导致失败）
    /// - PartiallySucceeded：部分成功（存在成功与失败并存）
    /// - Canceled：已取消（由用户或系统取消，允许部分已处理的明细）
    /// </summary>
    public enum JobStatus
    {
        Pending = 0,
        Running = 1,
        Succeeded = 2,
        Failed = 3,
        PartiallySucceeded = 4,
        Canceled = 5
    }

    /// <summary>
    /// 任务明细状态：
    /// - Pending：待处理
    /// - Running：进行中
    /// - Succeeded：处理成功（满足最低合格标准）
    /// - Failed：处理失败（异常/不满足最低标准）
    /// - Skipped：跳过（业务策略跳过，如重复/无效）
    /// - Canceled：已取消（任务或明细被取消）
    /// </summary>
    public enum JobItemStatus
    {
        Pending = 0,
        Running = 1,
        Succeeded = 2,
        Failed = 3,
        Skipped = 4,
        Canceled = 5
    }
}
