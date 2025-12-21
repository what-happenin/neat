using Common.Emums;
using Model.ViewModels;

namespace IServices
{
    /// <summary>
    /// 手机短信接口
    /// </summary>
    public interface ISmsService : IBaseService
    {
        /// <summary>
        /// 发送短信
        /// </summary>
        Task<string> Send(SmsMessageDto modelDto, WriteRoRead writeAndRead = WriteRoRead.Read);
    }
}
