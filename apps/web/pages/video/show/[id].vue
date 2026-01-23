<template>
  <div class="wrapper padb-30">
    <div class="location">
      <el-breadcrumb :separator-icon="ElIconArrowRight">
        <el-breadcrumb-item>当前所在位置</el-breadcrumb-item>
        <el-breadcrumb-item>视频中心</el-breadcrumb-item>
        <el-breadcrumb-item>内容详情</el-breadcrumb-item>
      </el-breadcrumb>
    </div>

    <el-row :gutter="20" justify="space-between">
      <el-col :xs="24" :sm="16" :md="18">
        <!-- 详情 -->
        <channel-page-detail>
          <template #default="data">
            <div v-if="data.isComment">
              <div class="tabs-nav-item">
                <span class="title">相关评论</span>
              </div>
              <channel-comment-page :article-id="data.articleId" :page-size="10" />
            </div>
          </template>
        </channel-page-detail>
      </el-col>
      <el-col :xs="24" :sm="8" :md="6">
        <!-- 最热文章 -->
        <div class="radius-box pad-20">
          <channel-list-bar-top mode="list" to="/video/show/{0}" channel="video" :top="10" order-by="-Click" />
        </div>
        <div class="bar-title mart-20">
          <div class="title">
            相关视频
          </div>
        </div>
        <div class="radius-box mart-20 pad-20">
          <channel-list-bar-rel mode="block" to="/video/show/{0}" :top="10" />
        </div>
      </el-col>
    </el-row>
  </div>
</template>
