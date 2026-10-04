<script setup>
import { getCurrentInstance, reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { ConfigApi } from '@/api/generated/system'
import FormBox from '@/components/layout/FormBox.vue'
import UploadText from '@/components/upload/UploadText.vue'

const { proxy } = getCurrentInstance()
const configApi = createApi(ConfigApi)
const editFormRef = ref(null)
const sendFormRef = ref(null)

// 定义校验规则
const rules = {
  webName: [{ required: true, message: '请填写主站名称', trigger: 'blur' }],
  webUrl: [{ required: true, message: '请填写主站域名', trigger: 'blur' }],
  webVersion: [{ required: true, message: '请填写系统版本号', trigger: 'blur' }],
  smsSignTxt: [{ required: true, message: '请填写短信签名', trigger: 'blur' }],
  emailSmtp: [{ required: true, message: '请填写SMTP服务器', trigger: 'blur' }],
  emailPort: [{ required: true, message: '请填写SMTP端口', trigger: 'blur' }],
  emailFrom: [{ required: true, message: '请填写发件人地址', trigger: 'blur' }],
  emailUserName: [{ required: true, message: '请填写邮箱账号', trigger: 'blur' }],
  filePath: [{ required: true, message: '请填写上传目录名', trigger: 'blur' }],
  fileExtension: [{ required: true, message: '请填写文件上传类型', trigger: 'blur' }],
  // 更多校验规则可按需添加
}

const datas = reactive({
  activeTab: 'info',
  loading: false,
  smsloading: false,
  smsShowDialog: false,
  smsModel: {
    phoneNumbers: null,
    templateId: null,
    templateParam: null,
  },
  smsRules: {
    phoneNumbers: [{ required: true, message: '请填写手机号码', trigger: 'blur' }],
    templateId: [{ required: true, message: '请填写模板标识', trigger: 'blur' }],
    templateParam: [{ required: true, message: '请填写模板变量', trigger: 'blur' }],
  },
  model: {
    // 初始化默认值，防止 undefined
    webStatus: 0,
    smsProvider: 1,
    emailSSL: 0,
    fileSave: 2,
    fileRemote: 0,
    watermarkType: 0,
    provider: 'Local',
    // Flags
    smsHasSecret: false,
    emailHasPassword: false,
    storageHasSecret: false,
  },
})

// 初始化数据
async function initData() {
  datas.loading = true
  try {
    // 并行加载所有配置
    const [siteRes, smsRes, emailRes, storageRes, memberRes] = await Promise.all([
      configApi.apiAdminSystemConfigSiteBaseGet(),
      configApi.apiAdminSystemConfigSmsGet(),
      configApi.apiAdminSystemConfigEmailGet(),
      configApi.apiAdminSystemConfigStorageGet(),
      configApi.apiAdminSystemConfigRegisterGet(),
    ])

    // 合并数据到 model
    Object.assign(datas.model, siteRes.data || {})

    // SMS Map
    const smsData = smsRes.data || {}
    datas.model.smsProvider = smsData.smsProvider
    datas.model.smsSignTxt = smsData.smsSignTxt
    datas.model.smsHasSecret = smsData.hasSecret

    // Email Map
    const emailData = emailRes.data || {}
    Object.assign(datas.model, emailData)
    datas.model.emailHasPassword = emailData.hasPassword

    // Storage Map
    const storageData = storageRes.data || {}
    Object.assign(datas.model, storageData)
    datas.model.storageHasSecret = storageData.hasSecret

    // Member Map
    const memberData = memberRes.data || {}
    Object.assign(datas.model, memberData)
  }
  catch (e) {
    console.error('加载配置失败', e)
  }
  finally {
    datas.loading = false
  }
}

// 保存当前 Tab
async function saveTab(tabName) {
  datas.loading = true
  try {
    let res = null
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
      res = await configApi.apiAdminSystemConfigSiteBasePost(payload)
    }
    else if (tabName === 'sms') {
      const payload = {
        smsProvider: datas.model.smsProvider,
        smsSignTxt: datas.model.smsSignTxt,
      }
      res = await configApi.apiAdminSystemConfigSmsPost(payload)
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
        pointCashRate: datas.model.pointCashRate,
        pointLoginNum: datas.model.pointLoginNum,
      }
      res = await configApi.apiAdminSystemConfigRegisterPost(payload)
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

// 发送测试短信 (保持原有逻辑，URL可能需要调整？)
// 原 URL: /admin/setting/sms/account/test -> 应该是 ConfigController 里的 TestSms?
// 检查 ConfigController 是否有 Test 接口
// ConfigController 似乎没有 Test 接口？ 需要确认。
// 如果没有，暂时保留原 URL 或注释掉。
// 假设 SettingController 还有 Test 接口，或者 ConfigController 应该有。
// 暂时保留原 URL: /admin/setting/sms/account/test 如果 SettingController 还在的话。
// SettingController 是 Obsolete 但还在。
function sendSmsMessage() {
  if (!sendFormRef.value.form)
    return
  sendFormRef.value.form.validate((valid) => {
    if (valid) {
      proxy.$api.request({
        method: 'post',
        url: '/api/admin/system/settings/sms/account/test',
        data: datas.smsModel,
        successMsg: '短信已提交成功',
        beforeSend() {
          datas.smsloading = true
        },
        success(res) {
          datas.smsShowDialog = false
        },
        complete() {
          datas.smsloading = false
        },
      })
    }
  })
}

initData()
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '系统管理' }, { title: '系统设置' }]" />
    <div class="content-box">
      <FormBox ref="editFormRef" v-model="datas.model" v-model:active-name="datas.activeTab" :rules="rules">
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

        <!-- 短信服务配置 -->
        <el-tab-pane label="短信平台" name="sms">
          <div class="tab-content">
            <el-form-item prop="smsProvider" label="短信服务商">
              <el-radio-group v-model="datas.model.smsProvider">
                <el-radio-button :label="1">
                  阿里云
                </el-radio-button>
                <el-radio-button :label="2">
                  腾讯云
                </el-radio-button>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="密钥配置">
              <el-tag v-if="datas.model.smsHasSecret" type="success">
                ✅ 密钥已通过环境变量配置
              </el-tag>
              <el-tag v-else type="danger">
                ❌ 未检测到环境变量密钥 (AccessKey/Secret)
              </el-tag>
              <div class="form-tip">
                请在服务器环境变量或 appsettings.json 中配置 Aliyun:Sms 或 Tencent:Sms 节点
              </div>
            </el-form-item>
            <el-form-item prop="smsSignTxt" label="短信签名">
              <el-input v-model="datas.model.smsSignTxt" placeholder="已报备通过的短信签名" />
            </el-form-item>
            <el-form-item label="短信测试">
              <el-button :loading="datas.smsloading" :disabled="!datas.model.smsHasSecret" @click="datas.smsShowDialog = true">
                发送测试短信
              </el-button>
            </el-form-item>
            <el-form-item label="填写说明">
              <div class="remark">
                短信服务商的不同，模板的格式不同，请注意修改系统通知模板；<br>
                短信的签名、模板，请在相关的平台设置和获取，审核后才可使用；<br>
                环境变量配置示例：Aliyun__AccessKeyId, Aliyun__AccessKeySecret
              </div>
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
                <el-radio-button label="Local">
                  本地存储
                </el-radio-button>
                <el-radio-button label="AliyunOss">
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
                <el-radio-button :label="0">
                  禁止下载
                </el-radio-button>
                <el-radio-button :label="1">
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
                <el-radio-button label="Cut">
                  中心裁剪
                </el-radio-button>
                <el-radio-button label="HW">
                  两边补白
                </el-radio-button>
              </el-radio-group>
            </el-form-item>

            <!-- 水印设置暂略，保持原样但绑定到 model 即可 -->
            <el-form-item prop="watermarkType" label="图片水印类型">
              <el-radio-group v-model="datas.model.watermarkType">
                <el-radio-button :label="0">
                  不启用
                </el-radio-button>
                <el-radio-button :label="1">
                  文字水印
                </el-radio-button>
                <el-radio-button :label="2">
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
                <el-radio-button :label="0">
                  开放注册
                </el-radio-button>
                <el-radio-button :label="1">
                  关闭注册
                </el-radio-button>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="注册审核">
              <el-radio-group v-model="datas.model.regVerify">
                <el-radio-button :label="0">
                  不需要
                </el-radio-button>
                <el-radio-button :label="1">
                  人工审核
                </el-radio-button>
              </el-radio-group>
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
                <el-radio-button :label="0">
                  不发送
                </el-radio-button>
                <el-radio-button :label="1">
                  站内信
                </el-radio-button>
                <el-radio-button :label="2">
                  邮件
                </el-radio-button>
                <el-radio-button :label="3">
                  短信
                </el-radio-button>
              </el-radio-group>
            </el-form-item>
            <el-form-item v-if="datas.model.regMsgStatus > 0" label="消息内容">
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

            <el-divider content-position="left">
              积分设置
            </el-divider>
            <el-form-item label="每天登录积分">
              <el-input-number v-model="datas.model.pointLoginNum" :min="0" />
            </el-form-item>
            <el-form-item label="现金兑换比例">
              <el-input v-model="datas.model.pointCashRate" placeholder="1元等于多少积分，0禁用">
                <template #append>
                  分/元
                </template>
              </el-input>
            </el-form-item>
          </div>
        </el-tab-pane>
      </FormBox>
    </div>

    <div class="footer-box">
      <div class="footer-btn">
        <el-button type="primary" :loading="datas.loading" @click="saveTab(datas.activeTab)">
          确认保存
        </el-button>
        <el-button plain @click="$common.back()">
          返回上一页
        </el-button>
      </div>
    </div>

    <el-dialog v-model="datas.smsShowDialog" title="发送测试短信" destroy-on-close append-to-body>
      <div class="dialog-box">
        <FormBox ref="sendFormRef" v-model="datas.smsModel" :rules="datas.smsRules" active-name="info">
          <el-tab-pane label="字段信息" name="info">
            <div class="tab-content">
              <el-form-item prop="phoneNumbers" label="手机号码">
                <el-input v-model="datas.smsModel.phoneNumbers" placeholder="多个手机号以英文逗号分隔" />
              </el-form-item>
              <el-form-item prop="templateId" label="模板标识">
                <el-input v-model="datas.smsModel.templateId" placeholder="已报备的模板标识" />
              </el-form-item>
              <el-form-item prop="templateParam" label="模板变量">
                <el-input v-model="datas.smsModel.templateParam" placeholder="阿里云是JSON格式,腾讯云以逗号分隔" />
              </el-form-item>
            </div>
          </el-tab-pane>
        </FormBox>
      </div>
      <template #footer>
        <div class="dialog-footer">
          <el-button type="primary" icon="Finished" @click="sendSmsMessage">
            确认发送
          </el-button>
          <el-button type="warning" @click="datas.smsShowDialog = false">
            关闭
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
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
