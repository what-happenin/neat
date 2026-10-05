import { useUserStore } from '../stores/user'
import config from '/public/config.js'

/** 事件载荷回调 */
type EventHandler = (payload: unknown) => void
/** EventSource 事件分发器 */
type EventDispatcher = (e: MessageEvent) => void

class RealtimeClient {
  eventSource: EventSource | null
  listeners: Map<string, Set<EventHandler>>
  dispatchers: Map<string, EventDispatcher>
  reconnectInterval: number
  isConnecting: boolean
  manualClose: boolean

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
  connect(): void {
    if (this.eventSource || this.isConnecting)
      return

    const store = useUserStore()
    const token = store.token?.accessToken

    if (!token) {
      console.warn('Realtime: No token available, skipping connection')
      return
    }

    this.manualClose = false
    this.isConnecting = true

    let baseUrl = config.baseApi
    if (baseUrl.endsWith('/')) {
      baseUrl = baseUrl.slice(0, -1)
    }
    // 添加 /api 前缀以匹配后端中间件路径和认证规则
    const url = `${baseUrl}/api/realtime/connect?access_token=${token}`

    try {
      this.eventSource = new EventSource(url)

      this.eventSource.onopen = () => {
        console.log('Realtime: Connected')
        this.isConnecting = false
      }

      this.eventSource.onerror = (err) => {
        if (this.manualClose)
          return

        console.error('Realtime: Connection error', err)
        this.close(false)

        // 尝试重连
        setTimeout(() => {
          this.connect()
        }, this.reconnectInterval)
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
   * 关闭连接
   * @param {boolean} manual 是否手动关闭
   */
  close(manual = true): void {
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
  on(eventName: string, callback: EventHandler): void {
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
  off(eventName: string, callback: EventHandler): void {
    if (this.listeners.has(eventName)) {
      this.listeners.get(eventName)!.delete(callback)
      // 如果该事件没有监听器了，可以选择移除分发器（可选）
    }
  }

  /**
   * 内部方法：获取或创建分发器
   */
  getDispatcher(eventName: string): EventDispatcher {
    if (!this.dispatchers.has(eventName)) {
      const dispatcher: EventDispatcher = (e) => {
        const callbacks = this.listeners.get(eventName)
        if (callbacks && callbacks.size > 0) {
          let data: unknown = e.data
          try {
            if (typeof data === 'string') {
              data = JSON.parse(data)
            }
            console.log(`Realtime: Received event '${eventName}'`, data)
          }
          catch (err) {
            console.warn(`Realtime: JSON parse error for ${eventName}`, err)
          }
          callbacks.forEach(cb => cb(data))
        }
      }
      this.dispatchers.set(eventName, dispatcher)
    }
    return this.dispatchers.get(eventName)!
  }

  /**
   * 内部方法：绑定分发器到 EventSource
   */
  bindDispatcher(eventName: string): void {
    if (!this.eventSource)
      return
    const dispatcher = this.getDispatcher(eventName)
    // 避免重复绑定：EventSource 允许重复添加相同的 listener 吗？
    // 规范说：If the list of event listeners ... already contains the listener ... then it is not added a second time.
    // 所以是安全的。
    this.eventSource.addEventListener(eventName, dispatcher)
    console.log(`Realtime: Listener bound for event '${eventName}'`)
  }
}

const realtime = new RealtimeClient()
export default realtime
