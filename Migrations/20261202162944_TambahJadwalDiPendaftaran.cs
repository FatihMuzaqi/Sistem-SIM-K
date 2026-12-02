using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SimKlinik.Migrations
{
    /// <inheritdoc />
    public partial class TambahJadwalDiPendaftaran : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "jadwal_dokter_id",
                table: "pendaftaran",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_pendaftaran_jadwal_dokter_id",
                table: "pendaftaran",
                column: "jadwal_dokter_id");

            migrationBuilder.AddForeignKey(
                name: "FK_pendaftaran_jadwal_dokter_jadwal_dokter_id",
                table: "pendaftaran",
                column: "jadwal_dokter_id",
                principalTable: "jadwal_dokter",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_pendaftaran_jadwal_dokter_jadwal_dokter_id",
                table: "pendaftaran");

            migrationBuilder.DropIndex(
                name: "IX_pendaftaran_jadwal_dokter_id",
                table: "pendaftaran");

            migrationBuilder.DropColumn(
                name: "jadwal_dokter_id",
                table: "pendaftaran");
        }
    }
}
