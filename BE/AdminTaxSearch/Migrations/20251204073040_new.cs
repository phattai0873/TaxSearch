using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdminTaxSearch.Migrations
{
    /// <inheritdoc />
    public partial class @new : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    RoleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Roles__8AFACE3AD40CD144", x => x.RoleID);
                });

            migrationBuilder.CreateTable(
                name: "ScrapeResult",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    Type = table.Column<int>(type: "int", nullable: false),
                    RawJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScrapeResult", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WardMappings",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false),
                    OldWardCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    OldWardName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    OldDistrictName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    OldProvinceName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    NewWardCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    NewWardName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    NewDistrictName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewProvinceName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__WardMapp__3214EC2767FFB18A", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    RoleID = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Users__1788CCAC951DB859", x => x.UserID);
                    table.ForeignKey(
                        name: "FK__Users__RoleID__5AEE82B9",
                        column: x => x.RoleID,
                        principalTable: "Roles",
                        principalColumn: "RoleID");
                });

            migrationBuilder.CreateTable(
                name: "APIKeys",
                columns: table => new
                {
                    APIKeyID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SystemName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    APIKey = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    IssuedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    RequestCount = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    LastUsedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UserID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__APIKeys__C5971C76DD876521", x => x.APIKeyID);
                    table.ForeignKey(
                        name: "FK_APIKeys_Users",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "BusinessInfo",
                columns: table => new
                {
                    BusinessId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScrapeResultId = table.Column<int>(type: "int", nullable: true),
                    BusinessName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    TaxId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HeadOffice = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Representative = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    BusinessField = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BusinessType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FoundingDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessInfo", x => x.BusinessId);
                    table.ForeignKey(
                        name: "FK_BusinessInfo_ScrapeResult_ScrapeResultId",
                        column: x => x.ScrapeResultId,
                        principalTable: "ScrapeResult",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_BusinessInfo_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "ChatLogs",
                columns: table => new
                {
                    ChatID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    Question = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Answer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChatType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ResponseTimeMs = table.Column<int>(type: "int", nullable: true),
                    IsResolved = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    Timestamp = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ChatLogs__A9FBE626D908D78A", x => x.ChatID);
                    table.ForeignKey(
                        name: "FK__ChatLogs__UserID__59063A47",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "PersonalInfo",
                columns: table => new
                {
                    PersonId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScrapeResultId = table.Column<int>(type: "int", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Idnumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TaxId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    HouseNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Street = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Ward = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    District = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Province = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Occupation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    RequestedByUserId = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonalInfo", x => x.PersonId);
                    table.ForeignKey(
                        name: "FK_PersonalInfo_ScrapeResult_ScrapeResultId",
                        column: x => x.ScrapeResultId,
                        principalTable: "ScrapeResult",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PersonalInfo_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "SearchHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    input_text = table.Column<string>(type: "TEXT", nullable: true),
                    result_text = table.Column<string>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "DATETIME", nullable: false, defaultValueSql: "(getdate())"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    ip_address = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BusinessInfoBusinessId = table.Column<int>(type: "int", nullable: true),
                    PersonalInfoPersonId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SearchHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SearchHistory_BusinessInfo_BusinessInfoBusinessId",
                        column: x => x.BusinessInfoBusinessId,
                        principalTable: "BusinessInfo",
                        principalColumn: "BusinessId");
                    table.ForeignKey(
                        name: "FK_SearchHistory_PersonalInfo_PersonalInfoPersonId",
                        column: x => x.PersonalInfoPersonId,
                        principalTable: "PersonalInfo",
                        principalColumn: "PersonId");
                    table.ForeignKey(
                        name: "FK_SearchHistory_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_APIKeys_SystemName",
                table: "APIKeys",
                column: "SystemName");

            migrationBuilder.CreateIndex(
                name: "IX_APIKeys_UserID",
                table: "APIKeys",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "UQ__APIKeys__BB6E626DB9ABEEE5",
                table: "APIKeys",
                column: "APIKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BusinessInfo_ScrapeResultId",
                table: "BusinessInfo",
                column: "ScrapeResultId");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessInfo_TaxId",
                table: "BusinessInfo",
                column: "TaxId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BusinessInfo_UserId",
                table: "BusinessInfo",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatLogs_Timestamp",
                table: "ChatLogs",
                column: "Timestamp");

            migrationBuilder.CreateIndex(
                name: "IX_ChatLogs_UserID",
                table: "ChatLogs",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_PersonalInfo_Idnumber",
                table: "PersonalInfo",
                column: "Idnumber",
                unique: true,
                filter: "[Idnumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PersonalInfo_ScrapeResultId",
                table: "PersonalInfo",
                column: "ScrapeResultId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonalInfo_TaxId",
                table: "PersonalInfo",
                column: "TaxId",
                unique: true,
                filter: "[TaxId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PersonalInfo_UserId",
                table: "PersonalInfo",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_SearchHistory_BusinessInfoBusinessId",
                table: "SearchHistory",
                column: "BusinessInfoBusinessId");

            migrationBuilder.CreateIndex(
                name: "IX_SearchHistory_PersonalInfoPersonId",
                table: "SearchHistory",
                column: "PersonalInfoPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_SearchHistory_UserId",
                table: "SearchHistory",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleID",
                table: "Users",
                column: "RoleID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username");

            migrationBuilder.CreateIndex(
                name: "UQ__Users__536C85E4CE76A246",
                table: "Users",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__Users__A9D10534DC239EAB",
                table: "Users",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_WardMappings_NewCode",
                table: "WardMappings",
                column: "NewWardCode");

            migrationBuilder.CreateIndex(
                name: "IX_WardMappings_OldCode",
                table: "WardMappings",
                column: "OldWardCode");

            migrationBuilder.CreateIndex(
                name: "IX_WardMappings_OldDistrict",
                table: "WardMappings",
                column: "OldDistrictName");

            migrationBuilder.CreateIndex(
                name: "IX_WardMappings_OldProvince",
                table: "WardMappings",
                column: "OldProvinceName");

            migrationBuilder.CreateIndex(
                name: "IX_WardMappings_OldWardName",
                table: "WardMappings",
                column: "OldWardName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "APIKeys");

            migrationBuilder.DropTable(
                name: "ChatLogs");

            migrationBuilder.DropTable(
                name: "SearchHistory");

            migrationBuilder.DropTable(
                name: "WardMappings");

            migrationBuilder.DropTable(
                name: "BusinessInfo");

            migrationBuilder.DropTable(
                name: "PersonalInfo");

            migrationBuilder.DropTable(
                name: "ScrapeResult");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
