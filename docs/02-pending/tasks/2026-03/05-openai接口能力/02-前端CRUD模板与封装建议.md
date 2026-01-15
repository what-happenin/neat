## 目标

- 这份文档只针对现有“题库管理”前端这套代码本身做**代码审查 + 优化建议**。
- 题库管理会被当成模板复制到其它模块（如 SysApp、更多 System/Setting 子模块），所以：
  - 哪些地方“已经写得很好”要保留；
  - 哪些地方“现在还不够好”，要尽量在这套模板上优化掉；
  - 优化的前提：适合 10 人左右小团队、适合独立开发，不搞过度抽象。

参考代码：

- 列表页：[testing/bank/list.vue](file:///c:/Users/hongj/source/my-projects/neat/admin/src/pages/testing/bank/list.vue)
- 编辑页：[testing/bank/edit.vue](file:///c:/Users/hongj/source/my-projects/neat/admin/src/pages/testing/bank/edit.vue)
- 多语言：[zh-CN/testing.js](file:///c:/Users/hongj/source/my-projects/neat/admin/src/locales/zh-CN/testing.js)
- 公共封装：[useListHelpers.js](file:///c:/Users/hongj/source/my-projects/neat/admin/src/composables/useListHelpers.js)
- 工具：[common.js](file:///c:/Users/hongj/source/my-projects/neat/admin/src/utils/common.js)
- 相关 API 封装（作为对比）：[SettingApi (SysApp)](file:///c:/Users/hongj/source/my-projects/neat/admin/src/api/setting.js)

---

## 一、现有代码：值得保留的“好模式”

### 1. 列表页（testing/bank/list.vue）

1. **页面结构清晰，适合作为模板复制**
   - 顶部 location-bar 表示当前位置；
   - toolbar 分成 filters-row + actions-row；
   - 中间卡片包裹 el-table；
   - 底部统一 Pager；
   - EditPage 作为弹窗挂在同一页面。
   这一套结构简单明了，新人非常容易照着抄。

2. **分页和列表请求已经有通用封装**
   - 使用 `usePagination(10)` 管理 `pageIndex/pageSize/totalCount`；
   - 使用 `useListHelpers(proxy.$api)` 提供 `fetchApiList`；
   - 列表接口通过 `fetchApiList({ apiMethod: TestingApi.getBanks, ... })` 调用，复用程度已经不错。

3. **排序参数生成逻辑集中**
   - 使用 `buildOrderByFromSort` 把 Element Plus 的 sort-change 事件转换为后端所需的 `orderBy` 字符串；
   - `mapField` 把前端列字段映射到后端字段（如 sortOrder -> SortOrder, createdTime -> CreatedTime）；
   - 默认排序通过 `defaultOrderBy` 指定（如 'SortOrder,-Id'）。
   这部分逻辑集中后，未来新增排序列、不用手写字符串，非常适合推广。

4. **JSON Patch 用于行内小字段更新**
   - `updateField(id, path, val)` 调用 `TestingApi.patchBank`，传 `[ { op: 'replace', path, value: val } ]`；
   - isActive 开关、sortOrder 数值都是通过 Patch 更新；
   - 这种模式可以直接复用到 SysApp、其它管理列表中。

5. **枚举加载集中在 enumStore**
   - `enumStore.getEnums(['ActiveStatus'])` 加载启用状态；
   - activeStatusOptions 来自 store，统一来源，便于多个页面共享。

6. **课程 options 加载有轻量接口**
   - 列表页使用 `/api/learning/courses/options?limit=100` 获取轻量列表；
   - 把返回数据映射为 `{ id, name }`，减少前端存储和传输。

整体来说，**这份列表页可以作为“正向模板”保留**，只是再做几处小优化即可。

### 2. 编辑页（testing/bank/edit.vue）

1. **props / emits 设计简洁统一**
   - `modelValue` + `v-model` 控制弹窗显隐；
   - `asDialog` 让组件既可以弹窗用，也可以页面内嵌用；
   - `id` 控制编辑对象 ID，0 表示新增；
   - emits：`update:modelValue`、`saved`、`closed`。
   这一套可以直接成为团队编辑弹窗的标准模板。

2. **createDefaultModel 保证数据干净**
   - 使用 `createDefaultModel(id)` 构造默认实体，打开弹窗时重置；
   - 避免上一次编辑遗留数据影响下一次。

3. **watch props.id + props.modelValue 触发初始化**
   - 当弹窗打开时（modelValue 为 true），根据当前 id 重置 model 并调用 `initData`；
   - `initData` 统一做：加载课程 options + 拉取详情；
   - 父组件只需改 props，不关心内部初始化逻辑，非常利于复用。

4. **表单校验与提交流程规范**
   - `editFormRef.value.form.validate` 统一校验；
   - 根据 `currentId` 或 model.id 判断新增/编辑，分别调用 `createBank` / `updateBank`；
   - 成功后提示 + emits('saved') + 关闭弹窗。
   提交流程简单直接，适合新同事复制。

### 3. 多语言（zh-CN/testing.js）

1. **分组清晰**
   - `bank: { title, name, course, cover, ... placeholder: {...}, tips: {...}, dialog: {...} }`；
   - 字段、placeholder、tips、dialog 分离清晰。

2. **提示信息设计合理**
   - placeholder 用于输入提示（如“必填，200 字符内”“数字越小越前”）；
   - tips 用于复杂字段说明（course、tags）。

这种结构后续可以直接用于：`setting.app`、其它模块的本地化。

### 4. 公用封装（useListHelpers.js, common.js）

1. **usePagination / useListHelpers 设计合理**
   - `usePagination` 把分页状态和分页事件封装起来；
   - `buildQueryParams` 把 query 对象转换为 k=v 数组，自动过滤空值；
   - `fetchPagedList` 和 `fetchApiList` 提供两种不同风格的列表请求封装；
   - `buildOrderByFromSort` 封装 sort-change -> orderBy 的映射；
   - `useConfirmDelete` 把“删除确认 + 调用接口 + 成功提示”打包。
   对于小团队来说，这已经是非常合适的封装颗粒度。

2. **common.js 提供简单路由工具**
   - linkUrl/back 这类方法方便统一跳转逻辑；
   - 目前体量很小，将来可以慢慢扩展。

---

## 二、建议优化点（优先修改模板，后续新功能跟着走）

下面这些是“如果不改，将来复制多了会持续带来成本”的点，建议优先在题库这套模板上优化，然后其他模块按优化后版本复制。

### 1. 分页状态只保留一份

当前 list.vue 中同时有：

- 来自 `usePagination` 的 `p.pageIndex / p.pageSize / p.totalCount`；
- `datas` 里又维护了一份 `pageIndex / pageSize / totalCount`。

问题：

- 状态重复，后续修改（例如改默认页大小、重置页码）时要记得维护两份；
- 容易出现一个地方忘记更新，导致 UI 或请求参数不一致。

建议：

- 在模板中**只保留 `p` 这一份分页状态**：
  - 列表请求使用 `p.pageIndex / p.pageSize`；
  - Pager 直接绑 `p.pageIndex / p.pageSize / p.totalCount`；
  - datas 中移除重复的分页字段。

### 2. 删除逻辑统一使用 useConfirmDelete

现在的情况：

- useListHelpers 已经提供 `useConfirmDelete(proxy)`，封装了 confirm + 调用接口 + 提示；
- 但 testing/bank/list.vue 的 `deleteByIds` 仍然使用手写 `proxy.$confirm(...)`。

问题：

- 每个模块都复制一份 confirm 代码，文案、按钮文字、交互风格可能会逐渐不一致；
- 以后要统一“删除提示文案”“是否显示 loading”等，就需要改一圈。

建议：

- 从题库列表开始，改成使用 `useConfirmDelete`：
  - 传入 url/method/payload 和 onSuccess 回调；
  - 把“确认弹窗 + 提示 + 刷新列表”都交给统一封装。
- 后续新模块一律用这个封装，删除交互保持一致。

### 3. JSON Patch 行内更新抽一层小封装

现在每个列表都会写类似的函数：

- `updateField(id, path, val)` -> 设置 loading -> 调用 `xxxApi.patchXxx(id, [{ op: 'replace', path, value: val }])` -> finally 取消 loading。

问题：

- 模板复制时容易一处漏改 API 名；
- 错误处理、loading 控制写法不统一。

建议：

- 在 composables 增加一个简单的工具（比如叫 `usePatchField`）：
  - 接受一个 `apiPatchMethod`（例如 `TestingApi.patchBank`）；
  - 返回 `patchField(id, path, value)`；
  - 内部处理 loading 和 try/catch。
- 列表里只负责调用 `patchField`，避免在各个页面手写 Patch 数组。

### 4. 日志打印控制在开发环境

在 `useListHelpers.fetchApiList` 里有：

- `console.log('API Response:', res)`。

问题：

- 如果不控制环境，生产环境也会打很多 log，污染浏览器控制台；
- 新人复制模板时几乎不会主动删掉它。

建议：

- 在封装内部判断环境（如通过 `process.env.NODE_ENV === 'development'` 或项目已有的环境变量）；
- 只在开发模式打印；
- 或者干脆删掉，交给浏览器网络面板排查。

### 5. 课程 options 获取方式统一

当前：

- 列表页使用 `/api/learning/courses/options?limit=100`；
- 编辑页使用 `/api/learning/courses`。

问题：

- 两边用的是不同接口，新人看代码会困惑“为什么两个接口不一样”；
- 将来如果后端调整接口，可能会出现只改了一个地方，另一个漏掉。

建议：

- 统一成“轻量 options 接口”（比如 `/api/learning/courses/options`）；
- 在前端封装一个 `LearningApi.getCourseOptions`（或类似命名），供列表和编辑复用；
- 模板中只出现 `LearningApi.getCourseOptions`，不直接写 URL 字符串。

### 6. 硬编码字符串适度抽离成常量

示例：

- `'ActiveStatus'`（枚举名称）；
- 默认排序 `'SortOrder,-Id'`；
- `'/api/learning/courses/options?limit=100'` 等。

这些如果在多个模块里都复制，后面改枚举名或默认排序规则时会很痛苦。

建议：

- 对于“会在多个模块用到”的字符串，抽到小常量文件或枚举/配置里：
  - 比如 `const ENUM_ACTIVE_STATUS = 'ActiveStatus'`；
  - 或在 enumStore 里提供统一的常量。
- 对于 URL，尽量通过 API 模块统一封装，而不是散落在各个页面。

### 7. 校验消息文案更精细一些

在 edit.vue 中：

- name 字段的 rules 同时用了 `required` 和 `max`，但两条 rule 的 message 文案一样；
- sortOrder 的 rules 也是同一个 message。

这不会影响功能，但从体验角度，可以稍微精细一点：

- required 用“必填，xxx 字符内”；
- max 用“长度不能超过 xxx 字符”；
- pattern 用“请输入数字”之类。

并且这些文案都放在 i18n 里，后续统一修改会更方便。

---

## 三、总结：这套模板适不适合小团队长期复用？

综合上面的分析，这套题库管理前端代码的基础是**足够好的**，完全可以作为其他 CRUD 模块的模板，尤其是：

- 列表层面：结构清晰、封装合理（分页、排序、Patch 更新）；
- 编辑层面：弹窗模式、数据初始化、表单校验与提交都比较标准；
- 公共工具层面：useListHelpers 的抽象颗粒度对 10 人团队来说刚刚好。

更重要的是：

- 我上面指出的优化点，都是**局部的小改**，不需要推倒重来；
- 把这些点在“题库模板”上改好之后，再复制到 SysApp、更多 System/Setting 模块，就能把后面的代码质量一起抬上去。

建议的落地顺序：

1. 先在 testing/bank 这套模板上落地上述 7 条优化；
2. 把这份文档当成“团队内部前端 CRUD 模板规范”；
3. 后续新模块统一按优化后的模板来写；
4. 有需要的时候再考虑增加 `usePatchField` 这种小 composable，进一步减少重复。
