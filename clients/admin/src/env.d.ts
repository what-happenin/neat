/**
 * 运行时配置（由 `public/config.js` 提供）。
 *
 * `public/config.js` 不是构建期模块，而是部署期可替换的运行时配置文件，
 * 各处以 `import config from '/public/config.js'` 的绝对路径引入。
 * 这里补上模块声明，避免 TS 报 `Cannot find module '/public/config.js'`。
 */
interface RuntimeConfig {
  /**
   * axios 实例的 baseURL。
   * 留空字符串表示"同源、不额外加前缀"，是合法取值（见 public/config.js 内的前缀契约说明）。
   */
  baseApi: string
}

declare module '*public/config.js' {
  const config: RuntimeConfig
  export default config
}
