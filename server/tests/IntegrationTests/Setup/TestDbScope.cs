using Microsoft.Data.SqlClient;
using System.Data.Common;

namespace IntegrationTests.Setup
{
    /// <summary>
    /// 承载"当前测试"的数据库连接与事务（基于 <see cref="AsyncLocal{T}"/>，各测试异步上下文互相隔离）。
    /// <para>
    /// NeatTestFactory 创建的每个 Scoped <c>AppDbContext</c> 都会读取此处，
    /// 从而把 HTTP 请求管线内的读写并入当前测试事务，测试结束统一回滚。
    /// </para>
    /// </summary>
    public static class TestDbScope
    {
        private static readonly AsyncLocal<Holder?> Current = new();

        /// <summary>当前测试的共享连接；无测试上下文（如宿主启动播种）时为 null。</summary>
        public static SqlConnection? Connection => Current.Value?.Connection;

        /// <summary>当前测试的事务；无测试上下文时为 null。</summary>
        public static DbTransaction? Transaction => Current.Value?.Transaction;

        /// <summary>设置当前测试的连接与事务。</summary>
        public static void Set(SqlConnection connection, DbTransaction transaction)
            => Current.Value = new Holder(connection, transaction);

        /// <summary>清空当前测试上下文（回滚后调用）。</summary>
        public static void Clear() => Current.Value = null;

        private sealed record Holder(SqlConnection Connection, DbTransaction Transaction);
    }
}
