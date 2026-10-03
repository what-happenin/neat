using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RefactorOAuthProviderModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SiteOAuthLogin");

            migrationBuilder.DropTable(
                name: "SiteOAuth");

            migrationBuilder.CreateTable(
                name: "OAuthProvider",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false, comment: "所属站点ID"),
                    Provider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "平台标识"),
                    Type = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "接口类型"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "标题"),
                    ImgUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "显示图标"),
                    ClientId = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "AppId"),
                    ClientSecret = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "AppKey"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "状态"),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "创建人"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OAuthProvider", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OAuthProvider_Site_SiteId",
                        column: x => x.SiteId,
                        principalTable: "Site",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "第三方开放平台配置");

            migrationBuilder.CreateTable(
                name: "OAuthLoginRecord",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OAuthId = table.Column<int>(type: "int", nullable: false, comment: "所属平台ID"),
                    UserId = table.Column<int>(type: "int", nullable: true, comment: "所属用户ID"),
                    Provider = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, comment: "平台标识"),
                    OpenId = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "OpenId"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OAuthLoginRecord", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OAuthLoginRecord_OAuthProvider_OAuthId",
                        column: x => x.OAuthId,
                        principalTable: "OAuthProvider",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OAuthLoginRecord_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                },
                comment: "开放平台授权记录");

            migrationBuilder.CreateIndex(
                name: "IX_OAuthLoginRecord_OAuthId",
                table: "OAuthLoginRecord",
                column: "OAuthId");

            migrationBuilder.CreateIndex(
                name: "IX_OAuthLoginRecord_OpenId",
                table: "OAuthLoginRecord",
                column: "OpenId");

            migrationBuilder.CreateIndex(
                name: "IX_OAuthLoginRecord_UserId",
                table: "OAuthLoginRecord",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OAuthProvider_Provider",
                table: "OAuthProvider",
                column: "Provider");

            migrationBuilder.CreateIndex(
                name: "IX_OAuthProvider_SiteId",
                table: "OAuthProvider",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_OAuthProvider_Status",
                table: "OAuthProvider",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_OAuthProvider_Type",
                table: "OAuthProvider",
                column: "Type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OAuthLoginRecord");

            migrationBuilder.DropTable(
                name: "OAuthProvider");

            migrationBuilder.CreateTable(
                name: "SiteOAuth",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false, comment: "所属站点ID"),
                    AddBy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, comment: "创建人"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    ClientId = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "AppId"),
                    ClientSecret = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "AppKey"),
                    ImgUrl = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "显示图标"),
                    Provider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "平台标识"),
                    SortId = table.Column<int>(type: "int", nullable: false, comment: "排序数字"),
                    Status = table.Column<byte>(type: "tinyint", nullable: false, comment: "状态"),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "标题"),
                    Type = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true, comment: "接口类型")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteOAuth", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiteOAuth_Site_SiteId",
                        column: x => x.SiteId,
                        principalTable: "Site",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "第三方开放平台");

            migrationBuilder.CreateTable(
                name: "SiteOAuthLogin",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "自增ID")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OAuthId = table.Column<int>(type: "int", nullable: false, comment: "所属平台ID"),
                    UserId = table.Column<int>(type: "int", nullable: true, comment: "所属用户ID"),
                    AddTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    OpenId = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "OpenId"),
                    Provider = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, comment: "平台标识")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteOAuthLogin", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiteOAuthLogin_SiteOAuth_OAuthId",
                        column: x => x.OAuthId,
                        principalTable: "SiteOAuth",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SiteOAuthLogin_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                },
                comment: "开放平台授权");

            migrationBuilder.CreateIndex(
                name: "IX_SiteOAuth_Provider",
                table: "SiteOAuth",
                column: "Provider");

            migrationBuilder.CreateIndex(
                name: "IX_SiteOAuth_SiteId",
                table: "SiteOAuth",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteOAuth_Status",
                table: "SiteOAuth",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_SiteOAuth_Type",
                table: "SiteOAuth",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_SiteOAuthLogin_OAuthId",
                table: "SiteOAuthLogin",
                column: "OAuthId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteOAuthLogin_OpenId",
                table: "SiteOAuthLogin",
                column: "OpenId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteOAuthLogin_UserId",
                table: "SiteOAuthLogin",
                column: "UserId");
        }
    }
}
