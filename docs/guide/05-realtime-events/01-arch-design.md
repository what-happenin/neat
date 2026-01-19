---
title: 实时事件通知架构设计 (SSE)
---

# 实时事件通知架构设计 (SSE)

## 1. 架构概览

```
┌─────────────┐    ┌─────────────┐    ┌─────────────┐
│  客户端     │    │  API Gateway│    │  应用服务   │
│  (Web/App)  │◄──►│  / API      │◄──►│  (业务逻辑) │
└─────────────┘    └─────────────┘    └─────────────┘
       ▲                  ▲                  ▲
       │                  │                  │
       ▼                  ▼                  ▼
┌─────────────┐    ┌─────────────┐    ┌─────────────┐
│  SSE客户端  │    │  SSE服务    │    │  事件发布   │
│  (前端)     │    │  (中间件)   │    │  (业务领域) │
└─────────────┘    └─────────────┘    └─────────────┘
```

## 2. 核心组件

### 2.1 服务端组件

#### 2.1.1 `SseEventService` (核心服务)

```csharp
public interface ISseEventService
{
    // 添加客户端连接
    Task AddClientAsync(SseClient client);
    // 移除客户端
    Task RemoveClientAsync(string clientId);
    // 发送事件
    Task SendEventAsync(SseEvent @event);
    // 广播事件
    Task BroadcastAsync(SseEvent @event, string[]? tags = null);
}
```

#### 2.1.2 `SseEvent` (事件模型)

```csharp
public class SseEvent
{
    public string EventType { get; set; }      // 事件类型
    public string EventId { get; set; }        // 事件ID
    public object Data { get; set; }           // 事件数据
    public Dictionary<string, string>? Tags { get; set; } // 用于过滤
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
}
```

#### 2.1.3 `SseClient` (客户端模型)

```csharp
public class SseClient
{
    public string ClientId { get; } = Guid.NewGuid().ToString("N");
    public string? UserId { get; set; }
    public string? SessionId { get; set; }
    public List<string>? Tags { get; set; }
    public DateTimeOffset ConnectedAt { get; } = DateTimeOffset.UtcNow;
    public DateTimeOffset LastActivity { get; set; } = DateTimeOffset.UtcNow;
    
    // 内部使用
    internal HttpResponse Response { get; set; } = null!;
    internal CancellationTokenSource CancellationTokenSource { get; } = new();
}
```

### 2.2 中间件

#### 2.2.1 `SseMiddleware`

```csharp
public class SseMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ISseEventService _sseService;
    private readonly ILogger<SseMiddleware> _logger;

    public SseMiddleware(
        RequestDelegate next,
        ISseEventService sseService,
        ILogger<SseMiddleware> logger)
    {
        _next = next;
        _sseService = sseService;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.WebSockets.IsWebSocketRequest && 
            context.Request.Headers["Accept"] == "text/event-stream")
        {
            await HandleSseRequestAsync(context);
            return;
        }

        await _next(context);
    }

    private async Task HandleSseRequestAsync(HttpContext context)
    {
        var user = context.User;
        var client = new SseClient
        {
            Response = context.Response,
            UserId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value,
            SessionId = context.Session.Id,
            Tags = GetClientTags(context.Request)
        };

        context.Response.Headers.Add("Content-Type", "text/event-stream");
        context.Response.Headers.Add("Cache-Control", "no-cache");
        context.Response.Headers.Add("Connection", "keep-alive");
        context.Response.Headers.Add("X-Accel-Buffering", "no"); // 禁用Nginx缓冲

        await _sseService.AddClientAsync(client);

        try
        {
            // 保持连接打开
            while (!context.RequestAborted.IsCancellationRequested)
            {
                client.LastActivity = DateTimeOffset.UtcNow;
                await Task.Delay(TimeSpan.FromSeconds(30), context.RequestAborted);
                
                // 发送心跳
                await SendHeartbeatAsync(context.Response);
            }
        }
        catch (OperationCanceledException)
        {
            // 正常关闭
        }
        finally
        {
            await _sseService.RemoveClientAsync(client.ClientId);
            _logger.LogInformation("SSE client disconnected: {ClientId}", client.ClientId);
        }
    }

    private async Task SendHeartbeatAsync(HttpResponse response)
    {
        try
        {
            await response.WriteAsync(": heartbeat\n\n");
            await response.Body.FlushAsync();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error sending heartbeat");
            throw;
        }
    }

    private List<string>? GetClientTags(HttpRequest request)
    {
        var tags = new List<string>();
        
        // 从查询字符串或头信息中提取标签
        if (request.Query.TryGetValue("tags", out var tagValues))
        {
            tags.AddRange(tagValues.SelectMany(t => t?.Split(',', StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>()));
        }

        return tags.Count > 0 ? tags : null;
    }
}
```

