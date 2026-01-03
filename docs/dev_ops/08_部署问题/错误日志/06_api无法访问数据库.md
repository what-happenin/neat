
 => => writing image sha256:41ec3c2bd16d23eaa1ea1fcc615b61df2937770b9e319d152d8b9d534c7ff42c                                                                                               0.0s
 => => naming to docker.io/library/dataorg-dataorg-nginx                                                                                                                                   0.0s
 => [dataorg-nginx] resolving provenance for metadata file                                                                                                                                 0.0s
[+] Running 5/5
 ✔ dataorg-api                  Built                                                                                                                                                      0.0s 
 ✔ dataorg-nginx                Built                                                                                                                                                      0.0s 
 ✔ Container dataorg-sqlserver  Started                                                                                                                                                    0.3s 
 ✔ Container dataorg-api        Started                                                                                                                                                    0.6s 
 ✔ Container dataorg-nginx      Started                                                                                                                                                    0.8s 
[INFO] 服务启动成功！
[INFO] 3. 清理旧镜像...
Deleted Images:
deleted: sha256:acfb34ed1246f2324b191c9ef996f19f6cbbe4ed9dbd271294bcb6c27bce03cc
deleted: sha256:20038af71ccf6cb1640a31f90611758cf258f2c3f7402287ae75011ee8df2266

Total reclaimed space: 0B
[INFO] === 更新完成！ ===
[INFO] 你可以使用 'docker compose logs -f' 查看实时日志。


[INFO] === 更新完成！ ===
[INFO] 你可以使用 'docker compose logs -f' 查看实时日志。
hongjy@ubuntu:~/dataorg$ docker compose logs -f --tail=100 dataorg-api
dataorg-api  |       ClientConnectionId:00000000-0000-0000-0000-000000000000
dataorg-api  | warn: Hangfire.SqlServer.SqlServerObjectsInstaller[0]
dataorg-api  |       An exception occurred while trying to perform the migration.
dataorg-api  |       Microsoft.Data.SqlClient.SqlException (0x80131904): A network-related or instance-specific error occurred while establishing a connection to SQL Server. The server was not found or was not accessible. Verify that the instance name is correct and that SQL Server is configured to allow remote connections. (provider: TCP Provider, error: 35 - An internal exception was caught)
dataorg-api  |        ---> System.Net.Sockets.SocketException (00000001, 11): Resource temporarily unavailable
dataorg-api  |          at System.Net.Dns.GetHostEntryOrAddressesCore(String hostName, Boolean justAddresses, AddressFamily addressFamily, Nullable`1 startingTimestamp)
dataorg-api  |          at System.Net.Dns.GetHostAddresses(String hostNameOrAddress, AddressFamily family)
dataorg-api  |          at Microsoft.Data.SqlClient.SNI.SNICommon.GetDnsIpAddresses(String serverName)
dataorg-api  |          at Microsoft.Data.SqlClient.SNI.SNITCPHandle.Connect(String serverName, Int32 port, TimeSpan timeout, Boolean isInfiniteTimeout, SqlConnectionIPAddressPreference ipPreference, String cachedFQDN, SQLDNSInfo& pendingDNSInfo)
dataorg-api  |          at Microsoft.Data.SqlClient.SNI.SNITCPHandle..ctor(String serverName, Int32 port, Int64 timerExpire, Boolean parallel, SqlConnectionIPAddressPreference ipPreference, String cachedFQDN, SQLDNSInfo& pendingDNSInfo, Boolean tlsFirst, String hostNameInCertificate, String serverCertificateFilename)
dataorg-api  |          at Microsoft.Data.ProviderBase.DbConnectionPool.TryGetConnection(DbConnection owningObject, UInt32 waitForMultipleObjectsTimeout, Boolean allowCreate, Boolean onlyOneCheckConnection, DbConnectionOptions userOptions, DbConnectionInternal& connection)
dataorg-api  |          at Microsoft.Data.ProviderBase.DbConnectionPool.TryGetConnection(DbConnection owningObject, TaskCompletionSource`1 retry, DbConnectionOptions userOptions, DbConnectionInternal& connection)
dataorg-api  |          at Microsoft.Data.ProviderBase.DbConnectionFactory.TryGetConnection(DbConnection owningConnection, TaskCompletionSource`1 retry, DbConnectionOptions userOptions, DbConnectionInternal oldConnection, DbConnectionInternal& connection)
dataorg-api  |          at Microsoft.Data.ProviderBase.DbConnectionInternal.TryOpenConnectionInternal(DbConnection outerConnection, DbConnectionFactory connectionFactory, TaskCompletionSource`1 retry, DbConnectionOptions userOptions)
dataorg-api  |          at Microsoft.Data.ProviderBase.DbConnectionClosed.TryOpenConnection(DbConnection outerConnection, DbConnectionFactory connectionFactory, TaskCompletionSource`1 retry, DbConnectionOptions userOptions)
dataorg-api  |          at Microsoft.Data.SqlClient.SqlConnection.TryOpen(TaskCompletionSource`1 retry, SqlConnectionOverrides overrides)
dataorg-api  |          at Microsoft.Data.SqlClient.SqlConnection.Open(SqlConnectionOverrides overrides)
dataorg-api  |          at Microsoft.Data.SqlClient.SqlConnection.Open()
dataorg-api  |          at Hangfire.SqlServer.SqlServerStorage.CreateAndOpenConnection() in C:\projects\hangfire-525\src\Hangfire.SqlServer\SqlServerStorage.cs:line 393
dataorg-api  |          at Hangfire.SqlServer.SqlServerStorage.UseConnection[TContext,TResult](DbConnection dedicatedConnection, Func`4 func, TContext context) in C:\projects\hangfire-525\src\Hangfire.SqlServer\SqlServerStorage.cs:line 278
dataorg-api  |          at Hangfire.SqlServer.SqlServerStorage.UseConnection(DbConnection dedicatedConnection, Action`2 action) in C:\projects\hangfire-525\src\Hangfire.SqlServer\SqlServerStorage.cs:line 255
dataorg-api  |          at Hangfire.SqlServer.SqlServerStorage.Initialize() in C:\projects\hangfire-525\src\Hangfire.SqlServer\SqlServerStorage.cs:line 452
dataorg-api  |       ClientConnectionId:00000000-0000-0000-0000-000000000000
dataorg-api  | 15:56:00.8267|WARN|SqlServerObjectsInstaller|An exception occurred while trying to perform the migration. SqlException
dataorg-api  | warn: Hangfire.SqlServer.SqlServerObjectsInstaller[0]
