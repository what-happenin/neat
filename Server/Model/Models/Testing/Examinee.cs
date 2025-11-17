using System;
using System.Collections.Generic;
using System.Text;

namespace Tiger.Module.Exams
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
        public string UserName { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string FullName { get;set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// 考生所属组织Id
        /// </summary>
        public long SchoolId { get; set; }

        /// <summary>
        /// 考生所属组织名称
        /// </summary>
        public string SchoolName { get; set; }
    
    }
}