### 2.3 控制器集成

#### 2.3.1 `RealtimeController`

```csharp
[ApiController]
[Route("api/realtime")]
public class RealtimeController : ControllerBase
{
    private readonly ISseEventService _sseService;
    private readonly ILogger<RealtimeController> _logger;

    public RealtimeController(
        ISseEventService sseService,
        ILogger<RealtimeController> logger)
    {
        _sseService = sseService;
        _logger = logger;
    }

    // SSE连接端点
    [HttpGet("connect")]
    public async Task Connect(CancellationToken cancellationToken)
    {
        // 由中间件处理
        await Task.CompletedTask;
    }

    // 测试发送事件
    [HttpPost("test")]
    public async Task<IActionResult> SendTestEvent([FromBody] TestEventDto dto)
    {
        var @event = new SseEvent
        {
            EventType = dto.EventType,
            EventId = Guid.NewGuid().ToString("N"),
            Data = dto.Data,
            Tags = dto.Tags?.ToDictionary(t => t, t => "true")
        };

        await _sseService.BroadcastAsync(@event, dto.Tags?.ToArray());
        
        return Ok(new { eventId = @event.EventId });
    }
}
```

## 3. 业务场景集成

### 3.1 题目处理进度推送

```csharp
// 在ProcessQoJob中使用
public class ProcessQoJob
{
    private readonly ISseEventService _sseService;
    private readonly string _userId;
    
    public ProcessQoJob(
        ISseEventService sseService,
        ICurrentUser currentUser)
    {
        _sseService = sseService;
        _userId = currentUser.UserId?.ToString() ?? "";
    }

    public async Task ExecuteAsync(long jobId, List<long> fileAssetIds)
    {
        // 发送开始事件
        await _sseService.SendEventAsync(new SseEvent
        {
            EventType = "job.started",
            EventId = $"job-{jobId}-started",
            Data = new
            {
                jobId,
                startTime = DateTime.UtcNow,
                totalFiles = fileAssetIds.Count
            },
            Tags = new Dictionary<string, string> { ["userId"] = _userId }
        });

        try
        {
            var total = 100; // 假设总处理数
            for (int i = 0; i < total; i++)
            {
                // 处理逻辑...
                await Task.Delay(100); // 模拟处理时间
                
                // 发送进度事件
                var progress = (i + 1) * 100 / total;
                await _sseService.SendEventAsync(new SseEvent
                {
                    EventType = "job.progress",
                    EventId = $"job-{jobId}-progress-{i}",
                    Data = new
                    {
                        jobId,
                        progress,
                        processed = i + 1,
                        total,
                        message = $"正在处理第 {i + 1} 个项目"
                    },
                    Tags = new Dictionary<string, string> { ["userId"] = _userId }
                });
            }

            // 发送完成事件
            await _sseService.SendEventAsync(new SseEvent
            {
                EventType = "job.completed",
                EventId = $"job-{jobId}-completed",
                Data = new
                {
                    jobId,
                    endTime = DateTime.UtcNow,
                    status = "completed",
                    totalProcessed = total
                },
                Tags = new Dictionary<string, string> { ["userId"] = _userId }
            });
        }
        catch (Exception ex)
        {
            await _sseService.SendEventAsync(new SseEvent
            {
                EventType = "job.failed",
                EventId = $"job-{jobId}-failed",
                Data = new
                {
                    jobId,
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                },
                Tags = new Dictionary<string, string> { ["userId"] = _userId }
            });
            throw;
        }
    }
}
```

### 3.2 文件导出完成通知

```csharp
public class ExcelExportService
{
    private readonly ISseEventService _sseService;
    
    public async Task<string> ExportQuestionsAsync(long userId, List<long> questionIds)
    {
        // 发送开始导出事件
        await _sseService.SendEventAsync(new SseEvent
        {
            EventType = "export.started",
            EventId = $"export-{userId}-{DateTime.UtcNow.Ticks}",
            Data = new
            {
                userId,
                questionCount = questionIds.Count,
                startTime = DateTime.UtcNow
            },
            Tags = new Dictionary<string, string> { ["userId"] = userId.ToString() }
        });

        try
        {
            // 导出逻辑...
            var filePath = await GenerateExcelFileAsync(questionIds);
            
            // 发送完成事件
            await _sseService.SendEventAsync(new SseEvent
            {
                EventType = "export.completed",
                EventId = $"export-{userId}-completed",
                Data = new
                {
                    userId,
                    filePath,
                    downloadUrl = $"/api/files/download/{Path.GetFileName(filePath)}",
                    completedAt = DateTime.UtcNow
                },
                Tags = new Dictionary<string, string> { ["userId"] = userId.ToString() }
            });

            return filePath;
        }
        catch (Exception ex)
        {
            await _sseService.SendEventAsync(new SseEvent
            {
                EventType = "export.failed",
                EventId = $"export-{userId}-failed",
                Data = new
                {
                    userId,
                    error = ex.Message
                },
                Tags = new Dictionary<string, string> { ["userId"] = userId.ToString() }
            });
            throw;
        }
    }
}
```

