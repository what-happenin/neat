using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Testing
{
    /// <summary>
    /// 考试人员表(应试人；参加考试者)
    /// </summary>
    public class Examinee
    {
        /// <summary>
        /// 考试Id
        /// </summary>
        public long QuizId { get; set; }

        /// <summary>
        /// 考生Id
        /// </summary>
        public long MememberId { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// 姓名
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// 手机号
        /// </summary>
        public string PhoneNumber { get; set; } = string.Empty;

        /// <summary>
        /// 考生所属组织Id
        /// </summary>
        public long SchoolId { get; set; }

        /// <summary>
        /// 考生所属组织名称
        /// </summary>
        public string SchoolName { get; set; } = string.Empty;

    }
}
