using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FileStorage.Migrations
{
    /// <inheritdoc />
    public partial class FinalV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChunkedUploadSessions_StoredFiles_FileId",
                table: "ChunkedUploadSessions");

            migrationBuilder.AlterColumn<Guid>(
                name: "FileId",
                table: "ChunkedUploadSessions",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_ChunkedUploadSessions_StoredFiles_FileId",
                table: "ChunkedUploadSessions",
                column: "FileId",
                principalTable: "StoredFiles",
                principalColumn: "FileId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChunkedUploadSessions_StoredFiles_FileId",
                table: "ChunkedUploadSessions");

            migrationBuilder.AlterColumn<Guid>(
                name: "FileId",
                table: "ChunkedUploadSessions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ChunkedUploadSessions_StoredFiles_FileId",
                table: "ChunkedUploadSessions",
                column: "FileId",
                principalTable: "StoredFiles",
                principalColumn: "FileId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
