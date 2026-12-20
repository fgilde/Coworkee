using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDynamicEntitiesAndExternalApis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DynamicConstants",
                schema: "cw",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Values = table.Column<string>(type: "text", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DynamicConstants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DynamicEntityStates",
                schema: "cw",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Generation = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DynamicEntityStates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DynamicImportDocuments",
                schema: "cw",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    SchemaKey = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    SchemaVersion = table.Column<int>(type: "integer", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: true),
                    FileName = table.Column<string>(type: "character varying(260)", maxLength: 260, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Size = table.Column<long>(type: "bigint", nullable: false),
                    Content = table.Column<byte[]>(type: "bytea", nullable: false),
                    Claim = table.Column<Guid>(type: "uuid", nullable: true),
                    ClaimedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    SavedRows = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DynamicImportDocuments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DynamicMappings",
                schema: "cw",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    SourceSet = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    TargetSet = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Rules = table.Column<string>(type: "text", nullable: false),
                    KeyTarget = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DynamicMappings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DynamicReferenceImages",
                schema: "cw",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SchemaKey = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    PropertyId = table.Column<Guid>(type: "uuid", nullable: false),
                    FileName = table.Column<string>(type: "character varying(260)", maxLength: 260, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Content = table.Column<byte[]>(type: "bytea", nullable: false),
                    RegionX = table.Column<double>(type: "double precision", nullable: true),
                    RegionY = table.Column<double>(type: "double precision", nullable: true),
                    RegionWidth = table.Column<double>(type: "double precision", nullable: true),
                    RegionHeight = table.Column<double>(type: "double precision", nullable: true),
                    Hint = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DynamicReferenceImages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DynamicSchemaJobs",
                schema: "cw",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    SchemaKey = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Total = table.Column<int>(type: "integer", nullable: false),
                    Processed = table.Column<int>(type: "integer", nullable: false),
                    Failed = table.Column<int>(type: "integer", nullable: false),
                    Message = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Args = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    StartedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    FinishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DynamicSchemaJobs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DynamicSchemas",
                schema: "cw",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Key = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    EntitySet = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Titles = table.Column<string>(type: "text", nullable: false),
                    Icon = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    DisplayTemplate = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    GroupingStyle = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PermissionMode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Source = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Webhooks = table.Column<bool>(type: "boolean", nullable: false),
                    Documents = table.Column<bool>(type: "boolean", nullable: false),
                    LocalCopies = table.Column<bool>(type: "boolean", nullable: false),
                    Search = table.Column<bool>(type: "boolean", nullable: false),
                    History = table.Column<bool>(type: "boolean", nullable: false),
                    ListDefaults = table.Column<string>(type: "text", nullable: true),
                    TenantIds = table.Column<string>(type: "text", nullable: true),
                    Feature = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Draft = table.Column<string>(type: "text", nullable: true),
                    Columns = table.Column<string>(type: "text", nullable: false),
                    CurrentVersion = table.Column<int>(type: "integer", nullable: false),
                    ArchivedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DynamicSchemas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DynamicValueLists",
                schema: "cw",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Key = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Titles = table.Column<string>(type: "text", nullable: false),
                    Attributes = table.Column<string>(type: "text", nullable: false),
                    Source = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DynamicValueLists", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExternalApiBindings",
                schema: "cw",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    OperationId = table.Column<Guid>(type: "uuid", nullable: false),
                    EntitySet = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Rules = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalApiBindings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExternalApiCalls",
                schema: "cw",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    JobId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Request = table.Column<string>(type: "text", nullable: false),
                    Response = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: true),
                    Error = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    DurationMs = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalApiCalls", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExternalApiConnections",
                schema: "cw",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    Key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    BaseUrl = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Service = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Auth = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    AuthName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    KeyLocation = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    TokenUrl = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Scope = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ProtectedSecret = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalApiConnections", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExternalApiJobs",
                schema: "cw",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    OperationId = table.Column<Guid>(type: "uuid", nullable: false),
                    BindingId = table.Column<Guid>(type: "uuid", nullable: true),
                    EntitySet = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    RecordIds = table.Column<List<Guid>>(type: "uuid[]", nullable: false, defaultValueSql: "'{}'"),
                    Url = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: false),
                    Headers = table.Column<string>(type: "text", nullable: false),
                    Body = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Attempts = table.Column<int>(type: "integer", nullable: false),
                    WaitingSince = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Polls = table.Column<int>(type: "integer", nullable: false),
                    ResultId = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Result = table.Column<string>(type: "text", nullable: true),
                    ResponseStatus = table.Column<int>(type: "integer", nullable: true),
                    Error = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    Explanation = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    FinishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalApiJobs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExternalApiOperations",
                schema: "cw",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    ConnectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Method = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Path = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Parameters = table.Column<string>(type: "text", nullable: false),
                    BodyMode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    BodyFields = table.Column<List<string>>(type: "text[]", nullable: false, defaultValueSql: "'{}'"),
                    ItemsPath = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ResponseMode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ResultIdPath = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    StatusPath = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    StatusField = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    DoneValues = table.Column<List<string>>(type: "text[]", nullable: false, defaultValueSql: "'{}'"),
                    FailedValues = table.Column<List<string>>(type: "text[]", nullable: false, defaultValueSql: "'{}'"),
                    FollowUpOf = table.Column<Guid>(type: "uuid", nullable: true),
                    IdempotencyKey = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalApiOperations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RecordAttachments",
                schema: "cw",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    EntityType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    EntityId = table.Column<Guid>(type: "uuid", nullable: false),
                    Slot = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Size = table.Column<long>(type: "bigint", nullable: false),
                    BlobKey = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecordAttachments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DynamicSchemaVersions",
                schema: "cw",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SchemaId = table.Column<Guid>(type: "uuid", nullable: false),
                    Number = table.Column<int>(type: "integer", nullable: false),
                    Definition = table.Column<string>(type: "text", nullable: false),
                    PublishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    PublishedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    Note = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DynamicSchemaVersions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DynamicSchemaVersions_DynamicSchemas_SchemaId",
                        column: x => x.SchemaId,
                        principalSchema: "cw",
                        principalTable: "DynamicSchemas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DynamicListValues",
                schema: "cw",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ListId = table.Column<Guid>(type: "uuid", nullable: false),
                    Label = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Titles = table.Column<string>(type: "text", nullable: false),
                    Aliases = table.Column<string>(type: "text", nullable: false),
                    ValidFrom = table.Column<DateOnly>(type: "date", nullable: true),
                    ValidTo = table.Column<DateOnly>(type: "date", nullable: true),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    Attributes = table.Column<string>(type: "text", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DynamicListValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DynamicListValues_DynamicValueLists_ListId",
                        column: x => x.ListId,
                        principalSchema: "cw",
                        principalTable: "DynamicValueLists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DynamicConstants_Name",
                schema: "cw",
                table: "DynamicConstants",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DynamicImportDocuments_TenantId_UserId_CreatedAt",
                schema: "cw",
                table: "DynamicImportDocuments",
                columns: new[] { "TenantId", "UserId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_DynamicListValues_ListId_Label",
                schema: "cw",
                table: "DynamicListValues",
                columns: new[] { "ListId", "Label" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DynamicMappings_SourceSet",
                schema: "cw",
                table: "DynamicMappings",
                column: "SourceSet");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicReferenceImages_SchemaKey_PropertyId",
                schema: "cw",
                table: "DynamicReferenceImages",
                columns: new[] { "SchemaKey", "PropertyId" });

            migrationBuilder.CreateIndex(
                name: "IX_DynamicSchemaJobs_SchemaKey_Status",
                schema: "cw",
                table: "DynamicSchemaJobs",
                columns: new[] { "SchemaKey", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_DynamicSchemaJobs_UserId_CreatedAt",
                schema: "cw",
                table: "DynamicSchemaJobs",
                columns: new[] { "UserId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_DynamicSchemas_EntitySet",
                schema: "cw",
                table: "DynamicSchemas",
                column: "EntitySet",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DynamicSchemas_Key",
                schema: "cw",
                table: "DynamicSchemas",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DynamicSchemaVersions_SchemaId_Number",
                schema: "cw",
                table: "DynamicSchemaVersions",
                columns: new[] { "SchemaId", "Number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DynamicValueLists_Key",
                schema: "cw",
                table: "DynamicValueLists",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExternalApiBindings_TenantId_EntitySet",
                schema: "cw",
                table: "ExternalApiBindings",
                columns: new[] { "TenantId", "EntitySet" });

            migrationBuilder.CreateIndex(
                name: "IX_ExternalApiCalls_JobId_CreatedAt",
                schema: "cw",
                table: "ExternalApiCalls",
                columns: new[] { "JobId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ExternalApiConnections_TenantId_Key",
                schema: "cw",
                table: "ExternalApiConnections",
                columns: new[] { "TenantId", "Key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExternalApiJobs_TenantId_CreatedAt",
                schema: "cw",
                table: "ExternalApiJobs",
                columns: new[] { "TenantId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ExternalApiJobs_TenantId_CreatedBy_CreatedAt",
                schema: "cw",
                table: "ExternalApiJobs",
                columns: new[] { "TenantId", "CreatedBy", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ExternalApiOperations_TenantId_ConnectionId_Key",
                schema: "cw",
                table: "ExternalApiOperations",
                columns: new[] { "TenantId", "ConnectionId", "Key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecordAttachments_TenantId_EntityType_EntityId_Slot",
                schema: "cw",
                table: "RecordAttachments",
                columns: new[] { "TenantId", "EntityType", "EntityId", "Slot" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DynamicConstants",
                schema: "cw");

            migrationBuilder.DropTable(
                name: "DynamicEntityStates",
                schema: "cw");

            migrationBuilder.DropTable(
                name: "DynamicImportDocuments",
                schema: "cw");

            migrationBuilder.DropTable(
                name: "DynamicListValues",
                schema: "cw");

            migrationBuilder.DropTable(
                name: "DynamicMappings",
                schema: "cw");

            migrationBuilder.DropTable(
                name: "DynamicReferenceImages",
                schema: "cw");

            migrationBuilder.DropTable(
                name: "DynamicSchemaJobs",
                schema: "cw");

            migrationBuilder.DropTable(
                name: "DynamicSchemaVersions",
                schema: "cw");

            migrationBuilder.DropTable(
                name: "ExternalApiBindings",
                schema: "cw");

            migrationBuilder.DropTable(
                name: "ExternalApiCalls",
                schema: "cw");

            migrationBuilder.DropTable(
                name: "ExternalApiConnections",
                schema: "cw");

            migrationBuilder.DropTable(
                name: "ExternalApiJobs",
                schema: "cw");

            migrationBuilder.DropTable(
                name: "ExternalApiOperations",
                schema: "cw");

            migrationBuilder.DropTable(
                name: "RecordAttachments",
                schema: "cw");

            migrationBuilder.DropTable(
                name: "DynamicValueLists",
                schema: "cw");

            migrationBuilder.DropTable(
                name: "DynamicSchemas",
                schema: "cw");
        }
    }
}
