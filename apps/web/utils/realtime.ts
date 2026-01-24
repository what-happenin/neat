// 实时通信客户端 (SSE)
// 移植自 Admin 项目，适配 Web 端 Nuxt 环境

class RealtimeClient {
  eventSource: EventSource | null
  listeners: Map<string, Set<(data: any) => void>>
  dispatchers: Map<string, EventListener>
  reconnectInterval: number
  isConnecting: boolean
  manualClose: boolean
  guestId: string | null = null

  constructor() {
    this.eventSource = null
    this.listeners = new Map() // Map<eventName, Set<callback>>
    this.dispatchers = new Map() // Map<eventName, listenerWrapper>
    this.reconnectInterval = 5000
    this.isConnecting = false
    this.manualClose = false
  }

  /**
   * 建立连接
   */
  connect() {
    // 仅在客户端执行
    if (import.meta.server)
      return

    if (this.eventSource || this.isConnecting)
      return

    // 获取 Token
    const { token } = useToken()
    // useToken 返回的是 { token: Ref/Value } 这里的 token 是 useCookie 的返回值，即 Ref
    // 但根据 useToken.js 的实现，它返回的是 tokenObj.value (snapshot)
    // 所以这里的 token 是 value，不能用 .value
    // 为了兼容可能的修改，我们尝试安全获取
    const accessToken = (token && typeof token === 'object' && 'value' in token) ? (token as any).value?.accessToken : (token as any)?.accessToken

    if (!accessToken) {
      console.warn('Realtime: No token available, using Anonymous mode')
      // 尝试获取或生成 Guest ID
      this.guestId = this.getGuestId()
    }

    this.manualClose = false
    this.isConnecting = true

    console.log('Realtime: Attempting to connect...')

    const config = useRuntimeConfig()
    let baseUrl = config.public.baseURL
    if (baseUrl.endsWith('/')) {
      baseUrl = baseUrl.slice(0, -1)
    }
    // 添加 /api 前缀以匹配后端中间件路径和认证规则
    // 如果 baseUrl 已经包含 /api (如 '/api')，则不需要重复添加
    let urlPath = '/realtime/connect'
    if (!baseUrl.endsWith('/api')) {
      urlPath = `/api${urlPath}`
    }

    let url = `${baseUrl}${urlPath}?access_token=${accessToken || ''}`

    // 如果是匿名用户，附加 client_id
    if (!accessToken && this.guestId) {
      url += `&client_id=${this.guestId}`
    }

    try {
      this.eventSource = new EventSource(url)

      this.eventSource.onopen = () => {
        console.log('Realtime: Connected successfully')
        this.isConnecting = false
      }

      this.eventSource.onerror = (err) => {
        if (this.manualClose)
          return

        console.error('Realtime: Connection error', err)
        this.close(false)

        // 尝试重连
        console.log(`Realtime: Will reconnect in ${this.reconnectInterval}ms`)
        setTimeout(() => {
          this.connect()
        }, this.reconnectInterval)
      }

      this.eventSource.onmessage = (event) => {
        // 心跳包或其他未分类消息
        // console.log('Realtime: Received raw message', event.data)
      }

      // 绑定所有已注册的事件分发器
      this.listeners.forEach((_, eventName) => {
        this.bindDispatcher(eventName)
      })
    }
    catch (e) {
      console.error('Realtime: Setup error', e)
      this.isConnecting = false
    }
  }

  /**
   * 获取或生成匿名 Guest ID
   */
  getGuestId() {
    // 尝试从 localStorage 获取 (客户端 only)
    if (import.meta.client) {
      let gid = localStorage.getItem('edua_guest_id')
      if (!gid) {
        gid = `guest_${Math.random().toString(36).substring(2, 15)}`
        localStorage.setItem('edua_guest_id', gid)
      }
      return gid
    }
    return null
  }

  /**
   * 关闭连接
   * @param {boolean} manual 是否手动关闭
   */
  close(manual = true) {
    if (this.eventSource) {
      console.log('Realtime: Closing connection', manual ? '(Manual)' : '(Auto)')
    }
    this.manualClose = manual
    this.isConnecting = false
    if (this.eventSource) {
      this.eventSource.close()
      this.eventSource = null
    }
  }

  /**
   * 注册事件监听
   */
  on(eventName: string, callback: (data: any) => void) {
    if (!this.listeners.has(eventName)) {
      this.listeners.set(eventName, new Set())
      // 如果是新的事件名，且当前已连接，则需要绑定分发器
      if (this.eventSource) {
        this.bindDispatcher(eventName)
      }
    }
    this.listeners.get(eventName)!.add(callback)
  }

  /**
   * 移除事件监听
   */
  off(eventName: string, callback: (data: any) => void) {
    if (this.listeners.has(eventName)) {
      this.listeners.get(eventName)!.delete(callback)
    }
  }

  /**
   * 内部方法：获取或创建分发器
   */
  getDispatcher(eventName: string): EventListener {
    if (!this.dispatchers.has(eventName)) {
      const dispatcher = ((e: Event) => {
        const msgEvent = e as MessageEvent
        const callbacks = this.listeners.get(eventName)
        if (callbacks && callbacks.size > 0) {
          let data = msgEvent.data
          try {
            if (typeof data === 'string') {
              data = JSON.parse(data)
            }
            // console.log(`Realtime: Received event '${eventName}'`, data)
          }
          catch (err) {
            console.warn(`Realtime: JSON parse error for ${eventName}`, err)
          }
          callbacks.forEach(cb => cb(data))
        }
      }) as EventListener
      this.dispatchers.set(eventName, dispatcher)
    }
    return this.dispatchers.get(eventName)!
  }

  /**
   * 内部方法：绑定分发器到 EventSource
   */
  bindDispatcher(eventName: string) {
    if (!this.eventSource)
      return
    const dispatcher = this.getDispatcher(eventName)
    this.eventSource.addEventListener(eventName, dispatcher)
  }
}

export default new RealtimeClient()