## 4. 前端集成

### 4.1 Vue 3 SSE客户端封装

```typescript
// src/utils/sse-client.ts
export class SseClient {
  private eventSource: EventSource | null = null
  private reconnectAttempts = 0
  private maxReconnectAttempts = 5
  private reconnectDelay = 1000
  private listeners: Map<string, Function[]> = new Map()

  constructor(
    private url: string,
    private options: {
      tags?: string[]
      autoReconnect?: boolean
    } = {}
  ) {}

  connect() {
    const params = new URLSearchParams()
    if (this.options.tags?.length) {
      params.set('tags', this.options.tags.join(','))
    }
    
    const fullUrl = `${this.url}?${params.toString()}`
    this.eventSource = new EventSource(fullUrl)
    
    this.eventSource.onopen = () => {
      console.log('SSE连接已建立')
      this.reconnectAttempts = 0
      this.reconnectDelay = 1000
    }

    this.eventSource.onmessage = (event) => {
      if (event.data === ': heartbeat') return
      
      try {
        const sseEvent = JSON.parse(event.data)
        this.handleEvent(sseEvent)
      } catch (e) {
        console.error('SSE消息解析失败:', e)
      }
    }

    this.eventSource.onerror = () => {
      this.eventSource?.close()
      if (this.options.autoReconnect) {
        this.handleReconnect()
      }
    }
  }

  on(eventType: string, callback: Function) {
    if (!this.listeners.has(eventType)) {
      this.listeners.set(eventType, [])
    }
    this.listeners.get(eventType)!.push(callback)
  }

  off(eventType: string, callback: Function) {
    const callbacks = this.listeners.get(eventType)
    if (callbacks) {
      const index = callbacks.indexOf(callback)
      if (index > -1) {
        callbacks.splice(index, 1)
      }
    }
  }

  private handleEvent(event: any) {
    const callbacks = this.listeners.get(event.eventType)
    if (callbacks) {
      callbacks.forEach(callback => {
        try {
          callback(event.data)
        } catch (e) {
          console.error('事件处理errors:', e)
        }
      })
    }
  }

  private handleReconnect() {
    if (this.reconnectAttempts >= this.maxReconnectAttempts) {
      console.error('达到最大重连次数')
      return
    }

    this.reconnectAttempts++
    const delay = Math.min(this.reconnectDelay * Math.pow(2, this.reconnectAttempts), 30000)
    
    console.log(`尝试重新连接 (${this.reconnectAttempts}/${this.maxReconnectAttempts})...`)
    
    setTimeout(() => this.connect(), delay)
  }

  close() {
    if (this.eventSource) {
      this.eventSource.close()
      this.eventSource = null
    }
  }
}
```

### 4.2 Vue组件使用示例

```vue
<template>
  <div class="job-progress">
    <el-progress 
      :percentage="progress" 
      :status="completed ? 'success' : null"
    />
    <p>{{ message }}</p>
    
    <!-- 导出结果 -->
    <div v-if="exportResult" class="export-result">
      <el-button type="primary" @click="downloadFile">
        下载导出文件
      </el-button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted } from 'vue'
import { SseClient } from '@/utils/sse-client'

const props = defineProps<{
  jobId: string
  userId: string
}>()

const progress = ref(0)
const message = ref('')
const completed = ref(false)
const exportResult = ref<any>(null)

let sseClient: SseClient | null = null

onMounted(() => {
  // 建立SSE连接
  sseClient = new SseClient('/api/realtime/connect', {
    tags: [`userId:${props.userId}`],
    autoReconnect: true
  })

  // 监听题目处理进度
  sseClient.on('job.progress', (data) => {
    if (data.jobId === props.jobId) {
      progress.value = data.progress
      message.value = data.message
    }
  })

  sseClient.on('job.completed', (data) => {
    if (data.jobId === props.jobId) {
      completed.value = true
      message.value = '处理完成'
    }
  })

  sseClient.on('job.failed', (data) => {
    if (data.jobId === props.jobId) {
      message.value = `处理失败: ${data.error}`
      completed.value = true
    }
  })

  // 监听导出完成
  sseClient.on('export.completed', (data) => {
    if (data.userId === props.userId) {
      exportResult.value = data
      message.value = '导出完成'
    }
  })

  sseClient.connect()
})

onUnmounted(() => {
  sseClient?.close()
})

const downloadFile = () => {
  if (exportResult.value?.downloadUrl) {
    window.open(exportResult.value.downloadUrl)
  }
}
</script>
```

