<script setup lang="ts">
/**
 * Footer 页脚（共享组件）
 *
 * 统一承载站点页脚的展示：后台 BasicLayout、账号认证页（登录/注册/忘记密码/强制改密）。
 * 内容包括三部分：
 *   1. 版权声明（© 2026-present 简序 · Neat，常驻，登录页同样可见）；
 *   2. 备案信息（ICP 在前、公安在后，业内惯例；有备案号才显示对应链接）。
 * 数据源两种：
 *   1. 外部传入（后台已持有 SiteBaseConfig，直接 prop 传递，不重复请求）；
 *   2. 未传 prop 时组件自行拉取匿名 footprint 接口（认证页未登录场景）。
 */
import { computed, onMounted, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import mpsLogo from '@/assets/images/beian-mps-logo.png'
import httpClient from '@/request/http'

/** footprint 公开接口返回体（与后端匿名接口契约保持一致） */
export interface BeianFootprint {
  /** 主站名称（登录页左上角品牌区 + 版权主体） */
  webName?: string
  /** 系统版本号（登录页左上角展示） */
  webVersion?: string
  icpRecord?: string
  gonganRecord?: string
  company?: string
}

/** Footer 属性：传入则直接用，不传则内部拉取匿名接口 */
export interface FooterProps {
  /** 主站名称（版权主体；缺省回退内置品牌名） */
  webName?: string | null
  /** ICP 备案号（如 浙ICP备18047156号-3）；生成类型可空，允许 null */
  icpRecord?: string | null
  /** 公安备案号（如 浙公网安备33070202666860号）；生成类型可空，允许 null */
  gonganRecord?: string | null
}

const props = defineProps<FooterProps>()

const { t } = useI18n()

/** 版权声明：主体取系统配置主站名，未配置回退内置品牌名（个人项目不写公司/团队名） */
const COPYRIGHT_FALLBACK = '简序 · Neat'

/** 内置数据源（prop 未提供时经匿名接口拉取；默认空对象不影响渲染判断） */
const footprint = ref<BeianFootprint>({})

/** 版权主体：外部 prop 优先，其次接口返回，最后内置品牌名 */
const brandName = computed(() => props.webName ?? footprint.value.webName ?? COPYRIGHT_FALLBACK)

/** 版权行：© 年份范围 主站名 版权所有（主站名可配置，随系统设置联动） */
const COPYRIGHT = computed(() => `© 2026–present ${brandName.value} ${t('common.copyrightSuffix')}`)

/** 用于渲染的备案信息：外部 prop 优先，其次接口返回 */
const display = computed<Required<Pick<BeianFootprint, 'icpRecord' | 'gonganRecord'>>>(() => ({
  icpRecord: props.icpRecord ?? footprint.value.icpRecord ?? '',
  gonganRecord: props.gonganRecord ?? footprint.value.gonganRecord ?? '',
}))

/** 拉取备案信息（匿名接口，失败静默；仅当未通过 prop 提供时执行） */
async function loadFootprint() {
  try {
    const res = await httpClient.get('/api/admin/system/config/footprint')
    footprint.value = Array.isArray(res) ? {} : ((res as BeianFootprint) ?? {})
  }
  catch {
    footprint.value = {}
  }
}

onMounted(() => {
  // prop 未提供（undefined）才拉取；显式传空串视为"外部已决定不显示"，不重复请求
  if (props.icpRecord === undefined && props.gonganRecord === undefined) {
    loadFootprint()
  }
})
</script>

<template>
  <footer class="beian-footer">
    <!-- ICP 备案：纯文字链接（工信部无官方图标，行业内规范用法） -->
    <a
      v-if="display.icpRecord"
      href="https://beian.miit.gov.cn"
      target="_blank"
      rel="noopener noreferrer"
      class="beian-link"
    >
      {{ display.icpRecord }}
    </a>
    <!-- 公安备案：官方 logo + 备案号（链接公安平台） -->
    <a
      v-if="display.gonganRecord"
      href="https://beian.mps.gov.cn"
      target="_blank"
      rel="noopener noreferrer"
      class="beian-link beian-gongan"
    >
      <img :src="mpsLogo" class="beian-logo" alt="公安备案">
      <span>{{ display.gonganRecord }}</span>
    </a>
    <!-- 版权声明：随组件自带，后台与认证页（登录/注册/忘记密码/强制改密）统一可见 -->
    <span class="beian-copyright">{{ COPYRIGHT }}</span>
    <slot />
  </footer>
</template>

<style lang="scss" scoped>
.beian-footer {
  display: flex;
  flex-wrap: wrap;
  justify-content: center;
  align-items: center;
  gap: 2px 18px;
  font-size: 12px;
  line-height: 1.6;
  color: currentColor;

  .beian-link {
    display: inline-flex;
    align-items: center;
    gap: 4px;
    color: inherit;
    text-decoration: none;

    &:hover {
      color: var(--el-color-primary);
    }
  }

  .beian-logo {
    width: 14px;
    height: 14px;
    object-fit: contain;
    vertical-align: -2px;
  }

  /* 版权声明：与备案信息同排，弱化但不至于不可见 */
  .beian-copyright {
    opacity: 0.85;
  }
}
</style>
