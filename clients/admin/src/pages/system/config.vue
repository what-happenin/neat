<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import type { AccountRegisterConfig, EmailConfig, SecurityPolicyConfig, SiteBaseConfig, StorageConfig } from '@/api/generated/system'
import { QuestionFilled } from '@element-plus/icons-vue'
import { getCurrentInstance, reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { ConfigApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import PageForm from '@/components/layout/PageForm.vue'
import UploadText from '@/components/upload/UploadText.vue'

/** 补上 element-plus 的全局属性 $message 类型（项目未引入 element-plus/global，运行期由 ElementPlus 安装注入） */
type ProxyWithMessage = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 系统设置表单模型：各配置 DTO 的并集 + 页面自定义标记位 */
type ConfigModel = Partial<SiteBaseConfig & EmailConfig & StorageConfig & AccountRegisterConfig & SecurityPolicyConfig> & {
  emailHasPassword?: boolean
  storageHasSecret?: boolean
}

const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
const configApi = createApi(ConfigApi)
const editFormRef = ref<FormInstance | null>(null)

// 定义校验规则
const rules: FormRules = {
  webName: [{ required: true, message: '请填写主站名称', trigger: 'blur' }],
  webUrl: [{ required: true, message: '请填写主站域名', trigger: 'blur' }],
  webVersion: [{ required: true, message: '请填写系统版本号', trigger: 'blur' }],
  emailSmtp: [{ required: true, message: '请填写SMTP服务器', trigger: 'blur' }],
  emailPort: [{ required: true, message: '请填写SMTP端口', trigger: 'blur' }],
  emailFrom: [{ required: true, message: '请填写发件人地址', trigger: 'blur' }],
  emailUserName: [{ required: true, message: '请填写邮箱账号', trigger: 'blur' }],
  filePath: [{ required: true, message: '请填写上传目录名', trigger: 'blur' }],
  fileExtension: [{ required: true, message: '请填写文件上传类型', trigger: 'blur' }],
  // 更多校验规则可按需添加
}

const datas = reactive<{
  activeTab: string
  loading: boolean
  model: ConfigModel
}>({
  activeTab: 'info',
  loading: false,
  model: {
    // 初始化默认值，防止 undefined
    webStatus: 0,
    emailSSL: 0,
    fileSave: 2,
    fileRemote: 0,
    watermarkType: 0,
    provider: 'Local',
    // 安全策略默认档位（后端亦有兜底，此处仅为让下拉可显）
    passwordComplexityLevel: 'MEDIUM',
    maxFailedAttempts: 5,
    lockMinutes: 15,
    maxSessions: 20,
    // Flags
    emailHasPassword: false,
    storageHasSecret: false,
  },
})

// 初始化数据
async function initData() {
  datas.loading = true
  try {
    // 并行加载所有配置
    const [siteRes, emailRes, storageRes, memberRes, securityRes] = await Promise.all([
      configApi.apiAdminSystemConfigSiteBaseGet(),
      configApi.apiAdminSystemConfigEmailGet(),
      configApi.apiAdminSystemConfigStorageGet(),
      configApi.apiAdminSystemConfigRegisterGet(),
      configApi.apiAdminSystemConfigSecurityPolicyGet(),
    ])

    // 合并数据到 model（生成客户端 returnRaw 模式返回原始 AxiosResponse，这里按响应体形状收窄，运行期不变）
    Object.assign(datas.model, (siteRes.data as unknown as SiteBaseConfig) || {})

    // Email Map
    const emailData = (emailRes.data as unknown as EmailConfig) || {}
    Object.assign(datas.model, emailData)
    datas.model.emailHasPassword = emailData.hasPassword

    // Storage Map
    const storageData = (storageRes.data as unknown as StorageConfig) || {}
    Object.assign(datas.model, storageData)
    datas.model.storageHasSecret = storageData.hasSecret

    // Member Map
    const memberData = (memberRes.data as unknown as AccountRegisterConfig) || {}
    Object.assign(datas.model, memberData)

    // Security Map
    const securityData = (securityRes.data as unknown as SecurityPolicyConfig) || {}
    Object.assign(datas.model, securityData)
  }
  catch (e) {
    console.error('加载配置失败', e)
  }
  finally {
    datas.loading = false
  }
}

// 保存当前 Tab
async function saveTab(tabName: string) {
  datas.loading = true
  try {
    let res: unknown = null
    if (tabName === 'info') {
      // 提取 SiteBaseConfig 字段
      const payload = {
        webName: datas.model.webName,
        webLogo: datas.model.webLogo,
        webUrl: datas.model.webUrl,
        webVersion: datas.model.webVersion,
        webCompany: datas.model.webCompany,
        webAddress: datas.model.webAddress,
        webTel: datas.model.webTel,
        webFax: datas.model.webFax,
        webMail: datas.model.webMail,
        webIcpRecord: datas.model.webIcpRecord,
        webStatus: datas.model.webStatus,
        webCloseReason: datas.model.webCloseReason,
      }
      res = await configApi.apiAdminSystemConfigSiteBasePost(payload as SiteBaseConfig)
    }
    else if (tabName === 'email') {
      const payload = {
        emailSmtp: datas.model.emailSmtp,
        emailSSL: datas.model.emailSSL,
        emailPort: datas.model.emailPort,
        emailFrom: datas.model.emailFrom,
        emailUserName: datas.model.emailUserName,
        emailNickname: datas.model.emailNickname,
      }
      res = await configApi.apiAdminSystemConfigEmailPost(payload)
    }
    else if (tabName === 'member') {
      const payload = {
        regStatus: datas.model.regStatus,
        regVerify: datas.model.regVerify,
        regMsgStatus: datas.model.regMsgStatus,
        regMsgTxt: datas.model.regMsgTxt,
        regKeywords: datas.model.regKeywords,
        regCtrl: datas.model.regCtrl,
        regCodeCtrl: datas.model.regCodeCtrl,
        regCodeLength: datas.model.regCodeLength,
        regSmsExpired: datas.model.regSmsExpired,
        regEmailExpired: datas.model.regEmailExpired,
        regRules: datas.model.regRules,
        regRulesTxt: datas.model.regRulesTxt,
        defaultRole: datas.model.defaultRole,
      }
      res = await configApi.apiAdminSystemConfigRegisterPost(payload as AccountRegisterConfig)
    }
    else if (tabName === 'security') {
      // 提取 SecurityPolicyConfig 字段
      const payload = {
        passwordComplexityLevel: datas.model.passwordComplexityLevel,
        maxFailedAttempts: datas.model.maxFailedAttempts,
        lockMinutes: datas.model.lockMinutes,
        maxSessions: datas.model.maxSessions,
      }
      res = await configApi.apiAdminSystemConfigSecurityPolicyPost(payload as SecurityPolicyConfig)
    }
    else if (tabName === 'upload') {
      // 提取 StorageConfig 字段
      // 注意排除 sms/email/sitebase 的字段，或者明确指定 Storage 字段
      // 这里使用解构提取已知字段
      const {
        provider,
        bucketName,
        publicDomain,
        filePath,
        fileSave,
        fileRemote,
        fileExtension,
        videoExtension,
        attachSize,
        videoSize,
        imgSize,
        imgMaxHeight,
        imgMaxWidth,
        thumbnailHeight,
        thumbnailWidth,
        thumbnailMode,
        watermarkType,
        watermarkPosition,
        watermarkPic,
        watermarkImgQuality,
        watermarkTransparency,
        watermarkFont,
        watermarkText,
        watermarkFontSize,
      } = datas.model

      const payload = {
        provider,
        bucketName,
        publicDomain,
        filePath,
        fileSave,
        fileRemote,
        fileExtension,
        videoExtension,
        attachSize,
        videoSize,
        imgSize,
        imgMaxHeight,
        imgMaxWidth,
        thumbnailHeight,
        thumbnailWidth,
        thumbnailMode,
        watermarkType,
        watermarkPosition,
        watermarkPic,
        watermarkImgQuality,
        watermarkTransparency,
        watermarkFont,
        watermarkText,
        watermarkFontSize,
      }
      res = await configApi.apiAdminSystemConfigStoragePost(payload)
    }

    if (res) {
      proxy.$message.success('保存成功')
    }
  }
  catch (e) {
    console.error('保存失败', e)
  }
  finally {
    datas.loading = false
  }
}

// 短信平台配置与"发送测试短信"已随后端重构（清理 SmsService）一并移除：
// ConfigController 不再提供 sms 端点与 SmsConfig 契约，相关入口不再展示。

initData()
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: '系统管理' }, { title: '系统设置' }]">
    <PageForm title="系统设置">
      <el-form
        ref="editFormRef"
        v-loading="datas.loading"
        :model="datas.model"
        :rules="rules"
        label-width="120px"
      >
        <el-tabs v-model="datas.activeTab">
          <!-- 基础站点配置 -->
          <el-tab-pane label="基本信息" name="info">
            <div class="tab-content">
              <el-form-item prop="webName" label="主站名称">
                <el-input v-model="datas.model.webName" placeholder="任意字符，控制在255字符内" />
              </el-form-item>
              <el-form-item prop="webUrl" label="主站域名">
                <el-input v-model="datas.model.webUrl" placeholder="必填，以http://开头" />
              </el-form-item>
              <el-form-item prop="webLogo" label="主站LOGO">
                <UploadText v-model="datas.model.webLogo" placeholder="请上传文件" exts="jpg,jpeg,png,gif,webp" :size="1024" />
              </el-form-item>
              <el-form-item prop="webVersion" label="系统版本">
                <el-input v-model="datas.model.webVersion" placeholder="必填，系统版本号" />
              </el-form-item>
              <el-form-item label="公司名称">
                <el-input v-model="datas.model.webCompany" placeholder="可空，控制在128字符内" />
              </el-form-item>
              <el-form-item label="通讯地址">
                <el-input v-model="datas.model.webAddress" placeholder="可空，控制在128字符内" />
              </el-form-item>
              <el-form-item label="联系电话">
                <el-input v-model="datas.model.webTel" placeholder="可空，区号+电话号码" />
              </el-form-item>
              <el-form-item label="传真号码">
                <el-input v-model="datas.model.webFax" placeholder="可空，区号+传真号码" />
              </el-form-item>
              <el-form-item label="管理员邮箱">
                <el-input v-model="datas.model.webMail" placeholder="可空，电子邮箱格式" />
              </el-form-item>
              <el-form-item label="主站备案号">
                <el-input v-model="datas.model.webIcpRecord" placeholder="可空，控制在128字符内" />
              </el-form-item>
              <el-form-item label="网站运行状态">
                <el-switch v-model="datas.model.webStatus" :active-value="0" :inactive-value="1" />
              </el-form-item>
              <el-form-item label="网站关闭原因">
                <el-input v-model="datas.model.webCloseReason" type="textarea" :rows="3" maxlength="512" show-word-limit />
              </el-form-item>
            </div>
          </el-tab-pane>

          <!-- 邮件服务配置 -->
          <el-tab-pane label="邮箱设置" name="email">
            <div class="tab-content">
              <el-form-item label="SSL加密连接">
                <el-switch v-model="datas.model.emailSSL" :active-value="1" :inactive-value="0" />
              </el-form-item>
              <el-form-item prop="emailSmtp" label="STMP服务器">
                <el-input v-model="datas.model.emailSmtp" placeholder="发送邮件的SMTP服务器地址" />
              </el-form-item>
              <el-form-item prop="emailPort" label="SMTP端口">
                <el-input v-model="datas.model.emailPort" placeholder="SMTP服务器端口，一般是25" />
              </el-form-item>
              <el-form-item prop="emailFrom" label="发件人地址">
                <el-input v-model="datas.model.emailFrom" placeholder="发件人邮箱地址" />
              </el-form-item>
              <el-form-item prop="emailUserName" label="邮箱账号">
                <el-input v-model="datas.model.emailUserName" />
              </el-form-item>
              <el-form-item label="邮箱密码">
                <el-tag v-if="datas.model.emailHasPassword" type="success">
                  ✅ 密码已通过环境变量配置
                </el-tag>
                <el-tag v-else type="danger">
                  ❌ 未检测到环境变量密码
                </el-tag>
                <div class="form-tip">
                  请在环境变量中配置 EmailSettings:Password
                </div>
              </el-form-item>
              <el-form-item prop="emailNickname" label="发件人昵称">
                <el-input v-model="datas.model.emailNickname" placeholder="邮件里显示的昵称" />
              </el-form-item>
            </div>
          </el-tab-pane>

          <!-- 存储服务配置 -->
          <el-tab-pane label="上传设置" name="upload">
            <div class="tab-content">
              <el-form-item prop="provider" label="文件服务器">
                <el-radio-group v-model="datas.model.provider">
                  <el-radio-button value="Local">
                    本地存储
                  </el-radio-button>
                  <el-radio-button value="AliyunOss">
                    阿里云 OSS
                  </el-radio-button>
                </el-radio-group>
              </el-form-item>

              <!-- OSS 配置 -->
              <template v-if="datas.model.provider === 'AliyunOss'">
                <el-form-item label="密钥配置">
                  <el-tag v-if="datas.model.storageHasSecret" type="success">
                    ✅ 密钥已通过环境变量配置
                  </el-tag>
                  <el-tag v-else type="danger">
                    ❌ 未检测到环境变量密钥
                  </el-tag>
                </el-form-item>
                <el-form-item prop="bucketName" label="Bucket 名称">
                  <el-input v-model="datas.model.bucketName" placeholder="Bucket Name" />
                </el-form-item>
                <el-form-item prop="publicDomain" label="访问域名">
                  <el-input v-model="datas.model.publicDomain" placeholder="建议配置CDN/自定义域名，示例：https://static.xxx.com" />
                </el-form-item>
              </template>

              <el-form-item prop="filePath" label="上传目录名">
                <el-input v-model="datas.model.filePath" placeholder="文件夹目录名称" />
              </el-form-item>
              <el-form-item prop="fileSave" label="文件保存方式">
                <el-select v-model="datas.model.fileSave" placeholder="请选择...">
                  <el-option label="按年月日每天一个目录" :value="1" />
                  <el-option label="按年月/日/存入不同目录" :value="2" />
                </el-select>
              </el-form-item>
              <el-form-item label="编辑器图片">
                <el-radio-group v-model="datas.model.fileRemote">
                  <el-radio-button :value="0">
                    禁止下载
                  </el-radio-button>
                  <el-radio-button :value="1">
                    自动下载
                  </el-radio-button>
                </el-radio-group>
              </el-form-item>
              <el-form-item prop="fileExtension" label="文件上传类型">
                <el-input v-model="datas.model.fileExtension" placeholder="以英文逗号分隔开,如:“jpg,png”" />
              </el-form-item>
              <el-form-item prop="videoExtension" label="视频上传类型">
                <el-input v-model="datas.model.videoExtension" placeholder="以英文逗号分隔开,如:“mp4,flv”" />
              </el-form-item>
              <el-form-item prop="attachSize" label="附件上传大小">
                <el-input v-model="datas.model.attachSize" placeholder="单位KB，0不限制">
                  <template #append>
                    KB
                  </template>
                </el-input>
              </el-form-item>
              <el-form-item prop="videoSize" label="视频上传大小">
                <el-input v-model="datas.model.videoSize" placeholder="单位KB，0不限制">
                  <template #append>
                    KB
                  </template>
                </el-input>
              </el-form-item>
              <el-form-item prop="imgSize" label="图片上传大小">
                <el-input v-model="datas.model.imgSize" placeholder="单位KB，0不限制">
                  <template #append>
                    KB
                  </template>
                </el-input>
              </el-form-item>
              <el-form-item label="图片最大尺寸">
                <el-col :span="11">
                  <el-form-item prop="imgMaxHeight">
                    <el-input v-model="datas.model.imgMaxHeight" style="width:100%;" placeholder="高度">
                      <template #append>
                        高/px
                      </template>
                    </el-input>
                  </el-form-item>
                </el-col>
                <el-col class="line" :span="2">
                  *
                </el-col>
                <el-col :span="11">
                  <el-form-item prop="imgMaxWidth">
                    <el-input v-model="datas.model.imgMaxWidth" style="width:100%;" placeholder="宽度">
                      <template #append>
                        宽/px
                      </template>
                    </el-input>
                  </el-form-item>
                </el-col>
              </el-form-item>
              <el-form-item label="缩略图尺寸">
                <el-col :span="11">
                  <el-form-item prop="thumbnailHeight">
                    <el-input v-model="datas.model.thumbnailHeight" style="width:100%;" placeholder="高度">
                      <template #append>
                        高/px
                      </template>
                    </el-input>
                  </el-form-item>
                </el-col>
                <el-col class="line" :span="2">
                  *
                </el-col>
                <el-col :span="11">
                  <el-form-item prop="thumbnailWidth">
                    <el-input v-model="datas.model.thumbnailWidth" style="width:100%;" placeholder="宽度">
                      <template #append>
                        宽/px
                      </template>
                    </el-input>
                  </el-form-item>
                </el-col>
              </el-form-item>
              <el-form-item prop="thumbnailMode" label="缩略图生成方式">
                <el-radio-group v-model="datas.model.thumbnailMode">
                  <el-radio-button value="Cut">
                    中心裁剪
                  </el-radio-button>
                  <el-radio-button value="HW">
                    两边补白
                  </el-radio-button>
                </el-radio-group>
              </el-form-item>

              <!-- 水印设置暂略，保持原样但绑定到 model 即可 -->
              <el-form-item prop="watermarkType" label="图片水印类型">
                <el-radio-group v-model="datas.model.watermarkType">
                  <el-radio-button :value="0">
                    不启用
                  </el-radio-button>
                  <el-radio-button :value="1">
                    文字水印
                  </el-radio-button>
                  <el-radio-button :value="2">
                    图片水印
                  </el-radio-button>
                </el-radio-group>
              </el-form-item>
              <el-form-item v-if="datas.model.watermarkType === 1" prop="watermarkText" label="水印文字">
                <el-input v-model="datas.model.watermarkText" placeholder="文字水印的内容" />
              </el-form-item>
            <!-- 其他水印字段简化处理，确保 backend DTO 包含即可 -->
            </div>
          </el-tab-pane>

          <!-- 会员配置 -->
          <el-tab-pane label="会员配置" name="member">
            <div class="tab-content">
              <el-form-item label="注册设置">
                <el-radio-group v-model="datas.model.regStatus">
                  <el-radio-button :value="0">
                    开放注册
                  </el-radio-button>
                  <el-radio-button :value="1">
                    关闭注册
                  </el-radio-button>
                </el-radio-group>
              </el-form-item>
              <el-form-item label="注册审核">
                <el-radio-group v-model="datas.model.regVerify">
                  <el-radio-button :value="0">
                    不需要
                  </el-radio-button>
                  <el-radio-button :value="1">
                    人工审核
                  </el-radio-button>
                </el-radio-group>
              </el-form-item>
              <el-form-item label="默认注册角色">
                <el-input v-model="datas.model.defaultRole" placeholder="注册用户默认角色名（如 Member）" />
              </el-form-item>
              <el-form-item label="注册间隔限制">
                <el-input v-model="datas.model.regCtrl" placeholder="IP注册间隔限制(小时)，0不限制">
                  <template #append>
                    小时
                  </template>
                </el-input>
              </el-form-item>
              <el-form-item label="保留关键字">
                <el-input v-model="datas.model.regKeywords" placeholder="用户名保留关键字，逗号分隔" />
              </el-form-item>

              <el-divider content-position="left">
                验证码设置
              </el-divider>
              <el-form-item label="验证码位数">
                <el-input-number v-model="datas.model.regCodeLength" :min="4" :max="8" />
              </el-form-item>
              <el-form-item label="发送间隔">
                <el-input v-model="datas.model.regCodeCtrl" placeholder="验证码发送间隔(分钟)">
                  <template #append>
                    分钟
                  </template>
                </el-input>
              </el-form-item>
              <el-form-item label="短信有效期">
                <el-input v-model="datas.model.regSmsExpired" placeholder="短信验证码有效期(分钟)">
                  <template #append>
                    分钟
                  </template>
                </el-input>
              </el-form-item>
              <el-form-item label="邮件有效期">
                <el-input v-model="datas.model.regEmailExpired" placeholder="邮件链接有效期(天)">
                  <template #append>
                    天
                  </template>
                </el-input>
              </el-form-item>

              <el-divider content-position="left">
                欢迎消息
              </el-divider>
              <el-form-item label="发送方式">
                <el-radio-group v-model="datas.model.regMsgStatus">
                  <el-radio-button :value="0">
                    不发送
                  </el-radio-button>
                  <el-radio-button :value="1">
                    站内信
                  </el-radio-button>
                  <el-radio-button :value="2">
                    邮件
                  </el-radio-button>
                  <el-radio-button :value="3">
                    短信
                  </el-radio-button>
                </el-radio-group>
              </el-form-item>
              <el-form-item v-if="(datas.model.regMsgStatus ?? 0) > 0" label="消息内容">
                <el-input v-model="datas.model.regMsgTxt" type="textarea" :rows="3" placeholder="欢迎消息内容" />
              </el-form-item>

              <el-divider content-position="left">
                注册协议
              </el-divider>
              <el-form-item label="启用协议">
                <el-switch v-model="datas.model.regRules" :active-value="1" :inactive-value="0" />
              </el-form-item>
              <el-form-item v-if="datas.model.regRules === 1" label="协议内容">
                <el-input v-model="datas.model.regRulesTxt" type="textarea" :rows="5" placeholder="注册许可协议内容" />
              </el-form-item>
            </div>
          </el-tab-pane>

          <!-- 安全设置 -->
          <el-tab-pane label="安全设置" name="security">
            <div class="tab-content">
              <el-divider content-position="left">
                密码策略
              </el-divider>
              <el-form-item label="密码复杂度">
                <el-select v-model="datas.model.passwordComplexityLevel" style="width: 220px;">
                  <el-option label="不校验 (NONE)" value="NONE" />
                  <el-option label="低 (LOW)" value="LOW" />
                  <el-option label="中 (MEDIUM)" value="MEDIUM" />
                  <el-option label="高 (HIGH)" value="HIGH" />
                </el-select>
                <el-tooltip
                  content="NONE 不校验；LOW 长度≥6位；MEDIUM 长度≥8位且含字母数字；HIGH 长度≥10位且同时含大写、小写、数字与特殊字符"
                  placement="top"
                >
                  <el-icon class="qtip">
                    <QuestionFilled />
                  </el-icon>
                </el-tooltip>
              </el-form-item>

              <el-divider content-position="left">
                登录锁定
              </el-divider>
              <el-form-item label="连续失败锁定次数">
                <el-input-number v-model="datas.model.maxFailedAttempts" :min="1" :max="99" />
                <el-tooltip content="同一账号连续登录失败达到该次数即锁定，0 表示不锁定" placement="top">
                  <el-icon class="qtip">
                    <QuestionFilled />
                  </el-icon>
                </el-tooltip>
              </el-form-item>
              <el-form-item label="锁定时长">
                <el-input-number v-model="datas.model.lockMinutes" :min="1" :max="1440">
                  <template #suffix>
                    分钟
                  </template>
                </el-input-number>
                <el-tooltip content="账号锁定后需等待该时长才能再次登录" placement="top">
                  <el-icon class="qtip">
                    <QuestionFilled />
                  </el-icon>
                </el-tooltip>
              </el-form-item>

              <el-divider content-position="left">
                会话控制
              </el-divider>
              <el-form-item label="最大会话数">
                <el-input-number v-model="datas.model.maxSessions" :min="1" :max="999" />
                <el-tooltip content="同一账号允许同时在线的会话数量，超出后最早登录的设备会被强制下线" placement="top">
                  <el-icon class="qtip">
                    <QuestionFilled />
                  </el-icon>
                </el-tooltip>
              </el-form-item>

              <div class="remark">
                说明：安全策略保存后立即生效，无需重启服务；修改密码复杂档位后，新设/重置的密码将按新规则校验。
              </div>
            </div>
          </el-tab-pane>
        </el-tabs>
      </el-form>

      <template #footer>
        <el-button type="primary" :loading="datas.loading" @click="saveTab(datas.activeTab)">
          确认保存
        </el-button>
        <el-button plain @click="$nav.back()">
          返回上一页
        </el-button>
      </template>
    </PageForm>
  </PageContainer>
</template>

<style scoped>
.form-tip {
	font-size: 12px;
	color: #999;
	margin-top: 5px;
	line-height: 1.4;
}
.remark {
	color: #666;
	font-size: 13px;
	line-height: 1.8;
}
</style>