## 5. 配置与部署

### 5.1 服务注册

```csharp
// 在Program.cs中注册服务
builder.Services.AddSingleton<ISseEventService, SseEventService>();
builder.Services.AddMiddleware<SseMiddleware>();
```

### 5.2 Nginx配置

```nginx
# 禁用SSE端点的缓冲
location /api/realtime/ {
    proxy_pass http://localhost:5000;
    proxy_set_header Host $host;
    proxy_set_header X-Real-IP $remote_addr;
    proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
    
    # SSE特殊配置
    proxy_buffering off;
    proxy_cache off;
    proxy_set_header Connection '';
    proxy_http_version 1.1;
    chunked_transfer_encoding off;
}
```

## 6. 监控与日志

### 6.1 连接监控

```csharp
public class SseMetrics
{
    private readonly ISseEventService _sseService;
    private readonly ILogger<SseMetrics> _logger;

    public async Task LogConnectionStats()
    {
        var stats = await _sseService.GetConnectionStatsAsync();
        
        _logger.LogInformation(
            "SSE连接统计 - 总连接数: {Total}, 活跃连接: {Active}, 用户数: {Users}",
            stats.TotalConnections,
            stats.ActiveConnections,
            stats.UniqueUsers
        );
    }
}
```

### 6.2 性能监控

```csharp
public class SsePerformanceTracker
{
    private readonly IMetrics _metrics;
    
    public void TrackEventSent(string eventType, long durationMs)
    {
        _metrics.Counter("sse.events.sent")
            .Tag("event_type", eventType)
            .Increment();
            
        _metrics.Histogram("sse.events.duration")
            .Tag("event_type", eventType)
            .Observe(durationMs);
    }
}
```

## 7. 安全考虑

### 7.1 认证授权

```csharp
// 在SseMiddleware中添加认证检查
private async Task<bool> AuthenticateAsync(HttpContext context)
{
    if (!context.User.Identity?.IsAuthenticated ?? false)
    {
        context.Response.StatusCode = 401;
        await context.Response.WriteAsync("Unauthorized");
        return false;
    }
    
    // 可以添加更细粒度的权限检查
    return true;
}
```

### 7.2 连接限制

```csharp
public class SseConnectionLimiter
{
    private readonly ConcurrentDictionary<string, int> _userConnections = new();
    private readonly int _maxConnectionsPerUser = 5;
    
    public bool CanUserConnect(string userId)
    {
        var current = _userConnections.GetOrAdd(userId, 0);
        return current < _maxConnectionsPerUser;
    }
    
    public void IncrementUserConnections(string userId)
    {
        _userConnections.AddOrUpdate(userId, 1, (_, current) => current + 1);
    }
    
    public void DecrementUserConnections(string userId)
    {
        _userConnections.AddOrUpdate(userId, 0, (_, current) => Math.Max(0, current - 1));
    }
}
```

## 8. 扩展性设计

### 8.1 多协议支持

```csharp
public interface IRealtimeChannel
{
    Task PublishAsync(RealtimeEvent @event);
    Task SubscribeAsync(string clientId, Action<RealtimeEvent> handler);
}

// SSE实现
public class SseRealtimeChannel : IRealtimeChannel { }

// WebSocket实现（未来扩展）
public class WebSocketRealtimeChannel : IRealtimeChannel { }
```

### 8.2 分布式支持

```csharp
// Redis发布订阅实现（分布式场景）
public class RedisRealtimeChannel : IRealtimeChannel
{
    private readonly IConnectionMultiplexer _redis;
    private readonly IDatabase _database;
    
    public async Task PublishAsync(RealtimeEvent @event)
    {
        await _database.PublishAsync("realtime:events", JsonSerializer.Serialize(@event));
    }
}
```

## 9. 最佳实践

### 9.1 事件设计原则

1. **事件命名规范**：使用 `domain.action` 格式，如 `job.progress`, `export.completed`
2. **数据结构一致**：同类事件保持相同的数据结构
3. **幂等性**：事件处理应该是幂等的
4. **版本兼容**：考虑事件结构的向后兼容性

### 9.2 errors处理

1. **优雅降级**：SSE连接失败时提供备用方案
2. **重试机制**：实现指数退避重试
3. **errors通知**：向用户明确展示errors信息
4. **日志记录**：详细记录errors信息用于排查

### 9.3 性能优化

1. **连接池管理**：合理管理连接数量
2. **消息压缩**：对大数据量事件进行压缩
3. **批量发送**：合并小事件减少网络开销
4. **缓存策略**：对频繁发送的状态进行缓存

这个SSE架构设计既满足了当前题目处理进度的requirements，又为系统其他实时功能提供了可扩展的基础设施。通过模块化设计，可以轻松集成到现有项目中，并为未来的扩展预留了空间。
