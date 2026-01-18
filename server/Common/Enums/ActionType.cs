using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Common.Enums
{
    /// <summary>
    /// 操作类型
    /// </summary>
    public enum ActionType
    {
        /// <summary>
        /// 所有
        /// </summary>
        [Display(Name = "所有")]
        All,
        /// <summary>
        /// 显示
        /// </summary>
        [Display(Name = "显示")]
        Show,
        /// <summary>
        /// 查看
        /// </summary>
        [Display(Name = "查看")]
        View,
        /// <summary>
        /// 新增
        /// </summary>
        [Display(Name = "新增")]
        Add,
        /// <summary>
        /// 修改
        /// </summary>
        [Display(Name = "修改")]
        Edit,
        /// <summary>
        /// 删除
        /// </summary>
        [Display(Name = "删除")]
        Delete,
        /// <summary>
        /// 审核
        /// </summary>
        [Display(Name = "审核")]
        Audit,
        /// <summary>
        /// 回复
        /// </summary>
        [Display(Name = "回复")]
        Reply,
        /// <summary>
        /// 确认
        /// </summary>
        [Display(Name = "确认")]
        Confirm,
        /// <summary>
        /// 取消
        /// </summary>
        [Display(Name = "取消")]
        Cancel,
        /// <summary>
        /// 作废
        /// </summary>
        [Display(Name = "作废")]
        Invalid,
        /// <summary>
        /// 支付
        /// </summary>
        [Display(Name = "付款")]
        Payment,
        /// <summary>
        /// 退款
        /// </summary>
        [Display(Name = "退款")]
        Refund,
        /// <summary>
        /// 发货
        /// </summary>
        [Display(Name = "发货")]
        Delivery,
        /// <summary>
        /// 完成
        /// </summary>
        [Display(Name = "完成")]
        Complete,
        /// <summary>
        /// 签收
        /// </summary>
        [Display(Name = "签收")]
        Accept,
        /// <summary>
        /// 生成
        /// </summary>
        [Display(Name = "生成")]
        Build,
        /// <summary>
        /// 安装
        /// </summary>
        [Display(Name = "安装")]
        Instal,
        /// <summary>
        /// 卸载
        /// </summary>
        [Display(Name = "卸载")]
        UnLoad,
        /// <summary>
        /// 备份
        /// </summary>
        [Display(Name = "备份")]
        Back,
        /// <summary>
        /// 还原
        /// </summary>
        [Display(Name = "还原")]
        Restore,
        /// <summary>
        /// 替换
        /// </summary>
        [Display(Name = "替换")]
        Replace,
        /// <summary>
        /// 复制
        /// </summary>
        [Display(Name = "复制")]
        Copy,
        /// <summary>
        /// 授权
        /// </summary>
        [Display(Name = "授权")]
        Auth
    }
}
