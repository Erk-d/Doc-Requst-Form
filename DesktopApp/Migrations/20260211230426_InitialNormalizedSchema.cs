using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DesktopApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialNormalizedSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DevRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DevNumber = table.Column<string>(type: "TEXT", nullable: true),
                    RequestTitle = table.Column<string>(type: "TEXT", nullable: false),
                    PreparedBy = table.Column<string>(type: "TEXT", nullable: false),
                    RequestDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    RequestType = table.Column<string>(type: "TEXT", nullable: false),
                    DocumentAffected = table.Column<string>(type: "TEXT", nullable: true),
                    Revision = table.Column<string>(type: "TEXT", nullable: true),
                    DescriptionFirstLine = table.Column<string>(type: "TEXT", nullable: true),
                    ChangeType = table.Column<string>(type: "TEXT", nullable: true),
                    ApprovalAgencyNA = table.Column<bool>(type: "INTEGER", nullable: false),
                    Agency_FAA_Major = table.Column<bool>(type: "INTEGER", nullable: true),
                    Agency_FAA_Minor = table.Column<bool>(type: "INTEGER", nullable: true),
                    Agency_QAL_Type0 = table.Column<bool>(type: "INTEGER", nullable: true),
                    Agency_QAL_Type1 = table.Column<bool>(type: "INTEGER", nullable: true),
                    Agency_QAL_Type2 = table.Column<bool>(type: "INTEGER", nullable: true),
                    ReasonForChange = table.Column<string>(type: "TEXT", nullable: true),
                    DescriptionOfChange = table.Column<string>(type: "TEXT", nullable: true),
                    Justification = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactArtwork = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactCustomerDrawing = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactProductCert = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactCNCFiles = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactOIS = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactProductManual = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactConfigurator = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactPartMarking = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactWebsite = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactSoftware = table.Column<string>(type: "TEXT", nullable: true),
                    DispositionInProcess = table.Column<string>(type: "TEXT", nullable: true),
                    DispositionInProcessType = table.Column<string>(type: "TEXT", nullable: true),
                    DispositionOnOrder = table.Column<string>(type: "TEXT", nullable: true),
                    DispositionOnOrderType = table.Column<string>(type: "TEXT", nullable: true),
                    DispositionStores = table.Column<string>(type: "TEXT", nullable: true),
                    DispositionStoresType = table.Column<string>(type: "TEXT", nullable: true),
                    DispositionInField = table.Column<string>(type: "TEXT", nullable: true),
                    DispositionInFieldType = table.Column<string>(type: "TEXT", nullable: true),
                    AttachmentPath = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DevRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EcnRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EcnNumber = table.Column<string>(type: "TEXT", nullable: true),
                    RequestTitle = table.Column<string>(type: "TEXT", nullable: false),
                    PreparedBy = table.Column<string>(type: "TEXT", nullable: false),
                    RequestDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    RequestType = table.Column<string>(type: "TEXT", nullable: false),
                    DocumentAffected = table.Column<string>(type: "TEXT", nullable: true),
                    Revision = table.Column<string>(type: "TEXT", nullable: true),
                    DescriptionFirstLine = table.Column<string>(type: "TEXT", nullable: true),
                    ChangeType = table.Column<string>(type: "TEXT", nullable: true),
                    ApprovalAgencyNA = table.Column<bool>(type: "INTEGER", nullable: false),
                    Agency_FAA_Major = table.Column<bool>(type: "INTEGER", nullable: true),
                    Agency_FAA_Minor = table.Column<bool>(type: "INTEGER", nullable: true),
                    Agency_QAL_Type0 = table.Column<bool>(type: "INTEGER", nullable: true),
                    Agency_QAL_Type1 = table.Column<bool>(type: "INTEGER", nullable: true),
                    Agency_QAL_Type2 = table.Column<bool>(type: "INTEGER", nullable: true),
                    ReasonForChange = table.Column<string>(type: "TEXT", nullable: true),
                    DescriptionOfChange = table.Column<string>(type: "TEXT", nullable: true),
                    Justification = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactArtwork = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactCustomerDrawing = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactProductCert = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactCNCFiles = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactOIS = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactProductManual = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactConfigurator = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactPartMarking = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactWebsite = table.Column<string>(type: "TEXT", nullable: true),
                    ImpactSoftware = table.Column<string>(type: "TEXT", nullable: true),
                    DispositionInProcess = table.Column<string>(type: "TEXT", nullable: true),
                    DispositionInProcessType = table.Column<string>(type: "TEXT", nullable: true),
                    DispositionOnOrder = table.Column<string>(type: "TEXT", nullable: true),
                    DispositionOnOrderType = table.Column<string>(type: "TEXT", nullable: true),
                    DispositionStores = table.Column<string>(type: "TEXT", nullable: true),
                    DispositionStoresType = table.Column<string>(type: "TEXT", nullable: true),
                    DispositionInField = table.Column<string>(type: "TEXT", nullable: true),
                    DispositionInFieldType = table.Column<string>(type: "TEXT", nullable: true),
                    AttachmentPath = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EcnRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EwrRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EwrNumber = table.Column<string>(type: "TEXT", nullable: true),
                    RequestTitle = table.Column<string>(type: "TEXT", nullable: false),
                    PreparedBy = table.Column<string>(type: "TEXT", nullable: false),
                    RequestDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    RequestType = table.Column<string>(type: "TEXT", nullable: false),
                    DescriptionOfChange = table.Column<string>(type: "TEXT", nullable: true),
                    AdditionalTaskNotes = table.Column<string>(type: "TEXT", nullable: true),
                    IsAeroOemGroup = table.Column<bool>(type: "INTEGER", nullable: false),
                    AssignedTo = table.Column<string>(type: "TEXT", nullable: true),
                    CopyToOriginator = table.Column<bool>(type: "INTEGER", nullable: false),
                    DateCompleted = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsComplete = table.Column<bool>(type: "INTEGER", nullable: false),
                    Project = table.Column<string>(type: "TEXT", nullable: true),
                    ShipDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsSpecialsGroup = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsStandardsGroup = table.Column<bool>(type: "INTEGER", nullable: false),
                    StatusNotes = table.Column<string>(type: "TEXT", nullable: true),
                    CoNumber = table.Column<string>(type: "TEXT", nullable: true),
                    DevNumber = table.Column<string>(type: "TEXT", nullable: true),
                    Customer = table.Column<string>(type: "TEXT", nullable: true),
                    DateNeeded = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ModelNumber = table.Column<string>(type: "TEXT", nullable: true),
                    LineNumber = table.Column<string>(type: "TEXT", nullable: true),
                    ChargeNumber = table.Column<string>(type: "TEXT", nullable: true),
                    AttachmentPath = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EwrRequests", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DevRequests");

            migrationBuilder.DropTable(
                name: "EcnRequests");

            migrationBuilder.DropTable(
                name: "EwrRequests");
        }
    }
}
