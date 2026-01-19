using System;

namespace Common.Constants
{
    public partial class Permissions
    {
        public static class Team
        {
            public const string Root = "team:root:view";

            public static class TeamInfo
            {
                 public const string View = "team:info:view";
                 public const string Add = "team:info:add";
                 public const string Edit = "team:info:edit";
                 public const string Delete = "team:info:delete";
            }

            public static class Member
            {
                 public const string View = "team:member:list";
                 public const string Add = "team:member:add";
                 public const string Edit = "team:member:edit";
                 public const string Delete = "team:member:delete";
            }
        }
    }
}
