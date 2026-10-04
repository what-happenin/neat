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
    /// <para>
    /// ⚠️ <b>已知缺陷（P0 用例开发期实测）</b>：<c>TestServer</c> 处理请求时不会继承调用方的
    /// <c>ExecutionContext</c>，AsyncLocal 在请求管线内读到 null，<c>AppDbContext</c> 会回退到
    /// <see cref="NeatTestFactory"/> 的"启动连接"（自动提交），导致 <b>HTTP 写请求实际提交、测试事务回滚不生效</b>
    /// （实测：单个创建管理员的用例执行后 [User] 表新增 1 行）。
    /// </para>
    /// <para>
    /// 因此当前 P0 用例一律使用"唯一名字 / 不依赖精确计数"的写法，避免相互污染。
    /// 若要让隔离真正生效，需要改造底座（可选方向：改用静态作用域 + 测试专用事务管理器，
    /// 或每个测试类使用独立数据库），这属于独立的底座改造任务。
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
        {
            Current.Value = new Holder(connection, transaction);
        }

        /// <summary>清空当前测试上下文（回滚后调用）。</summary>
        public static void Clear()
        {
            Current.Value = null;
        }

        private sealed record Holder(SqlConnection Connection, DbTransaction Transaction);
    }
}


