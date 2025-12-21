using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DBFactory.Migrations
{
    /// <inheritdoc />
    public partial class AddTableRename1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnswerSheets_members_MemberId",
                table: "AnswerSheets");

            migrationBuilder.DropForeignKey(
                name: "FK_app_advert_banners_app_adverts_AdvertId",
                table: "app_advert_banners");

            migrationBuilder.DropForeignKey(
                name: "FK_article_albums_articles_ArticleId",
                table: "article_albums");

            migrationBuilder.DropForeignKey(
                name: "FK_article_attachs_articles_ArticleId",
                table: "article_attachs");

            migrationBuilder.DropForeignKey(
                name: "FK_article_category_relations_article_categorys_CategoryId",
                table: "article_category_relations");

            migrationBuilder.DropForeignKey(
                name: "FK_article_category_relations_articles_ArticleId",
                table: "article_category_relations");

            migrationBuilder.DropForeignKey(
                name: "FK_article_comment_likes_article_comments_CommentId",
                table: "article_comment_likes");

            migrationBuilder.DropForeignKey(
                name: "FK_article_comments_articles_ArticleId",
                table: "article_comments");

            migrationBuilder.DropForeignKey(
                name: "FK_article_comments_users_UserId",
                table: "article_comments");

            migrationBuilder.DropForeignKey(
                name: "FK_article_contributes_site_channels_ChannelId",
                table: "article_contributes");

            migrationBuilder.DropForeignKey(
                name: "FK_article_field_values_articles_ArticleId",
                table: "article_field_values");

            migrationBuilder.DropForeignKey(
                name: "FK_article_groups_articles_ArticleId",
                table: "article_groups");

            migrationBuilder.DropForeignKey(
                name: "FK_article_groups_member_groups_GroupId",
                table: "article_groups");

            migrationBuilder.DropForeignKey(
                name: "FK_article_label_relations_article_labels_LabelId",
                table: "article_label_relations");

            migrationBuilder.DropForeignKey(
                name: "FK_article_label_relations_articles_ArticleId",
                table: "article_label_relations");

            migrationBuilder.DropForeignKey(
                name: "FK_article_likes_articles_ArticleId",
                table: "article_likes");

            migrationBuilder.DropForeignKey(
                name: "FK_article_likes_users_UserId",
                table: "article_likes");

            migrationBuilder.DropForeignKey(
                name: "FK_articles_site_channels_ChannelId",
                table: "articles");

            migrationBuilder.DropForeignKey(
                name: "FK_managers_users_UserId",
                table: "managers");

            migrationBuilder.DropForeignKey(
                name: "FK_member_attach_records_users_UserId",
                table: "member_attach_records");

            migrationBuilder.DropForeignKey(
                name: "FK_member_balance_records_users_UserId",
                table: "member_balance_records");

            migrationBuilder.DropForeignKey(
                name: "FK_member_messages_users_UserId",
                table: "member_messages");

            migrationBuilder.DropForeignKey(
                name: "FK_member_point_records_users_UserId",
                table: "member_point_records");

            migrationBuilder.DropForeignKey(
                name: "FK_member_recharges_users_UserId",
                table: "member_recharges");

            migrationBuilder.DropForeignKey(
                name: "FK_members_member_groups_GroupId",
                table: "members");

            migrationBuilder.DropForeignKey(
                name: "FK_members_sites_SiteId",
                table: "members");

            migrationBuilder.DropForeignKey(
                name: "FK_members_users_UserId",
                table: "members");

            migrationBuilder.DropForeignKey(
                name: "FK_order_payments_member_recharges_RechargeId",
                table: "order_payments");

            migrationBuilder.DropForeignKey(
                name: "FK_order_payments_site_payments_PaymentId",
                table: "order_payments");

            migrationBuilder.DropForeignKey(
                name: "FK_order_payments_users_UserId",
                table: "order_payments");

            migrationBuilder.DropForeignKey(
                name: "FK_role_claims_roles_RoleId",
                table: "role_claims");

            migrationBuilder.DropForeignKey(
                name: "FK_site_channel_fields_site_channels_ChannelId",
                table: "site_channel_fields");

            migrationBuilder.DropForeignKey(
                name: "FK_site_channels_sites_SiteId",
                table: "site_channels");

            migrationBuilder.DropForeignKey(
                name: "FK_site_domains_sites_SiteId",
                table: "site_domains");

            migrationBuilder.DropForeignKey(
                name: "FK_site_oauth_logins_site_oauths_OAuthId",
                table: "site_oauth_logins");

            migrationBuilder.DropForeignKey(
                name: "FK_site_oauth_logins_users_UserId",
                table: "site_oauth_logins");

            migrationBuilder.DropForeignKey(
                name: "FK_site_oauths_sites_SiteId",
                table: "site_oauths");

            migrationBuilder.DropForeignKey(
                name: "FK_site_payments_payments_PaymentId",
                table: "site_payments");

            migrationBuilder.DropForeignKey(
                name: "FK_site_payments_sites_SiteId",
                table: "site_payments");

            migrationBuilder.DropForeignKey(
                name: "FK_user_claims_users_UserId",
                table: "user_claims");

            migrationBuilder.DropForeignKey(
                name: "FK_user_logins_users_UserId",
                table: "user_logins");

            migrationBuilder.DropForeignKey(
                name: "FK_user_roles_roles_RoleId",
                table: "user_roles");

            migrationBuilder.DropForeignKey(
                name: "FK_user_roles_users_UserId",
                table: "user_roles");

            migrationBuilder.DropForeignKey(
                name: "FK_user_tokens_users_UserId",
                table: "user_tokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_users",
                table: "users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_sites",
                table: "sites");

            migrationBuilder.DropPrimaryKey(
                name: "PK_roles",
                table: "roles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_payments",
                table: "payments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_members",
                table: "members");

            migrationBuilder.DropPrimaryKey(
                name: "PK_managers",
                table: "managers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_articles",
                table: "articles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_areas",
                table: "areas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_user_tokens",
                table: "user_tokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_user_roles",
                table: "user_roles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_user_logins",
                table: "user_logins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_user_claims",
                table: "user_claims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_sysconfig",
                table: "sysconfig");

            migrationBuilder.DropPrimaryKey(
                name: "PK_site_payments",
                table: "site_payments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_site_oauths",
                table: "site_oauths");

            migrationBuilder.DropPrimaryKey(
                name: "PK_site_oauth_logins",
                table: "site_oauth_logins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_site_menus",
                table: "site_menus");

            migrationBuilder.DropPrimaryKey(
                name: "PK_site_domains",
                table: "site_domains");

            migrationBuilder.DropPrimaryKey(
                name: "PK_site_channels",
                table: "site_channels");

            migrationBuilder.DropPrimaryKey(
                name: "PK_site_channel_fields",
                table: "site_channel_fields");

            migrationBuilder.DropPrimaryKey(
                name: "PK_role_claims",
                table: "role_claims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_order_payments",
                table: "order_payments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_notify_templates",
                table: "notify_templates");

            migrationBuilder.DropPrimaryKey(
                name: "PK_member_recharges",
                table: "member_recharges");

            migrationBuilder.DropPrimaryKey(
                name: "PK_member_point_records",
                table: "member_point_records");

            migrationBuilder.DropPrimaryKey(
                name: "PK_member_messages",
                table: "member_messages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_member_groups",
                table: "member_groups");

            migrationBuilder.DropPrimaryKey(
                name: "PK_member_balance_records",
                table: "member_balance_records");

            migrationBuilder.DropPrimaryKey(
                name: "PK_member_attach_records",
                table: "member_attach_records");

            migrationBuilder.DropPrimaryKey(
                name: "PK_manager_menus",
                table: "manager_menus");

            migrationBuilder.DropPrimaryKey(
                name: "PK_manager_menu_models",
                table: "manager_menu_models");

            migrationBuilder.DropPrimaryKey(
                name: "PK_manager_logs",
                table: "manager_logs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_article_likes",
                table: "article_likes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_article_labels",
                table: "article_labels");

            migrationBuilder.DropPrimaryKey(
                name: "PK_article_label_relations",
                table: "article_label_relations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_article_groups",
                table: "article_groups");

            migrationBuilder.DropPrimaryKey(
                name: "PK_article_field_values",
                table: "article_field_values");

            migrationBuilder.DropPrimaryKey(
                name: "PK_article_contributes",
                table: "article_contributes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_article_comments",
                table: "article_comments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_article_comment_likes",
                table: "article_comment_likes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_article_categorys",
                table: "article_categorys");

            migrationBuilder.DropPrimaryKey(
                name: "PK_article_category_relations",
                table: "article_category_relations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_article_attachs",
                table: "article_attachs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_article_albums",
                table: "article_albums");

            migrationBuilder.DropPrimaryKey(
                name: "PK_app_links",
                table: "app_links");

            migrationBuilder.DropPrimaryKey(
                name: "PK_app_feedbacks",
                table: "app_feedbacks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_app_adverts",
                table: "app_adverts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_app_advert_banners",
                table: "app_advert_banners");

            migrationBuilder.RenameTable(
                name: "users",
                newName: "Users");

            migrationBuilder.RenameTable(
                name: "sites",
                newName: "Sites");

            migrationBuilder.RenameTable(
                name: "roles",
                newName: "Roles");

            migrationBuilder.RenameTable(
                name: "payments",
                newName: "Payments");

            migrationBuilder.RenameTable(
                name: "members",
                newName: "Members");

            migrationBuilder.RenameTable(
                name: "managers",
                newName: "Managers");

            migrationBuilder.RenameTable(
                name: "articles",
                newName: "Articles");

            migrationBuilder.RenameTable(
                name: "areas",
                newName: "Areas");

            migrationBuilder.RenameTable(
                name: "user_tokens",
                newName: "UserTokens");

            migrationBuilder.RenameTable(
                name: "user_roles",
                newName: "UserRoles");

            migrationBuilder.RenameTable(
                name: "user_logins",
                newName: "UserLogins");

            migrationBuilder.RenameTable(
                name: "user_claims",
                newName: "UserClaims");

            migrationBuilder.RenameTable(
                name: "sysconfig",
                newName: "SysConfigs");

            migrationBuilder.RenameTable(
                name: "site_payments",
                newName: "SitePayments");

            migrationBuilder.RenameTable(
                name: "site_oauths",
                newName: "SiteOAuths");

            migrationBuilder.RenameTable(
                name: "site_oauth_logins",
                newName: "SiteOAuthLogins");

            migrationBuilder.RenameTable(
                name: "site_menus",
                newName: "SiteMenus");

            migrationBuilder.RenameTable(
                name: "site_domains",
                newName: "SiteDomains");

            migrationBuilder.RenameTable(
                name: "site_channels",
                newName: "SiteChannels");

            migrationBuilder.RenameTable(
                name: "site_channel_fields",
                newName: "SiteChannelFields");

            migrationBuilder.RenameTable(
                name: "role_claims",
                newName: "RoleClaims");

            migrationBuilder.RenameTable(
                name: "order_payments",
                newName: "OrderPayments");

            migrationBuilder.RenameTable(
                name: "notify_templates",
                newName: "NotifyTemplates");

            migrationBuilder.RenameTable(
                name: "member_recharges",
                newName: "MemberRecharges");

            migrationBuilder.RenameTable(
                name: "member_point_records",
                newName: "MemberPointRecords");

            migrationBuilder.RenameTable(
                name: "member_messages",
                newName: "MemberMessages");

            migrationBuilder.RenameTable(
                name: "member_groups",
                newName: "MemberGroups");

            migrationBuilder.RenameTable(
                name: "member_balance_records",
                newName: "MemberBalanceRecords");

            migrationBuilder.RenameTable(
                name: "member_attach_records",
                newName: "MemberAttachRecords");

            migrationBuilder.RenameTable(
                name: "manager_menus",
                newName: "ManagerMenus");

            migrationBuilder.RenameTable(
                name: "manager_menu_models",
                newName: "ManagerMenuModels");

            migrationBuilder.RenameTable(
                name: "manager_logs",
                newName: "ManagerLogs");

            migrationBuilder.RenameTable(
                name: "article_likes",
                newName: "ArticleLikes");

            migrationBuilder.RenameTable(
                name: "article_labels",
                newName: "ArticleLabels");

            migrationBuilder.RenameTable(
                name: "article_label_relations",
                newName: "ArticleLabelRelations");

            migrationBuilder.RenameTable(
                name: "article_groups",
                newName: "ArticleGroups");

            migrationBuilder.RenameTable(
                name: "article_field_values",
                newName: "ArticleFieldValues");

            migrationBuilder.RenameTable(
                name: "article_contributes",
                newName: "ArticleContributes");

            migrationBuilder.RenameTable(
                name: "article_comments",
                newName: "ArticleComments");

            migrationBuilder.RenameTable(
                name: "article_comment_likes",
                newName: "ArticleCommentLikes");

            migrationBuilder.RenameTable(
                name: "article_categorys",
                newName: "ArticleCategorys");

            migrationBuilder.RenameTable(
                name: "article_category_relations",
                newName: "ArticleCategoryRelations");

            migrationBuilder.RenameTable(
                name: "article_attachs",
                newName: "ArticleAttachs");

            migrationBuilder.RenameTable(
                name: "article_albums",
                newName: "ArticleAlbums");

            migrationBuilder.RenameTable(
                name: "app_links",
                newName: "Links");

            migrationBuilder.RenameTable(
                name: "app_feedbacks",
                newName: "Feedbacks");

            migrationBuilder.RenameTable(
                name: "app_adverts",
                newName: "Adverts");

            migrationBuilder.RenameTable(
                name: "app_advert_banners",
                newName: "AdvertBanners");

            migrationBuilder.RenameIndex(
                name: "IX_members_UserId",
                table: "Members",
                newName: "IX_Members_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_members_SiteId",
                table: "Members",
                newName: "IX_Members_SiteId");

            migrationBuilder.RenameIndex(
                name: "IX_members_GroupId",
                table: "Members",
                newName: "IX_Members_GroupId");

            migrationBuilder.RenameIndex(
                name: "IX_managers_UserId",
                table: "Managers",
                newName: "IX_Managers_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_articles_ChannelId",
                table: "Articles",
                newName: "IX_Articles_ChannelId");

            migrationBuilder.RenameIndex(
                name: "IX_user_roles_RoleId",
                table: "UserRoles",
                newName: "IX_UserRoles_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_user_logins_UserId",
                table: "UserLogins",
                newName: "IX_UserLogins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_user_claims_UserId",
                table: "UserClaims",
                newName: "IX_UserClaims_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_site_payments_SiteId",
                table: "SitePayments",
                newName: "IX_SitePayments_SiteId");

            migrationBuilder.RenameIndex(
                name: "IX_site_payments_PaymentId",
                table: "SitePayments",
                newName: "IX_SitePayments_PaymentId");

            migrationBuilder.RenameIndex(
                name: "IX_site_oauths_SiteId",
                table: "SiteOAuths",
                newName: "IX_SiteOAuths_SiteId");

            migrationBuilder.RenameIndex(
                name: "IX_site_oauth_logins_UserId",
                table: "SiteOAuthLogins",
                newName: "IX_SiteOAuthLogins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_site_oauth_logins_OAuthId",
                table: "SiteOAuthLogins",
                newName: "IX_SiteOAuthLogins_OAuthId");

            migrationBuilder.RenameIndex(
                name: "IX_site_domains_SiteId",
                table: "SiteDomains",
                newName: "IX_SiteDomains_SiteId");

            migrationBuilder.RenameIndex(
                name: "IX_site_channels_SiteId",
                table: "SiteChannels",
                newName: "IX_SiteChannels_SiteId");

            migrationBuilder.RenameIndex(
                name: "IX_site_channel_fields_ChannelId",
                table: "SiteChannelFields",
                newName: "IX_SiteChannelFields_ChannelId");

            migrationBuilder.RenameIndex(
                name: "IX_role_claims_RoleId",
                table: "RoleClaims",
                newName: "IX_RoleClaims_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_order_payments_UserId",
                table: "OrderPayments",
                newName: "IX_OrderPayments_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_order_payments_RechargeId",
                table: "OrderPayments",
                newName: "IX_OrderPayments_RechargeId");

            migrationBuilder.RenameIndex(
                name: "IX_order_payments_PaymentId",
                table: "OrderPayments",
                newName: "IX_OrderPayments_PaymentId");

            migrationBuilder.RenameIndex(
                name: "IX_member_recharges_UserId",
                table: "MemberRecharges",
                newName: "IX_MemberRecharges_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_member_point_records_UserId",
                table: "MemberPointRecords",
                newName: "IX_MemberPointRecords_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_member_messages_UserId",
                table: "MemberMessages",
                newName: "IX_MemberMessages_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_member_balance_records_UserId",
                table: "MemberBalanceRecords",
                newName: "IX_MemberBalanceRecords_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_member_attach_records_UserId",
                table: "MemberAttachRecords",
                newName: "IX_MemberAttachRecords_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_article_likes_UserId",
                table: "ArticleLikes",
                newName: "IX_ArticleLikes_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_article_likes_ArticleId",
                table: "ArticleLikes",
                newName: "IX_ArticleLikes_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_article_label_relations_LabelId",
                table: "ArticleLabelRelations",
                newName: "IX_ArticleLabelRelations_LabelId");

            migrationBuilder.RenameIndex(
                name: "IX_article_label_relations_ArticleId",
                table: "ArticleLabelRelations",
                newName: "IX_ArticleLabelRelations_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_article_groups_GroupId",
                table: "ArticleGroups",
                newName: "IX_ArticleGroups_GroupId");

            migrationBuilder.RenameIndex(
                name: "IX_article_groups_ArticleId",
                table: "ArticleGroups",
                newName: "IX_ArticleGroups_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_article_field_values_ArticleId",
                table: "ArticleFieldValues",
                newName: "IX_ArticleFieldValues_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_article_contributes_ChannelId",
                table: "ArticleContributes",
                newName: "IX_ArticleContributes_ChannelId");

            migrationBuilder.RenameIndex(
                name: "IX_article_comments_UserId",
                table: "ArticleComments",
                newName: "IX_ArticleComments_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_article_comments_ArticleId",
                table: "ArticleComments",
                newName: "IX_ArticleComments_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_article_comment_likes_CommentId",
                table: "ArticleCommentLikes",
                newName: "IX_ArticleCommentLikes_CommentId");

            migrationBuilder.RenameIndex(
                name: "IX_article_category_relations_CategoryId",
                table: "ArticleCategoryRelations",
                newName: "IX_ArticleCategoryRelations_CategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_article_category_relations_ArticleId",
                table: "ArticleCategoryRelations",
                newName: "IX_ArticleCategoryRelations_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_article_attachs_ArticleId",
                table: "ArticleAttachs",
                newName: "IX_ArticleAttachs_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_article_albums_ArticleId",
                table: "ArticleAlbums",
                newName: "IX_ArticleAlbums_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_app_advert_banners_AdvertId",
                table: "AdvertBanners",
                newName: "IX_AdvertBanners_AdvertId");

            migrationBuilder.AlterColumn<int>(
                name: "UnlimitedDifficultyCount",
                table: "TestPaperStrategies",
                type: "int",
                nullable: false,
                comment: "不限难度数量",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalScore",
                table: "TestPaperStrategies",
                type: "decimal(18,2)",
                nullable: true,
                comment: "总分数",
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "TestPaperId",
                table: "TestPaperStrategies",
                type: "bigint",
                nullable: false,
                comment: "关联试卷Id",
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "StrategyType",
                table: "TestPaperStrategies",
                type: "int",
                nullable: false,
                comment: "策略类型 1=按题型组卷,2=按难度组卷,3=按分类比例,4=混合策略",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "SortOrder",
                table: "TestPaperStrategies",
                type: "int",
                nullable: false,
                comment: "排序序号",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "SectionId",
                table: "TestPaperStrategies",
                type: "bigint",
                nullable: true,
                comment: "关联大题Id",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "ScorePerQuestion",
                table: "TestPaperStrategies",
                type: "decimal(18,2)",
                nullable: false,
                comment: "每题分数",
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<bool>(
                name: "ScoreByDifficulty",
                table: "TestPaperStrategies",
                type: "bit",
                nullable: false,
                comment: "按难度分配分数",
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<int>(
                name: "QuestionType",
                table: "TestPaperStrategies",
                type: "int",
                nullable: true,
                comment: "题型",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "QuestionCategoryId",
                table: "TestPaperStrategies",
                type: "bigint",
                nullable: true,
                comment: "关联题目分类Id",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "TestPaperStrategies",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                comment: "策略名称",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<decimal>(
                name: "MediumScore",
                table: "TestPaperStrategies",
                type: "decimal(18,2)",
                nullable: true,
                comment: "中等题分数",
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "MediumCount",
                table: "TestPaperStrategies",
                type: "int",
                nullable: false,
                comment: "中等题数量",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "TestPaperStrategies",
                type: "bit",
                nullable: false,
                comment: "是否启用",
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<decimal>(
                name: "HardScore",
                table: "TestPaperStrategies",
                type: "decimal(18,2)",
                nullable: true,
                comment: "困难题分数",
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "HardCount",
                table: "TestPaperStrategies",
                type: "int",
                nullable: false,
                comment: "困难题数量",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "EasyScore",
                table: "TestPaperStrategies",
                type: "decimal(18,2)",
                nullable: true,
                comment: "简单题分数",
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "EasyCount",
                table: "TestPaperStrategies",
                type: "int",
                nullable: false,
                comment: "简单题数量",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "DrawStrategy",
                table: "TestPaperStrategies",
                type: "int",
                nullable: false,
                comment: "抽题策略 1=随机抽取,2=按难度比例抽取,3=按分类比例抽取,4=优先抽取高质量题目",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "TestPaperStrategies",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                comment: "策略描述",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<long>(
                name: "QuestionBankId",
                table: "Questions",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                comment: "所属题库ID");

            migrationBuilder.AlterColumn<long>(
                name: "CourseId",
                table: "QuestionBanks",
                type: "bigint",
                nullable: true,
                comment: "所属课程ID",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "所属课程ID");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Chapters",
                type: "bit",
                nullable: false,
                comment: "是否启用",
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Sites",
                table: "Sites",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Roles",
                table: "Roles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Payments",
                table: "Payments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Members",
                table: "Members",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Managers",
                table: "Managers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Articles",
                table: "Articles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Areas",
                table: "Areas",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserTokens",
                table: "UserTokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserRoles",
                table: "UserRoles",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserLogins",
                table: "UserLogins",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserClaims",
                table: "UserClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SysConfigs",
                table: "SysConfigs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SitePayments",
                table: "SitePayments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SiteOAuths",
                table: "SiteOAuths",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SiteOAuthLogins",
                table: "SiteOAuthLogins",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SiteMenus",
                table: "SiteMenus",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SiteDomains",
                table: "SiteDomains",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SiteChannels",
                table: "SiteChannels",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SiteChannelFields",
                table: "SiteChannelFields",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RoleClaims",
                table: "RoleClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderPayments",
                table: "OrderPayments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_NotifyTemplates",
                table: "NotifyTemplates",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MemberRecharges",
                table: "MemberRecharges",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MemberPointRecords",
                table: "MemberPointRecords",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MemberMessages",
                table: "MemberMessages",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MemberGroups",
                table: "MemberGroups",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MemberBalanceRecords",
                table: "MemberBalanceRecords",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MemberAttachRecords",
                table: "MemberAttachRecords",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ManagerMenus",
                table: "ManagerMenus",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ManagerMenuModels",
                table: "ManagerMenuModels",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ManagerLogs",
                table: "ManagerLogs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ArticleLikes",
                table: "ArticleLikes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ArticleLabels",
                table: "ArticleLabels",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ArticleLabelRelations",
                table: "ArticleLabelRelations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ArticleGroups",
                table: "ArticleGroups",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ArticleFieldValues",
                table: "ArticleFieldValues",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ArticleContributes",
                table: "ArticleContributes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ArticleComments",
                table: "ArticleComments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ArticleCommentLikes",
                table: "ArticleCommentLikes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ArticleCategorys",
                table: "ArticleCategorys",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ArticleCategoryRelations",
                table: "ArticleCategoryRelations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ArticleAttachs",
                table: "ArticleAttachs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ArticleAlbums",
                table: "ArticleAlbums",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Links",
                table: "Links",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Feedbacks",
                table: "Feedbacks",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Adverts",
                table: "Adverts",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AdvertBanners",
                table: "AdvertBanners",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 1,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(6717));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 2,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(7025));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 3,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(7198));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 6,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(7732));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 10,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(7904));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 20,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(8040));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 21,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(8174));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 23,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(8304));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 24,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(8453));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 25,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(8599));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 26,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(8734));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 27,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(8860));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 50,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(8982));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 51,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(9102));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 52,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(9229));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 53,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(9354));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 60,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(9478));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 61,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(9601));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 62,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(9726));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 63,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(9852));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 64,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(9975));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 70,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(105));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 71,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(215));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 72,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(341));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 130,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(911));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 131,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(1035));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 132,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(1166));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 133,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(1294));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 140,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(1426));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 141,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(1539));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 142,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(1677));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 143,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(1806));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 144,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(1936));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 145,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(2064));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 150,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(2196));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 151,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(2308));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 152,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(2435));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 153,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(2564));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 154,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(2698));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 155,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(2828));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 156,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(2972));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 157,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(3119));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 158,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(3278));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 159,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(3424));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 160,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(3573));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 161,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(3703));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 162,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(3846));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 163,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(3989));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 164,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(4147));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 165,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(4289));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 166,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(4432));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 167,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(4559));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 168,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(4703));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 169,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(4842));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 170,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(4983));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 171,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(5129));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 172,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(5271));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 173,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(5395));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 174,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(5536));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 175,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(5691));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 176,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(5836));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 177,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(5977));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 178,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(6124));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 179,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(6248));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 180,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(6389));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 181,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(6535));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 182,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(6701));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 183,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(6844));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 200,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(7374));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 201,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(6987));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 202,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(7127));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 203,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(7250));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 210,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(7377));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 211,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(7523));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 212,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(7648));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 213,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(7808));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 220,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(7934));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 221,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(8080));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 222,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(8210));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 300,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 145, DateTimeKind.Local).AddTicks(7555));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 301,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(8339));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 302,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(8481));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 303,
                columns: new[] { "AddTime", "LinkUrl" },
                values: new object[] { new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(8613), "/testing/category/list" });

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 304,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(8739));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 305,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(8866));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 306,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(9006));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 307,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(9130));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 308,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(9256));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 309,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(9383));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 310,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(9531));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 311,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(9659));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 312,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(9791));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 313,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 147, DateTimeKind.Local).AddTicks(65));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 314,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 147, DateTimeKind.Local).AddTicks(193));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 315,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 147, DateTimeKind.Local).AddTicks(325));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 316,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 147, DateTimeKind.Local).AddTicks(446));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 317,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 147, DateTimeKind.Local).AddTicks(588));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 318,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 147, DateTimeKind.Local).AddTicks(711));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 319,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 147, DateTimeKind.Local).AddTicks(827));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 320,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 147, DateTimeKind.Local).AddTicks(954));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 321,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 147, DateTimeKind.Local).AddTicks(1073));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 401,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 147, DateTimeKind.Local).AddTicks(1193));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 402,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 147, DateTimeKind.Local).AddTicks(1333));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 403,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 147, DateTimeKind.Local).AddTicks(1460));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 501,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 147, DateTimeKind.Local).AddTicks(1574));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 502,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 147, DateTimeKind.Local).AddTicks(1706));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 503,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 147, DateTimeKind.Local).AddTicks(1819));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 601,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(478));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 602,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(651));

            migrationBuilder.UpdateData(
                table: "ManagerMenus",
                keyColumn: "Id",
                keyValue: 603,
                column: "AddTime",
                value: new DateTime(2025, 12, 16, 23, 11, 48, 146, DateTimeKind.Local).AddTicks(779));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NormalizedUserName", "UserName" },
                values: new object[] { "SUPERADMIN", "superadmin" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LastIp", "LastTime", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RefreshToken", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { 2, 0, "6d3fd0d1-2f0e-4c0f-9b22-6a1c1af2a8b1", "member@cms.net", false, null, null, true, null, "MEMBER@CMS.NET", "MEMBER", "AQAAAAEAACcQAAAAEIIVfBoAbx7EGyOLtH4hZFyeFT819ygZx7ROkladOIfjcsKvMn7PfJCIWApFEtvsSA==", "13800222001", false, null, "A1B2C3D4E5F60718293A4B5C6D7E8F90", (byte)0, false, "member" },
                    { 3, 0, "a8e5f472-1a51-4dda-b9a2-65e16156a2df", "schooladmin@cms.net", false, null, null, true, null, "SCHOOLADMIN@CMS.NET", "SCHOOLADMIN", "AQAAAAEAACcQAAAAEIIVfBoAbx7EGyOLtH4hZFyeFT819ygZx7ROkladOIfjcsKvMn7PfJCIWApFEtvsSA==", "13800222002", false, null, "B1C2D3E4F5061728394A5B6C7D8E9F01", (byte)0, false, "schooladmin" },
                    { 4, 0, "ad9a3b25-5d01-4d28-9f0c-4ed5f9f9b7d0", "teacher@cms.net", false, null, null, true, null, "TEACHER@CMS.NET", "TEACHER", "AQAAAAEAACcQAAAAEIIVfBoAbx7EGyOLtH4hZFyeFT819ygZx7ROkladOIfjcsKvMn7PfJCIWApFEtvsSA==", "13800222003", false, null, "C1D2E3F40516273849A5B6C7D8E9F012", (byte)0, false, "teacher" },
                    { 5, 0, "f3c9b909-4187-4f2c-9f18-1b6b0fa80d66", "assistantteacher@cms.net", false, null, null, true, null, "ASSISTANTTEACHER@CMS.NET", "ASSISTANTTEACHER", "AQAAAAEAACcQAAAAEIIVfBoAbx7EGyOLtH4hZFyeFT819ygZx7ROkladOIfjcsKvMn7PfJCIWApFEtvsSA==", "13800222004", false, null, "D1E2F30415263748A9B5C6D7E8F90123", (byte)0, false, "assistantteacher" },
                    { 6, 0, "72420059-828a-4eb1-b27e-3dcf60416724", "info@cms.net", false, null, null, true, null, "INFO@CMS.NET", "ADMIN", "AQAAAAEAACcQAAAAEIIVfBoAbx7EGyOLtH4hZFyeFT819ygZx7ROkladOIfjcsKvMn7PfJCIWApFEtvsSA==", "13800222000", false, null, "XUIGJZRH36KYEUGW3MFUXHQW73OC4C77", (byte)0, false, "admin" }
                });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { 1, 2 },
                    { 4, 3 },
                    { 5, 4 },
                    { 6, 5 },
                    { 2, 6 }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_AdvertBanners_Adverts_AdvertId",
                table: "AdvertBanners",
                column: "AdvertId",
                principalTable: "Adverts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AnswerSheets_Members_MemberId",
                table: "AnswerSheets",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ArticleAlbums_Articles_ArticleId",
                table: "ArticleAlbums",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ArticleAttachs_Articles_ArticleId",
                table: "ArticleAttachs",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ArticleCategoryRelations_ArticleCategorys_CategoryId",
                table: "ArticleCategoryRelations",
                column: "CategoryId",
                principalTable: "ArticleCategorys",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ArticleCategoryRelations_Articles_ArticleId",
                table: "ArticleCategoryRelations",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ArticleCommentLikes_ArticleComments_CommentId",
                table: "ArticleCommentLikes",
                column: "CommentId",
                principalTable: "ArticleComments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ArticleComments_Articles_ArticleId",
                table: "ArticleComments",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ArticleComments_Users_UserId",
                table: "ArticleComments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ArticleContributes_SiteChannels_ChannelId",
                table: "ArticleContributes",
                column: "ChannelId",
                principalTable: "SiteChannels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ArticleFieldValues_Articles_ArticleId",
                table: "ArticleFieldValues",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ArticleGroups_Articles_ArticleId",
                table: "ArticleGroups",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ArticleGroups_MemberGroups_GroupId",
                table: "ArticleGroups",
                column: "GroupId",
                principalTable: "MemberGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ArticleLabelRelations_ArticleLabels_LabelId",
                table: "ArticleLabelRelations",
                column: "LabelId",
                principalTable: "ArticleLabels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ArticleLabelRelations_Articles_ArticleId",
                table: "ArticleLabelRelations",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ArticleLikes_Articles_ArticleId",
                table: "ArticleLikes",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ArticleLikes_Users_UserId",
                table: "ArticleLikes",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Articles_SiteChannels_ChannelId",
                table: "Articles",
                column: "ChannelId",
                principalTable: "SiteChannels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Managers_Users_UserId",
                table: "Managers",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MemberAttachRecords_Users_UserId",
                table: "MemberAttachRecords",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MemberBalanceRecords_Users_UserId",
                table: "MemberBalanceRecords",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MemberMessages_Users_UserId",
                table: "MemberMessages",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MemberPointRecords_Users_UserId",
                table: "MemberPointRecords",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MemberRecharges_Users_UserId",
                table: "MemberRecharges",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Members_MemberGroups_GroupId",
                table: "Members",
                column: "GroupId",
                principalTable: "MemberGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Members_Sites_SiteId",
                table: "Members",
                column: "SiteId",
                principalTable: "Sites",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Members_Users_UserId",
                table: "Members",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderPayments_MemberRecharges_RechargeId",
                table: "OrderPayments",
                column: "RechargeId",
                principalTable: "MemberRecharges",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderPayments_SitePayments_PaymentId",
                table: "OrderPayments",
                column: "PaymentId",
                principalTable: "SitePayments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderPayments_Users_UserId",
                table: "OrderPayments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_QuestionCategories_QuestionCategories_ParentId",
                table: "QuestionCategories",
                column: "ParentId",
                principalTable: "QuestionCategories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RoleClaims_Roles_RoleId",
                table: "RoleClaims",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SiteChannelFields_SiteChannels_ChannelId",
                table: "SiteChannelFields",
                column: "ChannelId",
                principalTable: "SiteChannels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SiteChannels_Sites_SiteId",
                table: "SiteChannels",
                column: "SiteId",
                principalTable: "Sites",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SiteDomains_Sites_SiteId",
                table: "SiteDomains",
                column: "SiteId",
                principalTable: "Sites",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SiteOAuthLogins_SiteOAuths_OAuthId",
                table: "SiteOAuthLogins",
                column: "OAuthId",
                principalTable: "SiteOAuths",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SiteOAuthLogins_Users_UserId",
                table: "SiteOAuthLogins",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SiteOAuths_Sites_SiteId",
                table: "SiteOAuths",
                column: "SiteId",
                principalTable: "Sites",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SitePayments_Payments_PaymentId",
                table: "SitePayments",
                column: "PaymentId",
                principalTable: "Payments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SitePayments_Sites_SiteId",
                table: "SitePayments",
                column: "SiteId",
                principalTable: "Sites",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserClaims_Users_UserId",
                table: "UserClaims",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserLogins_Users_UserId",
                table: "UserLogins",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRoles_Roles_RoleId",
                table: "UserRoles",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRoles_Users_UserId",
                table: "UserRoles",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserTokens_Users_UserId",
                table: "UserTokens",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdvertBanners_Adverts_AdvertId",
                table: "AdvertBanners");

            migrationBuilder.DropForeignKey(
                name: "FK_AnswerSheets_Members_MemberId",
                table: "AnswerSheets");

            migrationBuilder.DropForeignKey(
                name: "FK_ArticleAlbums_Articles_ArticleId",
                table: "ArticleAlbums");

            migrationBuilder.DropForeignKey(
                name: "FK_ArticleAttachs_Articles_ArticleId",
                table: "ArticleAttachs");

            migrationBuilder.DropForeignKey(
                name: "FK_ArticleCategoryRelations_ArticleCategorys_CategoryId",
                table: "ArticleCategoryRelations");

            migrationBuilder.DropForeignKey(
                name: "FK_ArticleCategoryRelations_Articles_ArticleId",
                table: "ArticleCategoryRelations");

            migrationBuilder.DropForeignKey(
                name: "FK_ArticleCommentLikes_ArticleComments_CommentId",
                table: "ArticleCommentLikes");

            migrationBuilder.DropForeignKey(
                name: "FK_ArticleComments_Articles_ArticleId",
                table: "ArticleComments");

            migrationBuilder.DropForeignKey(
                name: "FK_ArticleComments_Users_UserId",
                table: "ArticleComments");

            migrationBuilder.DropForeignKey(
                name: "FK_ArticleContributes_SiteChannels_ChannelId",
                table: "ArticleContributes");

            migrationBuilder.DropForeignKey(
                name: "FK_ArticleFieldValues_Articles_ArticleId",
                table: "ArticleFieldValues");

            migrationBuilder.DropForeignKey(
                name: "FK_ArticleGroups_Articles_ArticleId",
                table: "ArticleGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_ArticleGroups_MemberGroups_GroupId",
                table: "ArticleGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_ArticleLabelRelations_ArticleLabels_LabelId",
                table: "ArticleLabelRelations");

            migrationBuilder.DropForeignKey(
                name: "FK_ArticleLabelRelations_Articles_ArticleId",
                table: "ArticleLabelRelations");

            migrationBuilder.DropForeignKey(
                name: "FK_ArticleLikes_Articles_ArticleId",
                table: "ArticleLikes");

            migrationBuilder.DropForeignKey(
                name: "FK_ArticleLikes_Users_UserId",
                table: "ArticleLikes");

            migrationBuilder.DropForeignKey(
                name: "FK_Articles_SiteChannels_ChannelId",
                table: "Articles");

            migrationBuilder.DropForeignKey(
                name: "FK_Managers_Users_UserId",
                table: "Managers");

            migrationBuilder.DropForeignKey(
                name: "FK_MemberAttachRecords_Users_UserId",
                table: "MemberAttachRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_MemberBalanceRecords_Users_UserId",
                table: "MemberBalanceRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_MemberMessages_Users_UserId",
                table: "MemberMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_MemberPointRecords_Users_UserId",
                table: "MemberPointRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_MemberRecharges_Users_UserId",
                table: "MemberRecharges");

            migrationBuilder.DropForeignKey(
                name: "FK_Members_MemberGroups_GroupId",
                table: "Members");

            migrationBuilder.DropForeignKey(
                name: "FK_Members_Sites_SiteId",
                table: "Members");

            migrationBuilder.DropForeignKey(
                name: "FK_Members_Users_UserId",
                table: "Members");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderPayments_MemberRecharges_RechargeId",
                table: "OrderPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderPayments_SitePayments_PaymentId",
                table: "OrderPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderPayments_Users_UserId",
                table: "OrderPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_QuestionCategories_QuestionCategories_ParentId",
                table: "QuestionCategories");

            migrationBuilder.DropForeignKey(
                name: "FK_RoleClaims_Roles_RoleId",
                table: "RoleClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_SiteChannelFields_SiteChannels_ChannelId",
                table: "SiteChannelFields");

            migrationBuilder.DropForeignKey(
                name: "FK_SiteChannels_Sites_SiteId",
                table: "SiteChannels");

            migrationBuilder.DropForeignKey(
                name: "FK_SiteDomains_Sites_SiteId",
                table: "SiteDomains");

            migrationBuilder.DropForeignKey(
                name: "FK_SiteOAuthLogins_SiteOAuths_OAuthId",
                table: "SiteOAuthLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_SiteOAuthLogins_Users_UserId",
                table: "SiteOAuthLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_SiteOAuths_Sites_SiteId",
                table: "SiteOAuths");

            migrationBuilder.DropForeignKey(
                name: "FK_SitePayments_Payments_PaymentId",
                table: "SitePayments");

            migrationBuilder.DropForeignKey(
                name: "FK_SitePayments_Sites_SiteId",
                table: "SitePayments");

            migrationBuilder.DropForeignKey(
                name: "FK_UserClaims_Users_UserId",
                table: "UserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_UserLogins_Users_UserId",
                table: "UserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRoles_Roles_RoleId",
                table: "UserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRoles_Users_UserId",
                table: "UserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_UserTokens_Users_UserId",
                table: "UserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Sites",
                table: "Sites");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Roles",
                table: "Roles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Payments",
                table: "Payments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Members",
                table: "Members");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Managers",
                table: "Managers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Articles",
                table: "Articles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Areas",
                table: "Areas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserTokens",
                table: "UserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserRoles",
                table: "UserRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserLogins",
                table: "UserLogins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserClaims",
                table: "UserClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SysConfigs",
                table: "SysConfigs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SitePayments",
                table: "SitePayments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SiteOAuths",
                table: "SiteOAuths");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SiteOAuthLogins",
                table: "SiteOAuthLogins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SiteMenus",
                table: "SiteMenus");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SiteDomains",
                table: "SiteDomains");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SiteChannels",
                table: "SiteChannels");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SiteChannelFields",
                table: "SiteChannelFields");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RoleClaims",
                table: "RoleClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderPayments",
                table: "OrderPayments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NotifyTemplates",
                table: "NotifyTemplates");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MemberRecharges",
                table: "MemberRecharges");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MemberPointRecords",
                table: "MemberPointRecords");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MemberMessages",
                table: "MemberMessages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MemberGroups",
                table: "MemberGroups");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MemberBalanceRecords",
                table: "MemberBalanceRecords");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MemberAttachRecords",
                table: "MemberAttachRecords");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ManagerMenus",
                table: "ManagerMenus");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ManagerMenuModels",
                table: "ManagerMenuModels");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ManagerLogs",
                table: "ManagerLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Links",
                table: "Links");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Feedbacks",
                table: "Feedbacks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ArticleLikes",
                table: "ArticleLikes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ArticleLabels",
                table: "ArticleLabels");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ArticleLabelRelations",
                table: "ArticleLabelRelations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ArticleGroups",
                table: "ArticleGroups");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ArticleFieldValues",
                table: "ArticleFieldValues");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ArticleContributes",
                table: "ArticleContributes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ArticleComments",
                table: "ArticleComments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ArticleCommentLikes",
                table: "ArticleCommentLikes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ArticleCategorys",
                table: "ArticleCategorys");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ArticleCategoryRelations",
                table: "ArticleCategoryRelations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ArticleAttachs",
                table: "ArticleAttachs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ArticleAlbums",
                table: "ArticleAlbums");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Adverts",
                table: "Adverts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AdvertBanners",
                table: "AdvertBanners");

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { 4, 3 });

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { 5, 4 });

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { 6, 5 });

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { 2, 6 });

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DropColumn(
                name: "QuestionBankId",
                table: "Questions");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "users");

            migrationBuilder.RenameTable(
                name: "Sites",
                newName: "sites");

            migrationBuilder.RenameTable(
                name: "Roles",
                newName: "roles");

            migrationBuilder.RenameTable(
                name: "Payments",
                newName: "payments");

            migrationBuilder.RenameTable(
                name: "Members",
                newName: "members");

            migrationBuilder.RenameTable(
                name: "Managers",
                newName: "managers");

            migrationBuilder.RenameTable(
                name: "Articles",
                newName: "articles");

            migrationBuilder.RenameTable(
                name: "Areas",
                newName: "areas");

            migrationBuilder.RenameTable(
                name: "UserTokens",
                newName: "user_tokens");

            migrationBuilder.RenameTable(
                name: "UserRoles",
                newName: "user_roles");

            migrationBuilder.RenameTable(
                name: "UserLogins",
                newName: "user_logins");

            migrationBuilder.RenameTable(
                name: "UserClaims",
                newName: "user_claims");

            migrationBuilder.RenameTable(
                name: "SysConfigs",
                newName: "sysconfig");

            migrationBuilder.RenameTable(
                name: "SitePayments",
                newName: "site_payments");

            migrationBuilder.RenameTable(
                name: "SiteOAuths",
                newName: "site_oauths");

            migrationBuilder.RenameTable(
                name: "SiteOAuthLogins",
                newName: "site_oauth_logins");

            migrationBuilder.RenameTable(
                name: "SiteMenus",
                newName: "site_menus");

            migrationBuilder.RenameTable(
                name: "SiteDomains",
                newName: "site_domains");

            migrationBuilder.RenameTable(
                name: "SiteChannels",
                newName: "site_channels");

            migrationBuilder.RenameTable(
                name: "SiteChannelFields",
                newName: "site_channel_fields");

            migrationBuilder.RenameTable(
                name: "RoleClaims",
                newName: "role_claims");

            migrationBuilder.RenameTable(
                name: "OrderPayments",
                newName: "order_payments");

            migrationBuilder.RenameTable(
                name: "NotifyTemplates",
                newName: "notify_templates");

            migrationBuilder.RenameTable(
                name: "MemberRecharges",
                newName: "member_recharges");

            migrationBuilder.RenameTable(
                name: "MemberPointRecords",
                newName: "member_point_records");

            migrationBuilder.RenameTable(
                name: "MemberMessages",
                newName: "member_messages");

            migrationBuilder.RenameTable(
                name: "MemberGroups",
                newName: "member_groups");

            migrationBuilder.RenameTable(
                name: "MemberBalanceRecords",
                newName: "member_balance_records");

            migrationBuilder.RenameTable(
                name: "MemberAttachRecords",
                newName: "member_attach_records");

            migrationBuilder.RenameTable(
                name: "ManagerMenus",
                newName: "manager_menus");

            migrationBuilder.RenameTable(
                name: "ManagerMenuModels",
                newName: "manager_menu_models");

            migrationBuilder.RenameTable(
                name: "ManagerLogs",
                newName: "manager_logs");

            migrationBuilder.RenameTable(
                name: "Links",
                newName: "app_links");

            migrationBuilder.RenameTable(
                name: "Feedbacks",
                newName: "app_feedbacks");

            migrationBuilder.RenameTable(
                name: "ArticleLikes",
                newName: "article_likes");

            migrationBuilder.RenameTable(
                name: "ArticleLabels",
                newName: "article_labels");

            migrationBuilder.RenameTable(
                name: "ArticleLabelRelations",
                newName: "article_label_relations");

            migrationBuilder.RenameTable(
                name: "ArticleGroups",
                newName: "article_groups");

            migrationBuilder.RenameTable(
                name: "ArticleFieldValues",
                newName: "article_field_values");

            migrationBuilder.RenameTable(
                name: "ArticleContributes",
                newName: "article_contributes");

            migrationBuilder.RenameTable(
                name: "ArticleComments",
                newName: "article_comments");

            migrationBuilder.RenameTable(
                name: "ArticleCommentLikes",
                newName: "article_comment_likes");

            migrationBuilder.RenameTable(
                name: "ArticleCategorys",
                newName: "article_categorys");

            migrationBuilder.RenameTable(
                name: "ArticleCategoryRelations",
                newName: "article_category_relations");

            migrationBuilder.RenameTable(
                name: "ArticleAttachs",
                newName: "article_attachs");

            migrationBuilder.RenameTable(
                name: "ArticleAlbums",
                newName: "article_albums");

            migrationBuilder.RenameTable(
                name: "Adverts",
                newName: "app_adverts");

            migrationBuilder.RenameTable(
                name: "AdvertBanners",
                newName: "app_advert_banners");

            migrationBuilder.RenameIndex(
                name: "IX_Members_UserId",
                table: "members",
                newName: "IX_members_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Members_SiteId",
                table: "members",
                newName: "IX_members_SiteId");

            migrationBuilder.RenameIndex(
                name: "IX_Members_GroupId",
                table: "members",
                newName: "IX_members_GroupId");

            migrationBuilder.RenameIndex(
                name: "IX_Managers_UserId",
                table: "managers",
                newName: "IX_managers_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Articles_ChannelId",
                table: "articles",
                newName: "IX_articles_ChannelId");

            migrationBuilder.RenameIndex(
                name: "IX_UserRoles_RoleId",
                table: "user_roles",
                newName: "IX_user_roles_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_UserLogins_UserId",
                table: "user_logins",
                newName: "IX_user_logins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UserClaims_UserId",
                table: "user_claims",
                newName: "IX_user_claims_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_SitePayments_SiteId",
                table: "site_payments",
                newName: "IX_site_payments_SiteId");

            migrationBuilder.RenameIndex(
                name: "IX_SitePayments_PaymentId",
                table: "site_payments",
                newName: "IX_site_payments_PaymentId");

            migrationBuilder.RenameIndex(
                name: "IX_SiteOAuths_SiteId",
                table: "site_oauths",
                newName: "IX_site_oauths_SiteId");

            migrationBuilder.RenameIndex(
                name: "IX_SiteOAuthLogins_UserId",
                table: "site_oauth_logins",
                newName: "IX_site_oauth_logins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_SiteOAuthLogins_OAuthId",
                table: "site_oauth_logins",
                newName: "IX_site_oauth_logins_OAuthId");

            migrationBuilder.RenameIndex(
                name: "IX_SiteDomains_SiteId",
                table: "site_domains",
                newName: "IX_site_domains_SiteId");

            migrationBuilder.RenameIndex(
                name: "IX_SiteChannels_SiteId",
                table: "site_channels",
                newName: "IX_site_channels_SiteId");

            migrationBuilder.RenameIndex(
                name: "IX_SiteChannelFields_ChannelId",
                table: "site_channel_fields",
                newName: "IX_site_channel_fields_ChannelId");

            migrationBuilder.RenameIndex(
                name: "IX_RoleClaims_RoleId",
                table: "role_claims",
                newName: "IX_role_claims_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderPayments_UserId",
                table: "order_payments",
                newName: "IX_order_payments_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderPayments_RechargeId",
                table: "order_payments",
                newName: "IX_order_payments_RechargeId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderPayments_PaymentId",
                table: "order_payments",
                newName: "IX_order_payments_PaymentId");

            migrationBuilder.RenameIndex(
                name: "IX_MemberRecharges_UserId",
                table: "member_recharges",
                newName: "IX_member_recharges_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_MemberPointRecords_UserId",
                table: "member_point_records",
                newName: "IX_member_point_records_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_MemberMessages_UserId",
                table: "member_messages",
                newName: "IX_member_messages_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_MemberBalanceRecords_UserId",
                table: "member_balance_records",
                newName: "IX_member_balance_records_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_MemberAttachRecords_UserId",
                table: "member_attach_records",
                newName: "IX_member_attach_records_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_ArticleLikes_UserId",
                table: "article_likes",
                newName: "IX_article_likes_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_ArticleLikes_ArticleId",
                table: "article_likes",
                newName: "IX_article_likes_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_ArticleLabelRelations_LabelId",
                table: "article_label_relations",
                newName: "IX_article_label_relations_LabelId");

            migrationBuilder.RenameIndex(
                name: "IX_ArticleLabelRelations_ArticleId",
                table: "article_label_relations",
                newName: "IX_article_label_relations_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_ArticleGroups_GroupId",
                table: "article_groups",
                newName: "IX_article_groups_GroupId");

            migrationBuilder.RenameIndex(
                name: "IX_ArticleGroups_ArticleId",
                table: "article_groups",
                newName: "IX_article_groups_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_ArticleFieldValues_ArticleId",
                table: "article_field_values",
                newName: "IX_article_field_values_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_ArticleContributes_ChannelId",
                table: "article_contributes",
                newName: "IX_article_contributes_ChannelId");

            migrationBuilder.RenameIndex(
                name: "IX_ArticleComments_UserId",
                table: "article_comments",
                newName: "IX_article_comments_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_ArticleComments_ArticleId",
                table: "article_comments",
                newName: "IX_article_comments_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_ArticleCommentLikes_CommentId",
                table: "article_comment_likes",
                newName: "IX_article_comment_likes_CommentId");

            migrationBuilder.RenameIndex(
                name: "IX_ArticleCategoryRelations_CategoryId",
                table: "article_category_relations",
                newName: "IX_article_category_relations_CategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_ArticleCategoryRelations_ArticleId",
                table: "article_category_relations",
                newName: "IX_article_category_relations_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_ArticleAttachs_ArticleId",
                table: "article_attachs",
                newName: "IX_article_attachs_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_ArticleAlbums_ArticleId",
                table: "article_albums",
                newName: "IX_article_albums_ArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_AdvertBanners_AdvertId",
                table: "app_advert_banners",
                newName: "IX_app_advert_banners_AdvertId");

            migrationBuilder.AlterColumn<int>(
                name: "UnlimitedDifficultyCount",
                table: "TestPaperStrategies",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "不限难度数量");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalScore",
                table: "TestPaperStrategies",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true,
                oldComment: "总分数");

            migrationBuilder.AlterColumn<long>(
                name: "TestPaperId",
                table: "TestPaperStrategies",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "关联试卷Id");

            migrationBuilder.AlterColumn<int>(
                name: "StrategyType",
                table: "TestPaperStrategies",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "策略类型 1=按题型组卷,2=按难度组卷,3=按分类比例,4=混合策略");

            migrationBuilder.AlterColumn<int>(
                name: "SortOrder",
                table: "TestPaperStrategies",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "排序序号");

            migrationBuilder.AlterColumn<long>(
                name: "SectionId",
                table: "TestPaperStrategies",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "关联大题Id");

            migrationBuilder.AlterColumn<decimal>(
                name: "ScorePerQuestion",
                table: "TestPaperStrategies",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldComment: "每题分数");

            migrationBuilder.AlterColumn<bool>(
                name: "ScoreByDifficulty",
                table: "TestPaperStrategies",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "按难度分配分数");

            migrationBuilder.AlterColumn<int>(
                name: "QuestionType",
                table: "TestPaperStrategies",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldComment: "题型");

            migrationBuilder.AlterColumn<long>(
                name: "QuestionCategoryId",
                table: "TestPaperStrategies",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "关联题目分类Id");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "TestPaperStrategies",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldComment: "策略名称");

            migrationBuilder.AlterColumn<decimal>(
                name: "MediumScore",
                table: "TestPaperStrategies",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true,
                oldComment: "中等题分数");

            migrationBuilder.AlterColumn<int>(
                name: "MediumCount",
                table: "TestPaperStrategies",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "中等题数量");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "TestPaperStrategies",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "是否启用");

            migrationBuilder.AlterColumn<decimal>(
                name: "HardScore",
                table: "TestPaperStrategies",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true,
                oldComment: "困难题分数");

            migrationBuilder.AlterColumn<int>(
                name: "HardCount",
                table: "TestPaperStrategies",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "困难题数量");

            migrationBuilder.AlterColumn<decimal>(
                name: "EasyScore",
                table: "TestPaperStrategies",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true,
                oldComment: "简单题分数");

            migrationBuilder.AlterColumn<int>(
                name: "EasyCount",
                table: "TestPaperStrategies",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "简单题数量");

            migrationBuilder.AlterColumn<int>(
                name: "DrawStrategy",
                table: "TestPaperStrategies",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldComment: "抽题策略 1=随机抽取,2=按难度比例抽取,3=按分类比例抽取,4=优先抽取高质量题目");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "TestPaperStrategies",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "策略描述");

            migrationBuilder.AlterColumn<long>(
                name: "CourseId",
                table: "QuestionBanks",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                comment: "所属课程ID",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "所属课程ID");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Chapters",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComment: "是否启用");

            migrationBuilder.AddPrimaryKey(
                name: "PK_users",
                table: "users",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_sites",
                table: "sites",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_roles",
                table: "roles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_payments",
                table: "payments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_members",
                table: "members",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_managers",
                table: "managers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_articles",
                table: "articles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_areas",
                table: "areas",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_user_tokens",
                table: "user_tokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_user_roles",
                table: "user_roles",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_user_logins",
                table: "user_logins",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_user_claims",
                table: "user_claims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_sysconfig",
                table: "sysconfig",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_site_payments",
                table: "site_payments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_site_oauths",
                table: "site_oauths",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_site_oauth_logins",
                table: "site_oauth_logins",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_site_menus",
                table: "site_menus",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_site_domains",
                table: "site_domains",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_site_channels",
                table: "site_channels",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_site_channel_fields",
                table: "site_channel_fields",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_role_claims",
                table: "role_claims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_order_payments",
                table: "order_payments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_notify_templates",
                table: "notify_templates",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_member_recharges",
                table: "member_recharges",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_member_point_records",
                table: "member_point_records",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_member_messages",
                table: "member_messages",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_member_groups",
                table: "member_groups",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_member_balance_records",
                table: "member_balance_records",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_member_attach_records",
                table: "member_attach_records",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_manager_menus",
                table: "manager_menus",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_manager_menu_models",
                table: "manager_menu_models",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_manager_logs",
                table: "manager_logs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_app_links",
                table: "app_links",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_app_feedbacks",
                table: "app_feedbacks",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_article_likes",
                table: "article_likes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_article_labels",
                table: "article_labels",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_article_label_relations",
                table: "article_label_relations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_article_groups",
                table: "article_groups",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_article_field_values",
                table: "article_field_values",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_article_contributes",
                table: "article_contributes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_article_comments",
                table: "article_comments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_article_comment_likes",
                table: "article_comment_likes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_article_categorys",
                table: "article_categorys",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_article_category_relations",
                table: "article_category_relations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_article_attachs",
                table: "article_attachs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_article_albums",
                table: "article_albums",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_app_adverts",
                table: "app_adverts",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_app_advert_banners",
                table: "app_advert_banners",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 1,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(512));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 2,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(866));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 3,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(1044));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 6,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(1574));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 10,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(1749));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 20,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(1881));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 21,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(1996));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 23,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(2111));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 24,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(2234));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 25,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(2355));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 26,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(2471));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 27,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(2574));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 50,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(2679));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 51,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(2771));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 52,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(2870));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 53,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(2973));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 60,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(3087));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 61,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(3178));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 62,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(3279));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 63,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(3384));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 64,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(3490));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 70,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(3596));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 71,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(3686));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 72,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(3787));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 130,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4224));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 131,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4350));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 132,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4463));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 133,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4565));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 140,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4668));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 141,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4761));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 142,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4865));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 143,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4967));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 144,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(5067));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 145,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(5168));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 150,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(5271));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 151,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(5361));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 152,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(5461));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 153,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(5562));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 154,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(5667));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 155,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(5776));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 156,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(5895));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 157,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(6019));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 158,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(6146));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 159,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(6263));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 160,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(6441));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 161,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(6553));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 162,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(6670));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 163,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(6789));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 164,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(6910));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 165,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(7031));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 166,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(7153));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 167,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(7254));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 168,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(7378));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 169,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(7501));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 170,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(7622));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 171,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(7741));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 172,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(7864));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 173,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(7968));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 174,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(8088));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 175,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(9553));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 176,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(9752));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 177,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(9873));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 178,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(9998));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 179,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(100));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 180,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(219));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 181,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(342));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 182,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(460));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 183,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(576));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 200,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(1222));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 201,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(697));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 202,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(815));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 203,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(921));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 210,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(1026));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 211,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(1146));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 212,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(1255));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 213,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(1362));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 220,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(1466));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 221,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(1615));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 222,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(1723));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 300,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(1403));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 301,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(1826));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 302,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(1940));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 303,
                columns: new[] { "AddTime", "LinkUrl" },
                values: new object[] { new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(2048), "/testing/question/category/list" });

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 304,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(2157));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 305,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(2264));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 306,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(2381));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 307,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(2524));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 308,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(2659));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 309,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(2761));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 310,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(2879));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 311,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(2989));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 312,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(3095));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 313,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(3216));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 314,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(3321));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 315,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(3426));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 316,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(3530));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 317,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(3688));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 318,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(3790));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 319,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(3894));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 320,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(3999));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 321,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(4105));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 401,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(4209));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 402,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(4337));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 403,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(4440));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 501,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(4545));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 502,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(4666));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 503,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 668, DateTimeKind.Local).AddTicks(4767));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 601,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(3890));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 602,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4020));

            migrationBuilder.UpdateData(
                table: "manager_menus",
                keyColumn: "Id",
                keyValue: 603,
                column: "AddTime",
                value: new DateTime(2025, 12, 14, 23, 17, 5, 667, DateTimeKind.Local).AddTicks(4121));

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NormalizedUserName", "UserName" },
                values: new object[] { "ADMIN", "admin" });

            migrationBuilder.AddForeignKey(
                name: "FK_AnswerSheets_members_MemberId",
                table: "AnswerSheets",
                column: "MemberId",
                principalTable: "members",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_app_advert_banners_app_adverts_AdvertId",
                table: "app_advert_banners",
                column: "AdvertId",
                principalTable: "app_adverts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_article_albums_articles_ArticleId",
                table: "article_albums",
                column: "ArticleId",
                principalTable: "articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_article_attachs_articles_ArticleId",
                table: "article_attachs",
                column: "ArticleId",
                principalTable: "articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_article_category_relations_article_categorys_CategoryId",
                table: "article_category_relations",
                column: "CategoryId",
                principalTable: "article_categorys",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_article_category_relations_articles_ArticleId",
                table: "article_category_relations",
                column: "ArticleId",
                principalTable: "articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_article_comment_likes_article_comments_CommentId",
                table: "article_comment_likes",
                column: "CommentId",
                principalTable: "article_comments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_article_comments_articles_ArticleId",
                table: "article_comments",
                column: "ArticleId",
                principalTable: "articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_article_comments_users_UserId",
                table: "article_comments",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_article_contributes_site_channels_ChannelId",
                table: "article_contributes",
                column: "ChannelId",
                principalTable: "site_channels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_article_field_values_articles_ArticleId",
                table: "article_field_values",
                column: "ArticleId",
                principalTable: "articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_article_groups_articles_ArticleId",
                table: "article_groups",
                column: "ArticleId",
                principalTable: "articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_article_groups_member_groups_GroupId",
                table: "article_groups",
                column: "GroupId",
                principalTable: "member_groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_article_label_relations_article_labels_LabelId",
                table: "article_label_relations",
                column: "LabelId",
                principalTable: "article_labels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_article_label_relations_articles_ArticleId",
                table: "article_label_relations",
                column: "ArticleId",
                principalTable: "articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_article_likes_articles_ArticleId",
                table: "article_likes",
                column: "ArticleId",
                principalTable: "articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_article_likes_users_UserId",
                table: "article_likes",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_articles_site_channels_ChannelId",
                table: "articles",
                column: "ChannelId",
                principalTable: "site_channels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_managers_users_UserId",
                table: "managers",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_member_attach_records_users_UserId",
                table: "member_attach_records",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_member_balance_records_users_UserId",
                table: "member_balance_records",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_member_messages_users_UserId",
                table: "member_messages",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_member_point_records_users_UserId",
                table: "member_point_records",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_member_recharges_users_UserId",
                table: "member_recharges",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_members_member_groups_GroupId",
                table: "members",
                column: "GroupId",
                principalTable: "member_groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_members_sites_SiteId",
                table: "members",
                column: "SiteId",
                principalTable: "sites",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_members_users_UserId",
                table: "members",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_order_payments_member_recharges_RechargeId",
                table: "order_payments",
                column: "RechargeId",
                principalTable: "member_recharges",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_order_payments_site_payments_PaymentId",
                table: "order_payments",
                column: "PaymentId",
                principalTable: "site_payments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_order_payments_users_UserId",
                table: "order_payments",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_role_claims_roles_RoleId",
                table: "role_claims",
                column: "RoleId",
                principalTable: "roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_site_channel_fields_site_channels_ChannelId",
                table: "site_channel_fields",
                column: "ChannelId",
                principalTable: "site_channels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_site_channels_sites_SiteId",
                table: "site_channels",
                column: "SiteId",
                principalTable: "sites",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_site_domains_sites_SiteId",
                table: "site_domains",
                column: "SiteId",
                principalTable: "sites",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_site_oauth_logins_site_oauths_OAuthId",
                table: "site_oauth_logins",
                column: "OAuthId",
                principalTable: "site_oauths",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_site_oauth_logins_users_UserId",
                table: "site_oauth_logins",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_site_oauths_sites_SiteId",
                table: "site_oauths",
                column: "SiteId",
                principalTable: "sites",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_site_payments_payments_PaymentId",
                table: "site_payments",
                column: "PaymentId",
                principalTable: "payments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_site_payments_sites_SiteId",
                table: "site_payments",
                column: "SiteId",
                principalTable: "sites",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_user_claims_users_UserId",
                table: "user_claims",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_user_logins_users_UserId",
                table: "user_logins",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_user_roles_roles_RoleId",
                table: "user_roles",
                column: "RoleId",
                principalTable: "roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_user_roles_users_UserId",
                table: "user_roles",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_user_tokens_users_UserId",
                table: "user_tokens",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
