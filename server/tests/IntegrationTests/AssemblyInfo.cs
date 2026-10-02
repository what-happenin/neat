using Xunit;

// 集成测试共用同一个真实 SQL Server 库，且每个用例都持有"连接 + 事务"直至结束；
// 同时用例会更新同一批种子行（例如每次登录都会写 ApplicationUser.RefreshToken，该表带乐观并发戳）。
// 并行执行会引发两类非确定性失败：
//   1) DbUpdateConcurrencyException（两个用例同时更新同一用户行）；
//   2) 刷新令牌被并发登录覆盖，导致 retoken 意外返回 401。
// 因此串行化整个测试程序集，保证 P0 冒烟结果稳定可复现。
[assembly: CollectionBehavior(DisableTestParallelization = true)]
