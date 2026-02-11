using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DesktopApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Requests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PreparedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DocumentAffected = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Revision = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DescriptionFirstLine = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChangeType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovalAgency = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovalAgencyNA = table.Column<bool>(type: "bit", nullable: false),
                    Agency_FAA_Major = table.Column<bool>(type: "bit", nullable: true),
                    Agency_FAA_Minor = table.Column<bool>(type: "bit", nullable: true),
                    Agency_QAL_Type0 = table.Column<bool>(type: "bit", nullable: true),
                    Agency_QAL_Type1 = table.Column<bool>(type: "bit", nullable: true),
                    Agency_QAL_Type2 = table.Column<bool>(type: "bit", nullable: true),
                    ReasonForChange = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DescriptionOfChange = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Justification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImpactArtwork = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImpactCustomerDrawing = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImpactProductCert = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImpactCNCFiles = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImpactOIS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImpactProductManual = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImpactConfigurator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImpactPartMarking = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImpactWebsite = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImpactSoftware = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DispositionInProcess = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DispositionInProcessType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DispositionOnOrder = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DispositionOnOrderType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DispositionStores = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DispositionStoresType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DispositionInField = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DispositionInFieldType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttachmentPath = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Requests", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Requests");
        }
    }
}
