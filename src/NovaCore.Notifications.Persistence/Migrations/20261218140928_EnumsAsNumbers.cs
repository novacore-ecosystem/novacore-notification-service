using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovaCore.Notifications.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EnumsAsNumbers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Rewrite stored names as numbers, then cast; the provider cannot cast text to integer on its own
            migrationBuilder.Sql(@"
                UPDATE notification_campaigns SET
                    status = CASE status WHEN 'Active' THEN '2' WHEN 'Completed' THEN '4' WHEN 'Disabled' THEN '5' WHEN 'Draft' THEN '1' WHEN 'Paused' THEN '3' ELSE status END;
                UPDATE notification_channels SET
                    channel_type = CASE channel_type WHEN 'Email' THEN '2' WHEN 'Facebook' THEN '4' WHEN 'InApp' THEN '1' WHEN 'Push' THEN '6' WHEN 'SignalR' THEN '7' WHEN 'Telegram' THEN '3' WHEN 'Zalo' THEN '5' ELSE channel_type END;
                UPDATE notification_groups SET
                    audience_type = CASE audience_type WHEN 'All' THEN '1' WHEN 'Roles' THEN '2' WHEN 'SpecificUsers' THEN '3' ELSE audience_type END;
                UPDATE notification_templates SET
                    channel = CASE channel WHEN 'Email' THEN '2' WHEN 'Facebook' THEN '4' WHEN 'InApp' THEN '1' WHEN 'Push' THEN '6' WHEN 'SignalR' THEN '7' WHEN 'Telegram' THEN '3' WHEN 'Zalo' THEN '5' ELSE channel END;
                UPDATE user_notifications SET
                    status = CASE status WHEN 'Archived' THEN '3' WHEN 'Read' THEN '2' WHEN 'Unread' THEN '1' ELSE status END,
                    priority = CASE priority WHEN 'High' THEN '3' WHEN 'Low' THEN '1' WHEN 'Normal' THEN '2' WHEN 'Urgent' THEN '4' ELSE priority END;
                ALTER TABLE notification_campaigns
                    ALTER COLUMN status TYPE integer USING status::integer;
                ALTER TABLE notification_channels
                    ALTER COLUMN channel_type TYPE integer USING channel_type::integer;
                ALTER TABLE notification_groups
                    ALTER COLUMN audience_type TYPE integer USING audience_type::integer;
                ALTER TABLE notification_templates
                    ALTER COLUMN channel TYPE integer USING channel::integer;
                ALTER TABLE user_notifications
                    ALTER COLUMN status TYPE integer USING status::integer,
                    ALTER COLUMN priority TYPE integer USING priority::integer;
            ");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "user_notifications",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "priority",
                table: "user_notifications",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "channel",
                table: "notification_templates",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "audience_type",
                table: "notification_groups",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "channel_type",
                table: "notification_channels",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "notification_campaigns",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");
        }
    }
}
