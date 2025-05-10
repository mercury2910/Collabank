using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GSOFTcore.gAMSPro.Migrations
{
    public partial class AddRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TSDB_ACTION",
                columns: table => new
                {
                    ACTION_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ACTION_CODE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ACTION_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    REQUIRED_REASON = table.Column<bool>(type: "bit", nullable: false),
                    RESULT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NOTES = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RECORD_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MAKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AUTH_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CHECKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    APPROVE_DT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATE_DT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TSDB_ACTION", x => x.ACTION_ID);
                });

            migrationBuilder.CreateTable(
                name: "TSDB_CLUSTER",
                columns: table => new
                {
                    CLUSTER_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CLUSTER_CODE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CLUSTER_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NOTES = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RECORD_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MAKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AUTH_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CHECKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    APPROVE_DT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATE_DT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TSDB_CLUSTER", x => x.CLUSTER_ID);
                });

            migrationBuilder.CreateTable(
                name: "TSDB_LOCATION",
                columns: table => new
                {
                    LOCATION_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LOCATION_CODE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LOCATION_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ADDRESS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    COORDINATES = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NOTES = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RECORD_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MAKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AUTH_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CHECKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    APPROVE_DT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATE_DT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TSDB_LOCATION", x => x.LOCATION_ID);
                });

            migrationBuilder.CreateTable(
                name: "TSDB_NOTIFICATION",
                columns: table => new
                {
                    NOTIFICATION_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ONE_SIGNAL_ID = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ONE_SIGNAL_NOTIFICATION_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HEADING = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CONTENT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IS_READ = table.Column<bool>(type: "bit", nullable: false),
                    CREATE_DT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATE_DT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TSDB_NOTIFICATION", x => x.NOTIFICATION_ID);
                });

            migrationBuilder.CreateTable(
                name: "TSDB_REQUESTTYPE",
                columns: table => new
                {
                    REQ_TYPE_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    REQ_TYPE_CODE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    REQ_TYPE_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RESULT_TYPE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STEP_ORDER = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TOTAL_TIME_IN_PROVINCE = table.Column<int>(type: "int", nullable: true),
                    TOTAL_TIME_OUT_PROVINCE = table.Column<int>(type: "int", nullable: true),
                    REQUIRED_COMMIT_IN_PROVINCE = table.Column<bool>(type: "bit", nullable: false),
                    REQUIRED_COMMIT_OUT_PROVINCE = table.Column<bool>(type: "bit", nullable: false),
                    NOTES = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RECORD_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MAKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AUTH_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CHECKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    APPROVE_DT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATE_DT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TSDB_REQUESTTYPE", x => x.REQ_TYPE_ID);
                });

            migrationBuilder.CreateTable(
                name: "TSDB_STATUS",
                columns: table => new
                {
                    STATUS_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    STATUS_CODE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STATUS_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STATUS_RACK = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NOTES = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RECORD_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MAKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AUTH_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CHECKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    APPROVE_DT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATE_DT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TSDB_STATUS", x => x.STATUS_ID);
                });

            migrationBuilder.CreateTable(
                name: "TSDB_UNIT",
                columns: table => new
                {
                    UNIT_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UNIT_CODE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UNIT_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ADDRESS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    COORDINATES = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PHONE_NUMBER = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NOTES = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RECORD_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MAKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AUTH_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CHECKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    APPROVE_DT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATE_DT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TSDB_UNIT", x => x.UNIT_ID);
                });

            migrationBuilder.CreateTable(
                name: "TSDB_ACTION_ROLE",
                columns: table => new
                {
                    ACTION_ROLE_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ACTION_ID = table.Column<int>(type: "int", nullable: false),
                    ROLE_ID = table.Column<int>(type: "int", nullable: false),
                    DESCRIPTION = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATE_DT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TSDB_ACTION_ROLE", x => x.ACTION_ROLE_ID);
                    table.ForeignKey(
                        name: "FK_TSDB_ACTION_ROLE_TSDB_ACTION_ACTION_ID",
                        column: x => x.ACTION_ID,
                        principalTable: "TSDB_ACTION",
                        principalColumn: "ACTION_ID");
                });

            migrationBuilder.CreateTable(
                name: "TSDB_REASON",
                columns: table => new
                {
                    REASON_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    REASON_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ACTION_ID = table.Column<int>(type: "int", nullable: false),
                    NOTES = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RECORD_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MAKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AUTH_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CHECKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    APPROVE_DT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATE_DT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TSDB_REASON", x => x.REASON_ID);
                    table.ForeignKey(
                        name: "FK_TSDB_REASON_TSDB_ACTION_ACTION_ID",
                        column: x => x.ACTION_ID,
                        principalTable: "TSDB_ACTION",
                        principalColumn: "ACTION_ID");
                });

            migrationBuilder.CreateTable(
                name: "TSDB_PROCESS_STEP",
                columns: table => new
                {
                    PROCESS_STEP_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    STEP_CODE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STEP_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    INITIAL_STATUS_ID = table.Column<int>(type: "int", nullable: false),
                    REQUIRED_IMAGE = table.Column<bool>(type: "bit", nullable: false),
                    REQUIRED_POSITION = table.Column<bool>(type: "bit", nullable: false),
                    ALLOWABLE_RADIUS = table.Column<int>(type: "int", nullable: true),
                    REQUIRED_COMMIT = table.Column<bool>(type: "bit", nullable: false),
                    NOTES = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RECORD_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MAKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AUTH_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CHECKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    APPROVE_DT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATE_DT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TSDB_PROCESS_STEP", x => x.PROCESS_STEP_ID);
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_STEP_TSDB_STATUS_INITIAL_STATUS_ID",
                        column: x => x.INITIAL_STATUS_ID,
                        principalTable: "TSDB_STATUS",
                        principalColumn: "STATUS_ID");
                });

            migrationBuilder.CreateTable(
                name: "TSDB_EMPLOYEE",
                columns: table => new
                {
                    EMPLOYEE_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EMPLOYEE_CODE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EMPLOYEE_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    USERNAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PHONE_NUMBER = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TITLE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BRANCH_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DEP_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UNIT_ID = table.Column<int>(type: "int", nullable: true),
                    NOTES = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RECORD_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MAKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AUTH_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CHECKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    APPROVE_DT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATE_DT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TSDB_EMPLOYEE", x => x.EMPLOYEE_ID);
                    table.ForeignKey(
                        name: "FK_TSDB_EMPLOYEE_TSDB_UNIT_UNIT_ID",
                        column: x => x.UNIT_ID,
                        principalTable: "TSDB_UNIT",
                        principalColumn: "UNIT_ID");
                });

            migrationBuilder.CreateTable(
                name: "TSDB_UNIT_CLUSTER",
                columns: table => new
                {
                    UNIT_CLUSTER_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CLUSTER_ID = table.Column<int>(type: "int", nullable: false),
                    UNIT_ID = table.Column<int>(type: "int", nullable: false),
                    CREATE_DT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATE_DT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TSDB_UNIT_CLUSTER", x => x.UNIT_CLUSTER_ID);
                    table.ForeignKey(
                        name: "FK_TSDB_UNIT_CLUSTER_TSDB_CLUSTER_CLUSTER_ID",
                        column: x => x.CLUSTER_ID,
                        principalTable: "TSDB_CLUSTER",
                        principalColumn: "CLUSTER_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_UNIT_CLUSTER_TSDB_UNIT_UNIT_ID",
                        column: x => x.UNIT_ID,
                        principalTable: "TSDB_UNIT",
                        principalColumn: "UNIT_ID");
                });

            migrationBuilder.CreateTable(
                name: "TSDB_PROCESS_STEP_ACTION",
                columns: table => new
                {
                    PRO_ACTION_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    STEP_ID = table.Column<int>(type: "int", nullable: false),
                    STATUS_ID = table.Column<int>(type: "int", nullable: false),
                    ACTION_ID = table.Column<int>(type: "int", nullable: false),
                    POSTSTATUS_ID = table.Column<int>(type: "int", nullable: false),
                    POSTPROCESS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATE_DT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TSDB_PROCESS_STEP_ACTION", x => x.PRO_ACTION_ID);
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_STEP_ACTION_TSDB_ACTION_ACTION_ID",
                        column: x => x.ACTION_ID,
                        principalTable: "TSDB_ACTION",
                        principalColumn: "ACTION_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_STEP_ACTION_TSDB_PROCESS_STEP_STEP_ID",
                        column: x => x.STEP_ID,
                        principalTable: "TSDB_PROCESS_STEP",
                        principalColumn: "PROCESS_STEP_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_STEP_ACTION_TSDB_STATUS_POSTSTATUS_ID",
                        column: x => x.POSTSTATUS_ID,
                        principalTable: "TSDB_STATUS",
                        principalColumn: "STATUS_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_STEP_ACTION_TSDB_STATUS_STATUS_ID",
                        column: x => x.STATUS_ID,
                        principalTable: "TSDB_STATUS",
                        principalColumn: "STATUS_ID");
                });

            migrationBuilder.CreateTable(
                name: "TSDB_PROCESS_STEP_REQUESTTYPE",
                columns: table => new
                {
                    PRO_REQTYPE_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    STEP_ID = table.Column<int>(type: "int", nullable: false),
                    REQ_TYPE_ID = table.Column<int>(type: "int", nullable: false),
                    TIME_IN_PROVINCE = table.Column<int>(type: "int", nullable: true),
                    TIME_OUT_PROVINCE = table.Column<int>(type: "int", nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATE_DT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TSDB_PROCESS_STEP_REQUESTTYPE", x => x.PRO_REQTYPE_ID);
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_STEP_REQUESTTYPE_TSDB_PROCESS_STEP_STEP_ID",
                        column: x => x.STEP_ID,
                        principalTable: "TSDB_PROCESS_STEP",
                        principalColumn: "PROCESS_STEP_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_STEP_REQUESTTYPE_TSDB_REQUESTTYPE_REQ_TYPE_ID",
                        column: x => x.REQ_TYPE_ID,
                        principalTable: "TSDB_REQUESTTYPE",
                        principalColumn: "REQ_TYPE_ID");
                });

            migrationBuilder.CreateTable(
                name: "TSDB_EMPLOYEE_CLUSTER",
                columns: table => new
                {
                    EMP_CLUSTER_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EMPLOYEE_ID = table.Column<int>(type: "int", nullable: false),
                    CLUSTER_ID = table.Column<int>(type: "int", nullable: false),
                    RECORD_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATE_DT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TSDB_EMPLOYEE_CLUSTER", x => x.EMP_CLUSTER_ID);
                    table.ForeignKey(
                        name: "FK_TSDB_EMPLOYEE_CLUSTER_TSDB_CLUSTER_CLUSTER_ID",
                        column: x => x.CLUSTER_ID,
                        principalTable: "TSDB_CLUSTER",
                        principalColumn: "CLUSTER_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_EMPLOYEE_CLUSTER_TSDB_EMPLOYEE_EMPLOYEE_ID",
                        column: x => x.EMPLOYEE_ID,
                        principalTable: "TSDB_EMPLOYEE",
                        principalColumn: "EMPLOYEE_ID");
                });

            migrationBuilder.CreateTable(
                name: "TSDB_PROCESS_HISTORY",
                columns: table => new
                {
                    PROCESS_HISTORY_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    REQ_TYPE_ID = table.Column<int>(type: "int", nullable: false),
                    PROCESS_ID = table.Column<int>(type: "int", nullable: false),
                    LOCATION_ID = table.Column<int>(type: "int", nullable: false),
                    EXEC_EMPLOYEE_ID = table.Column<int>(type: "int", nullable: false),
                    REQ_UNIT_ID = table.Column<int>(type: "int", nullable: false),
                    EXEC_UNIT_ID = table.Column<int>(type: "int", nullable: true),
                    UPDATER = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STEP_ID = table.Column<int>(type: "int", nullable: false),
                    PRESTATUS_ID = table.Column<int>(type: "int", nullable: false),
                    POSTSTATUS_ID = table.Column<int>(type: "int", nullable: false),
                    ACTION_ID = table.Column<int>(type: "int", nullable: false),
                    EXEC_TIME = table.Column<DateTime>(type: "datetime2", nullable: false),
                    REQUIRED_COMPLETION_TIME = table.Column<DateTime>(type: "datetime2", nullable: false),
                    POSITION = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    REASON_ID = table.Column<int>(type: "int", nullable: true),
                    REASON_CONTENT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATE_DT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TSDB_PROCESS_HISTORY", x => x.PROCESS_HISTORY_ID);
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_HISTORY_TSDB_ACTION_ACTION_ID",
                        column: x => x.ACTION_ID,
                        principalTable: "TSDB_ACTION",
                        principalColumn: "ACTION_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_HISTORY_TSDB_EMPLOYEE_EXEC_EMPLOYEE_ID",
                        column: x => x.EXEC_EMPLOYEE_ID,
                        principalTable: "TSDB_EMPLOYEE",
                        principalColumn: "EMPLOYEE_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_HISTORY_TSDB_LOCATION_LOCATION_ID",
                        column: x => x.LOCATION_ID,
                        principalTable: "TSDB_LOCATION",
                        principalColumn: "LOCATION_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_HISTORY_TSDB_PROCESS_STEP_STEP_ID",
                        column: x => x.STEP_ID,
                        principalTable: "TSDB_PROCESS_STEP",
                        principalColumn: "PROCESS_STEP_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_HISTORY_TSDB_REASON_REASON_ID",
                        column: x => x.REASON_ID,
                        principalTable: "TSDB_REASON",
                        principalColumn: "REASON_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_HISTORY_TSDB_REQUESTTYPE_REQ_TYPE_ID",
                        column: x => x.REQ_TYPE_ID,
                        principalTable: "TSDB_REQUESTTYPE",
                        principalColumn: "REQ_TYPE_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_HISTORY_TSDB_STATUS_POSTSTATUS_ID",
                        column: x => x.POSTSTATUS_ID,
                        principalTable: "TSDB_STATUS",
                        principalColumn: "STATUS_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_HISTORY_TSDB_STATUS_PRESTATUS_ID",
                        column: x => x.PRESTATUS_ID,
                        principalTable: "TSDB_STATUS",
                        principalColumn: "STATUS_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_HISTORY_TSDB_UNIT_EXEC_UNIT_ID",
                        column: x => x.EXEC_UNIT_ID,
                        principalTable: "TSDB_UNIT",
                        principalColumn: "UNIT_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_HISTORY_TSDB_UNIT_REQ_UNIT_ID",
                        column: x => x.REQ_UNIT_ID,
                        principalTable: "TSDB_UNIT",
                        principalColumn: "UNIT_ID");
                });

            migrationBuilder.CreateTable(
                name: "TSDB_PROCESS_FILE",
                columns: table => new
                {
                    PROCESS_FILE_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FILE_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PROCESS_HISTORY_ID = table.Column<int>(type: "int", nullable: false),
                    CREATE_DT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATE_DT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TSDB_PROCESS_FILE", x => x.PROCESS_FILE_ID);
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_FILE_TSDB_PROCESS_HISTORY_PROCESS_HISTORY_ID",
                        column: x => x.PROCESS_HISTORY_ID,
                        principalTable: "TSDB_PROCESS_HISTORY",
                        principalColumn: "PROCESS_HISTORY_ID");
                });

            migrationBuilder.CreateTable(
                name: "TSDB_REQUEST",
                columns: table => new
                {
                    REQ_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    REQ_CODE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    REQ_UNIT_ID = table.Column<int>(type: "int", nullable: false),
                    RECORD_MANAGER_ID = table.Column<int>(type: "int", nullable: false),
                    EXEC_UNIT_ID = table.Column<int>(type: "int", nullable: false),
                    RECEIVING_TIME = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PROGRESS_ID = table.Column<int>(type: "int", nullable: true),
                    COLLATERAL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EXEC_AREA = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CUSTOMER = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PHONE_NUMBER = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    REQ_TYPE_ORDER = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ATTATCHED_FILE_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IS_DISTRIBUTED = table.Column<bool>(type: "bit", nullable: false),
                    IS_EXPIRED = table.Column<bool>(type: "bit", nullable: false),
                    IS_COMPLETED = table.Column<bool>(type: "bit", nullable: false),
                    NOTES = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STATE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RECORD_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MAKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AUTH_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CHECKER_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    APPROVE_DT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATE_DT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TSDB_REQUEST", x => x.REQ_ID);
                    table.ForeignKey(
                        name: "FK_TSDB_REQUEST_TSDB_CLUSTER_EXEC_UNIT_ID",
                        column: x => x.EXEC_UNIT_ID,
                        principalTable: "TSDB_CLUSTER",
                        principalColumn: "CLUSTER_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_REQUEST_TSDB_EMPLOYEE_RECORD_MANAGER_ID",
                        column: x => x.RECORD_MANAGER_ID,
                        principalTable: "TSDB_EMPLOYEE",
                        principalColumn: "EMPLOYEE_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_REQUEST_TSDB_UNIT_REQ_UNIT_ID",
                        column: x => x.REQ_UNIT_ID,
                        principalTable: "TSDB_UNIT",
                        principalColumn: "UNIT_ID");
                });

            migrationBuilder.CreateTable(
                name: "TSDB_PROCESS",
                columns: table => new
                {
                    PROCESS_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    REQ_ID = table.Column<int>(type: "int", nullable: false),
                    REQ_TYPE_ID = table.Column<int>(type: "int", nullable: false),
                    LOCATION_ID = table.Column<int>(type: "int", nullable: true),
                    EXEC_EMPLOYEE_ID = table.Column<int>(type: "int", nullable: true),
                    EXEC_UNIT_ID = table.Column<int>(type: "int", nullable: true),
                    PROGRESS_ID = table.Column<int>(type: "int", nullable: true),
                    STATUS_ID = table.Column<int>(type: "int", nullable: true),
                    EXEC_TIME = table.Column<DateTime>(type: "datetime2", nullable: true),
                    REQUIRE_COMPLETION_TIME = table.Column<DateTime>(type: "datetime2", nullable: true),
                    STATE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IS_DISTRIBUTED = table.Column<bool>(type: "bit", nullable: false),
                    IS_EXPIRED = table.Column<bool>(type: "bit", nullable: false),
                    IS_COMPLETED = table.Column<bool>(type: "bit", nullable: false),
                    RECORD_STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATE_DT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TSDB_PROCESS", x => x.PROCESS_ID);
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_TSDB_EMPLOYEE_EXEC_EMPLOYEE_ID",
                        column: x => x.EXEC_EMPLOYEE_ID,
                        principalTable: "TSDB_EMPLOYEE",
                        principalColumn: "EMPLOYEE_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_TSDB_LOCATION_LOCATION_ID",
                        column: x => x.LOCATION_ID,
                        principalTable: "TSDB_LOCATION",
                        principalColumn: "LOCATION_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_TSDB_PROCESS_STEP_PROGRESS_ID",
                        column: x => x.PROGRESS_ID,
                        principalTable: "TSDB_PROCESS_STEP",
                        principalColumn: "PROCESS_STEP_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_TSDB_REQUEST_REQ_ID",
                        column: x => x.REQ_ID,
                        principalTable: "TSDB_REQUEST",
                        principalColumn: "REQ_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_TSDB_REQUESTTYPE_REQ_TYPE_ID",
                        column: x => x.REQ_TYPE_ID,
                        principalTable: "TSDB_REQUESTTYPE",
                        principalColumn: "REQ_TYPE_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_TSDB_STATUS_STATUS_ID",
                        column: x => x.STATUS_ID,
                        principalTable: "TSDB_STATUS",
                        principalColumn: "STATUS_ID");
                    table.ForeignKey(
                        name: "FK_TSDB_PROCESS_TSDB_UNIT_EXEC_UNIT_ID",
                        column: x => x.EXEC_UNIT_ID,
                        principalTable: "TSDB_UNIT",
                        principalColumn: "UNIT_ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_ACTION_ROLE_ACTION_ID",
                table: "TSDB_ACTION_ROLE",
                column: "ACTION_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_EMPLOYEE_UNIT_ID",
                table: "TSDB_EMPLOYEE",
                column: "UNIT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_EMPLOYEE_CLUSTER_CLUSTER_ID",
                table: "TSDB_EMPLOYEE_CLUSTER",
                column: "CLUSTER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_EMPLOYEE_CLUSTER_EMPLOYEE_ID",
                table: "TSDB_EMPLOYEE_CLUSTER",
                column: "EMPLOYEE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_NOTIFICATION_ONE_SIGNAL_ID",
                table: "TSDB_NOTIFICATION",
                column: "ONE_SIGNAL_ID",
                unique: true,
                filter: "[ONE_SIGNAL_ID] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_EXEC_EMPLOYEE_ID",
                table: "TSDB_PROCESS",
                column: "EXEC_EMPLOYEE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_EXEC_UNIT_ID",
                table: "TSDB_PROCESS",
                column: "EXEC_UNIT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_LOCATION_ID",
                table: "TSDB_PROCESS",
                column: "LOCATION_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_PROGRESS_ID",
                table: "TSDB_PROCESS",
                column: "PROGRESS_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_REQ_ID",
                table: "TSDB_PROCESS",
                column: "REQ_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_REQ_TYPE_ID",
                table: "TSDB_PROCESS",
                column: "REQ_TYPE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_STATUS_ID",
                table: "TSDB_PROCESS",
                column: "STATUS_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_FILE_PROCESS_HISTORY_ID",
                table: "TSDB_PROCESS_FILE",
                column: "PROCESS_HISTORY_ID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_HISTORY_ACTION_ID",
                table: "TSDB_PROCESS_HISTORY",
                column: "ACTION_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_HISTORY_EXEC_EMPLOYEE_ID",
                table: "TSDB_PROCESS_HISTORY",
                column: "EXEC_EMPLOYEE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_HISTORY_EXEC_UNIT_ID",
                table: "TSDB_PROCESS_HISTORY",
                column: "EXEC_UNIT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_HISTORY_LOCATION_ID",
                table: "TSDB_PROCESS_HISTORY",
                column: "LOCATION_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_HISTORY_POSTSTATUS_ID",
                table: "TSDB_PROCESS_HISTORY",
                column: "POSTSTATUS_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_HISTORY_PRESTATUS_ID",
                table: "TSDB_PROCESS_HISTORY",
                column: "PRESTATUS_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_HISTORY_PROCESS_ID",
                table: "TSDB_PROCESS_HISTORY",
                column: "PROCESS_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_HISTORY_REASON_ID",
                table: "TSDB_PROCESS_HISTORY",
                column: "REASON_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_HISTORY_REQ_TYPE_ID",
                table: "TSDB_PROCESS_HISTORY",
                column: "REQ_TYPE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_HISTORY_REQ_UNIT_ID",
                table: "TSDB_PROCESS_HISTORY",
                column: "REQ_UNIT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_HISTORY_STEP_ID",
                table: "TSDB_PROCESS_HISTORY",
                column: "STEP_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_STEP_INITIAL_STATUS_ID",
                table: "TSDB_PROCESS_STEP",
                column: "INITIAL_STATUS_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_STEP_ACTION_ACTION_ID",
                table: "TSDB_PROCESS_STEP_ACTION",
                column: "ACTION_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_STEP_ACTION_POSTSTATUS_ID",
                table: "TSDB_PROCESS_STEP_ACTION",
                column: "POSTSTATUS_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_STEP_ACTION_STATUS_ID",
                table: "TSDB_PROCESS_STEP_ACTION",
                column: "STATUS_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_STEP_ACTION_STEP_ID",
                table: "TSDB_PROCESS_STEP_ACTION",
                column: "STEP_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_STEP_REQUESTTYPE_REQ_TYPE_ID",
                table: "TSDB_PROCESS_STEP_REQUESTTYPE",
                column: "REQ_TYPE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_PROCESS_STEP_REQUESTTYPE_STEP_ID",
                table: "TSDB_PROCESS_STEP_REQUESTTYPE",
                column: "STEP_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_REASON_ACTION_ID",
                table: "TSDB_REASON",
                column: "ACTION_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_REQUEST_EXEC_UNIT_ID",
                table: "TSDB_REQUEST",
                column: "EXEC_UNIT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_REQUEST_PROGRESS_ID",
                table: "TSDB_REQUEST",
                column: "PROGRESS_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_REQUEST_RECORD_MANAGER_ID",
                table: "TSDB_REQUEST",
                column: "RECORD_MANAGER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_REQUEST_REQ_UNIT_ID",
                table: "TSDB_REQUEST",
                column: "REQ_UNIT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_UNIT_CLUSTER_CLUSTER_ID",
                table: "TSDB_UNIT_CLUSTER",
                column: "CLUSTER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TSDB_UNIT_CLUSTER_UNIT_ID",
                table: "TSDB_UNIT_CLUSTER",
                column: "UNIT_ID");

            migrationBuilder.AddForeignKey(
                name: "FK_TSDB_PROCESS_HISTORY_TSDB_PROCESS_PROCESS_ID",
                table: "TSDB_PROCESS_HISTORY",
                column: "PROCESS_ID",
                principalTable: "TSDB_PROCESS",
                principalColumn: "PROCESS_ID");

            migrationBuilder.AddForeignKey(
                name: "FK_TSDB_REQUEST_TSDB_PROCESS_PROGRESS_ID",
                table: "TSDB_REQUEST",
                column: "PROGRESS_ID",
                principalTable: "TSDB_PROCESS",
                principalColumn: "PROCESS_ID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TSDB_EMPLOYEE_TSDB_UNIT_UNIT_ID",
                table: "TSDB_EMPLOYEE");

            migrationBuilder.DropForeignKey(
                name: "FK_TSDB_PROCESS_TSDB_UNIT_EXEC_UNIT_ID",
                table: "TSDB_PROCESS");

            migrationBuilder.DropForeignKey(
                name: "FK_TSDB_REQUEST_TSDB_UNIT_REQ_UNIT_ID",
                table: "TSDB_REQUEST");

            migrationBuilder.DropForeignKey(
                name: "FK_TSDB_REQUEST_TSDB_CLUSTER_EXEC_UNIT_ID",
                table: "TSDB_REQUEST");

            migrationBuilder.DropForeignKey(
                name: "FK_TSDB_PROCESS_TSDB_EMPLOYEE_EXEC_EMPLOYEE_ID",
                table: "TSDB_PROCESS");

            migrationBuilder.DropForeignKey(
                name: "FK_TSDB_REQUEST_TSDB_EMPLOYEE_RECORD_MANAGER_ID",
                table: "TSDB_REQUEST");

            migrationBuilder.DropForeignKey(
                name: "FK_TSDB_PROCESS_TSDB_LOCATION_LOCATION_ID",
                table: "TSDB_PROCESS");

            migrationBuilder.DropForeignKey(
                name: "FK_TSDB_PROCESS_TSDB_PROCESS_STEP_PROGRESS_ID",
                table: "TSDB_PROCESS");

            migrationBuilder.DropForeignKey(
                name: "FK_TSDB_PROCESS_TSDB_REQUEST_REQ_ID",
                table: "TSDB_PROCESS");

            migrationBuilder.DropTable(
                name: "TSDB_ACTION_ROLE");

            migrationBuilder.DropTable(
                name: "TSDB_EMPLOYEE_CLUSTER");

            migrationBuilder.DropTable(
                name: "TSDB_NOTIFICATION");

            migrationBuilder.DropTable(
                name: "TSDB_PROCESS_FILE");

            migrationBuilder.DropTable(
                name: "TSDB_PROCESS_STEP_ACTION");

            migrationBuilder.DropTable(
                name: "TSDB_PROCESS_STEP_REQUESTTYPE");

            migrationBuilder.DropTable(
                name: "TSDB_UNIT_CLUSTER");

            migrationBuilder.DropTable(
                name: "TSDB_PROCESS_HISTORY");

            migrationBuilder.DropTable(
                name: "TSDB_REASON");

            migrationBuilder.DropTable(
                name: "TSDB_ACTION");

            migrationBuilder.DropTable(
                name: "TSDB_UNIT");

            migrationBuilder.DropTable(
                name: "TSDB_CLUSTER");

            migrationBuilder.DropTable(
                name: "TSDB_EMPLOYEE");

            migrationBuilder.DropTable(
                name: "TSDB_LOCATION");

            migrationBuilder.DropTable(
                name: "TSDB_PROCESS_STEP");

            migrationBuilder.DropTable(
                name: "TSDB_REQUEST");

            migrationBuilder.DropTable(
                name: "TSDB_PROCESS");

            migrationBuilder.DropTable(
                name: "TSDB_REQUESTTYPE");

            migrationBuilder.DropTable(
                name: "TSDB_STATUS");
        }
    }
}
