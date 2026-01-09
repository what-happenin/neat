using System;
using Model.Abstractions.Entities;
using Model.Entities;

namespace DBFactory.Seeders
{
    public static class SeedHelper
    {
        public const int SeedUserId = 1;
        public const string SeedUserName = "system_seed";

        public static T Create<T>(T entity) where T : class
        {
            if (entity is AuditableEntity auditable)
            {
                auditable.CreateId = SeedUserId;
                auditable.CreatedBy = SeedUserName;
                auditable.CreatedTime = DateTime.UtcNow;
                // auditable.IsDeleted = false;
            }

            if (entity is IBusinessSnowflakeId snowflakeEntity)
            {
                if (snowflakeEntity.SnowId == 0)
                {
                    snowflakeEntity.SnowId = Common.Infrastructure.Id.Snowflake.Next();
                }
            }

            return entity;
        }
    }
}
