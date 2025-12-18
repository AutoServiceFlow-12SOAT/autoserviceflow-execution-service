using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoServiceFlow.Execution.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "executions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    order_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    client_id = table.Column<Guid>(type: "uuid", nullable: false),
                    client_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    budget_id = table.Column<Guid>(type: "uuid", nullable: false),
                    budget_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    technician_id = table.Column<Guid>(type: "uuid", nullable: true),
                    technician_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    workstation_id = table.Column<Guid>(type: "uuid", nullable: true),
                    workstation_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    progress_percent = table.Column<int>(type: "integer", nullable: false),
                    diagnostic_notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    repair_notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    failure_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    assigned_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    started_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    completed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    estimated_completion_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_executions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "technicians",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    specialization = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    current_execution_id = table.Column<Guid>(type: "uuid", nullable: true),
                    current_workstation_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    last_activity_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_technicians", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "workstations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    current_execution_id = table.Column<Guid>(type: "uuid", nullable: true),
                    current_technician_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_workstations", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_executions_code",
                table: "executions",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_executions_order_id",
                table: "executions",
                column: "order_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_executions_status",
                table: "executions",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_executions_technician_id",
                table: "executions",
                column: "technician_id");

            migrationBuilder.CreateIndex(
                name: "IX_technicians_is_active",
                table: "technicians",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_technicians_status",
                table: "technicians",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_workstations_is_active",
                table: "workstations",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_workstations_name",
                table: "workstations",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_workstations_status",
                table: "workstations",
                column: "status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "executions");

            migrationBuilder.DropTable(
                name: "technicians");

            migrationBuilder.DropTable(
                name: "workstations");
        }
    }
}
