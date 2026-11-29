using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SimKlinik.Migrations
{
    /// <inheritdoc />
    public partial class InisialisasiAwalSimKlinik : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    deskripsi = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NormalizedName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ConcurrencyStamp = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nama_lengkap = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nomor_induk_karyawan = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    peran = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    apakah_aktif = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    waktu_dibuat = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    waktu_terakhir_masuk = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    UserName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NormalizedUserName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NormalizedEmail = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EmailConfirmed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    PasswordHash = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SecurityStamp = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ConcurrencyStamp = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumber = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumberConfirmed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "diagnosis",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    kode_icd10 = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nama_diagnosis = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    deskripsi = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    apakah_aktif = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_diagnosis", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "kategori_obat",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nama_kategori = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    keterangan = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kategori_obat", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "log_audit",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    pengguna_id = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nama_pengguna = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    aktivitas = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    modul = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    waktu_aktivitas = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    alamat_ip = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    keterangan = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_log_audit", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "pasien",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nomor_rekam_medis = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nik = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nama_pasien = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    jenis_kelamin = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tanggal_lahir = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    tempat_lahir = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    alamat = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nomor_telepon = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    golongan_darah = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nama_kontak_darurat = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nomor_kontak_darurat = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    hubungan_kontak_darurat = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    jenis_penjamin_default = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nomor_kartu_bpjs = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    waktu_daftar = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    apakah_aktif = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    apakah_dihapus = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pasien", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "poli",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    kode_poli = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nama_poli = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    deskripsi = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    apakah_aktif = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_poli", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "satuan_obat",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nama_satuan = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    keterangan = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_satuan_obat", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "supplier",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nama_supplier = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    alamat = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nomor_telepon = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nama_kontak = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    apakah_aktif = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_supplier", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tarif_layanan",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nama_layanan = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    jenis_layanan = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tarif = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    keterangan = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    apakah_aktif = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tarif_layanan", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tindakan",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    kode_tindakan = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nama_tindakan = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tarif = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    deskripsi = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    apakah_aktif = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tindakan", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RoleId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimType = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimValue = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimType = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimValue = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProviderKey = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProviderDisplayName = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RoleId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LoginProvider = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Value = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "kas_harian",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    tanggal_kas = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    kasir_pengguna_id = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    saldo_awal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    total_pemasukan = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    total_pengeluaran = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    saldo_akhir = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    status_kas = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    waktu_buka = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    waktu_tutup = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    catatan = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kas_harian", x => x.id);
                    table.ForeignKey(
                        name: "FK_kas_harian_AspNetUsers_kasir_pengguna_id",
                        column: x => x.kasir_pengguna_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "perawat",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    pengguna_id = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nama_perawat = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nomor_str = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nomor_telepon = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    apakah_aktif = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_perawat", x => x.id);
                    table.ForeignKey(
                        name: "FK_perawat_AspNetUsers_pengguna_id",
                        column: x => x.pengguna_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "dokter",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    pengguna_id = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    poli_id = table.Column<int>(type: "int", nullable: true),
                    nama_dokter = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nomor_sip = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    spesialisasi = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nomor_telepon = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    apakah_aktif = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dokter", x => x.id);
                    table.ForeignKey(
                        name: "FK_dokter_AspNetUsers_pengguna_id",
                        column: x => x.pengguna_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_dokter_poli_poli_id",
                        column: x => x.poli_id,
                        principalTable: "poli",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "obat",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    kode_obat = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nama_obat = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    kategori_obat_id = table.Column<int>(type: "int", nullable: false),
                    satuan_obat_id = table.Column<int>(type: "int", nullable: false),
                    harga_beli = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    harga_jual = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    stok_minimum = table.Column<int>(type: "int", nullable: false),
                    stok_saat_ini = table.Column<int>(type: "int", nullable: false),
                    apakah_aktif = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    apakah_dihapus = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_obat", x => x.id);
                    table.ForeignKey(
                        name: "FK_obat_kategori_obat_kategori_obat_id",
                        column: x => x.kategori_obat_id,
                        principalTable: "kategori_obat",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_obat_satuan_obat_satuan_obat_id",
                        column: x => x.satuan_obat_id,
                        principalTable: "satuan_obat",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "pembelian_obat",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nomor_faktur = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    supplier_id = table.Column<int>(type: "int", nullable: false),
                    tanggal_pembelian = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    total_pembelian = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    status_pembelian = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    catatan = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    waktu_dibuat = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    dibuat_oleh_pengguna_id = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pembelian_obat", x => x.id);
                    table.ForeignKey(
                        name: "FK_pembelian_obat_AspNetUsers_dibuat_oleh_pengguna_id",
                        column: x => x.dibuat_oleh_pengguna_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_pembelian_obat_supplier_supplier_id",
                        column: x => x.supplier_id,
                        principalTable: "supplier",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "jadwal_dokter",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    dokter_id = table.Column<int>(type: "int", nullable: false),
                    hari = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    jam_mulai = table.Column<TimeSpan>(type: "time(6)", nullable: false),
                    jam_selesai = table.Column<TimeSpan>(type: "time(6)", nullable: false),
                    kuota_pasien = table.Column<int>(type: "int", nullable: false),
                    apakah_aktif = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jadwal_dokter", x => x.id);
                    table.ForeignKey(
                        name: "FK_jadwal_dokter_dokter_dokter_id",
                        column: x => x.dokter_id,
                        principalTable: "dokter",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "pendaftaran",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nomor_kunjungan = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    pasien_id = table.Column<long>(type: "bigint", nullable: false),
                    poli_id = table.Column<int>(type: "int", nullable: false),
                    dokter_id = table.Column<int>(type: "int", nullable: false),
                    tanggal_kunjungan = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    jenis_pasien = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nomor_kartu_bpjs = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    keluhan_utama = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    status_pendaftaran = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    waktu_dibuat = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    dibuat_oleh_pengguna_id = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pendaftaran", x => x.id);
                    table.ForeignKey(
                        name: "FK_pendaftaran_AspNetUsers_dibuat_oleh_pengguna_id",
                        column: x => x.dibuat_oleh_pengguna_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_pendaftaran_dokter_dokter_id",
                        column: x => x.dokter_id,
                        principalTable: "dokter",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_pendaftaran_pasien_pasien_id",
                        column: x => x.pasien_id,
                        principalTable: "pasien",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pendaftaran_poli_poli_id",
                        column: x => x.poli_id,
                        principalTable: "poli",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "batch_obat",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    obat_id = table.Column<int>(type: "int", nullable: false),
                    nomor_batch = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nomor_lot = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tanggal_kedaluwarsa = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    jumlah_masuk = table.Column<int>(type: "int", nullable: false),
                    sisa_stok = table.Column<int>(type: "int", nullable: false),
                    waktu_masuk = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_batch_obat", x => x.id);
                    table.ForeignKey(
                        name: "FK_batch_obat_obat_obat_id",
                        column: x => x.obat_id,
                        principalTable: "obat",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "detail_pembelian_obat",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    pembelian_obat_id = table.Column<long>(type: "bigint", nullable: false),
                    obat_id = table.Column<int>(type: "int", nullable: false),
                    nomor_batch = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tanggal_kedaluwarsa = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    jumlah = table.Column<int>(type: "int", nullable: false),
                    harga_beli = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detail_pembelian_obat", x => x.id);
                    table.ForeignKey(
                        name: "FK_detail_pembelian_obat_obat_obat_id",
                        column: x => x.obat_id,
                        principalTable: "obat",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_detail_pembelian_obat_pembelian_obat_pembelian_obat_id",
                        column: x => x.pembelian_obat_id,
                        principalTable: "pembelian_obat",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "antrean",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    pendaftaran_id = table.Column<long>(type: "bigint", nullable: false),
                    poli_id = table.Column<int>(type: "int", nullable: false),
                    tanggal_antrean = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    nomor_antrean = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    urutan = table.Column<int>(type: "int", nullable: false),
                    status_antrean = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    waktu_panggil = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    waktu_selesai = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_antrean", x => x.id);
                    table.ForeignKey(
                        name: "FK_antrean_pendaftaran_pendaftaran_id",
                        column: x => x.pendaftaran_id,
                        principalTable: "pendaftaran",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_antrean_poli_poli_id",
                        column: x => x.poli_id,
                        principalTable: "poli",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "pemeriksaan_awal",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    pendaftaran_id = table.Column<long>(type: "bigint", nullable: false),
                    perawat_id = table.Column<int>(type: "int", nullable: true),
                    tekanan_darah_sistolik = table.Column<int>(type: "int", nullable: true),
                    tekanan_darah_diastolik = table.Column<int>(type: "int", nullable: true),
                    berat_badan = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    tinggi_badan = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    suhu_tubuh = table.Column<decimal>(type: "decimal(4,1)", nullable: true),
                    denyut_nadi = table.Column<int>(type: "int", nullable: true),
                    frekuensi_pernapasan = table.Column<int>(type: "int", nullable: true),
                    keluhan_awal = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    alergi_diketahui = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    catatan_perawat = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    waktu_pemeriksaan = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pemeriksaan_awal", x => x.id);
                    table.ForeignKey(
                        name: "FK_pemeriksaan_awal_pendaftaran_pendaftaran_id",
                        column: x => x.pendaftaran_id,
                        principalTable: "pendaftaran",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_pemeriksaan_awal_perawat_perawat_id",
                        column: x => x.perawat_id,
                        principalTable: "perawat",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "rekam_medis",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    pendaftaran_id = table.Column<long>(type: "bigint", nullable: false),
                    dokter_id = table.Column<int>(type: "int", nullable: false),
                    waktu_pemeriksaan = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    anamnesis = table.Column<string>(type: "text", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    pemeriksaan_fisik = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    catatan_dokter = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    rencana_tindak_lanjut = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    rujukan = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    apakah_final = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    waktu_finalisasi = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    difinalisasi_oleh = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    alasan_koreksi = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    catatan_koreksi = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    waktu_koreksi = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    dikoreksi_oleh = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rekam_medis", x => x.id);
                    table.ForeignKey(
                        name: "FK_rekam_medis_AspNetUsers_difinalisasi_oleh",
                        column: x => x.difinalisasi_oleh,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_rekam_medis_AspNetUsers_dikoreksi_oleh",
                        column: x => x.dikoreksi_oleh,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_rekam_medis_dokter_dokter_id",
                        column: x => x.dokter_id,
                        principalTable: "dokter",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_rekam_medis_pendaftaran_pendaftaran_id",
                        column: x => x.pendaftaran_id,
                        principalTable: "pendaftaran",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tagihan",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nomor_tagihan = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    pendaftaran_id = table.Column<long>(type: "bigint", nullable: false),
                    pasien_id = table.Column<long>(type: "bigint", nullable: false),
                    total_biaya_konsultasi = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    total_biaya_tindakan = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    total_biaya_obat = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    total_biaya_penunjang = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    total_diskon = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    total_akhir = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    status_tagihan = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    jenis_penjamin = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    waktu_dibuat = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    dibuat_oleh_pengguna_id = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tagihan", x => x.id);
                    table.ForeignKey(
                        name: "FK_tagihan_AspNetUsers_dibuat_oleh_pengguna_id",
                        column: x => x.dibuat_oleh_pengguna_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tagihan_pasien_pasien_id",
                        column: x => x.pasien_id,
                        principalTable: "pasien",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tagihan_pendaftaran_pendaftaran_id",
                        column: x => x.pendaftaran_id,
                        principalTable: "pendaftaran",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "mutasi_obat",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    obat_id = table.Column<int>(type: "int", nullable: false),
                    batch_obat_id = table.Column<long>(type: "bigint", nullable: true),
                    jenis_mutasi = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    jumlah = table.Column<int>(type: "int", nullable: false),
                    stok_sebelum = table.Column<int>(type: "int", nullable: false),
                    stok_sesudah = table.Column<int>(type: "int", nullable: false),
                    keterangan = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    waktu_mutasi = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    dilakukan_oleh_pengguna_id = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mutasi_obat", x => x.id);
                    table.ForeignKey(
                        name: "FK_mutasi_obat_AspNetUsers_dilakukan_oleh_pengguna_id",
                        column: x => x.dilakukan_oleh_pengguna_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_mutasi_obat_batch_obat_batch_obat_id",
                        column: x => x.batch_obat_id,
                        principalTable: "batch_obat",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_mutasi_obat_obat_obat_id",
                        column: x => x.obat_id,
                        principalTable: "obat",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "stok_obat",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    obat_id = table.Column<int>(type: "int", nullable: false),
                    batch_obat_id = table.Column<long>(type: "bigint", nullable: true),
                    jumlah_stok = table.Column<int>(type: "int", nullable: false),
                    lokasi_penyimpanan = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    waktu_pembaruan = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_stok_obat", x => x.id);
                    table.ForeignKey(
                        name: "FK_stok_obat_batch_obat_batch_obat_id",
                        column: x => x.batch_obat_id,
                        principalTable: "batch_obat",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_stok_obat_obat_obat_id",
                        column: x => x.obat_id,
                        principalTable: "obat",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "detail_diagnosis",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    rekam_medis_id = table.Column<long>(type: "bigint", nullable: false),
                    diagnosis_id = table.Column<int>(type: "int", nullable: false),
                    jenis_diagnosis = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    catatan = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detail_diagnosis", x => x.id);
                    table.ForeignKey(
                        name: "FK_detail_diagnosis_diagnosis_diagnosis_id",
                        column: x => x.diagnosis_id,
                        principalTable: "diagnosis",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_detail_diagnosis_rekam_medis_rekam_medis_id",
                        column: x => x.rekam_medis_id,
                        principalTable: "rekam_medis",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "resep",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nomor_resep = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    rekam_medis_id = table.Column<long>(type: "bigint", nullable: true),
                    pendaftaran_id = table.Column<long>(type: "bigint", nullable: false),
                    waktu_resep = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    status_resep = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    waktu_penyerahan = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    diserahkan_oleh_pengguna_id = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    catatan_apoteker = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_resep", x => x.id);
                    table.ForeignKey(
                        name: "FK_resep_AspNetUsers_diserahkan_oleh_pengguna_id",
                        column: x => x.diserahkan_oleh_pengguna_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_resep_pendaftaran_pendaftaran_id",
                        column: x => x.pendaftaran_id,
                        principalTable: "pendaftaran",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_resep_rekam_medis_rekam_medis_id",
                        column: x => x.rekam_medis_id,
                        principalTable: "rekam_medis",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tindakan_pasien",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    rekam_medis_id = table.Column<long>(type: "bigint", nullable: false),
                    tindakan_id = table.Column<int>(type: "int", nullable: false),
                    tarif = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    jumlah = table.Column<int>(type: "int", nullable: false),
                    total_tarif = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    catatan = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tindakan_pasien", x => x.id);
                    table.ForeignKey(
                        name: "FK_tindakan_pasien_rekam_medis_rekam_medis_id",
                        column: x => x.rekam_medis_id,
                        principalTable: "rekam_medis",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tindakan_pasien_tindakan_tindakan_id",
                        column: x => x.tindakan_id,
                        principalTable: "tindakan",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "detail_tagihan",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    tagihan_id = table.Column<long>(type: "bigint", nullable: false),
                    jenis_item = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nama_item = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    jumlah = table.Column<int>(type: "int", nullable: false),
                    harga_satuan = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    keterangan = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detail_tagihan", x => x.id);
                    table.ForeignKey(
                        name: "FK_detail_tagihan_tagihan_tagihan_id",
                        column: x => x.tagihan_id,
                        principalTable: "tagihan",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "pembayaran",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nomor_kuitansi = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tagihan_id = table.Column<long>(type: "bigint", nullable: false),
                    waktu_pembayaran = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    metode_pembayaran = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    jumlah_dibayar = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    jumlah_kembalian = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    nomor_referensi = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    diterima_oleh_pengguna_id = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    status_pembayaran = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    alasan_pembatalan = table.Column<string>(type: "text", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    dibatalkan_oleh_pengguna_id = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pembayaran", x => x.id);
                    table.ForeignKey(
                        name: "FK_pembayaran_AspNetUsers_dibatalkan_oleh_pengguna_id",
                        column: x => x.dibatalkan_oleh_pengguna_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_pembayaran_AspNetUsers_diterima_oleh_pengguna_id",
                        column: x => x.diterima_oleh_pengguna_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_pembayaran_tagihan_tagihan_id",
                        column: x => x.tagihan_id,
                        principalTable: "tagihan",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "detail_resep",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    resep_id = table.Column<long>(type: "bigint", nullable: false),
                    obat_id = table.Column<int>(type: "int", nullable: false),
                    batch_obat_id = table.Column<long>(type: "bigint", nullable: true),
                    jumlah = table.Column<int>(type: "int", nullable: false),
                    harga_satuan = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    aturan_pakai = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    keterangan = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detail_resep", x => x.id);
                    table.ForeignKey(
                        name: "FK_detail_resep_batch_obat_batch_obat_id",
                        column: x => x.batch_obat_id,
                        principalTable: "batch_obat",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_detail_resep_obat_obat_id",
                        column: x => x.obat_id,
                        principalTable: "obat",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_detail_resep_resep_resep_id",
                        column: x => x.resep_id,
                        principalTable: "resep",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_antrean_pendaftaran_id",
                table: "antrean",
                column: "pendaftaran_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_antrean_poli_id",
                table: "antrean",
                column: "poli_id");

            migrationBuilder.CreateIndex(
                name: "IX_antrean_tanggal_antrean_poli_id_nomor_antrean",
                table: "antrean",
                columns: new[] { "tanggal_antrean", "poli_id", "nomor_antrean" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_batch_obat_obat_id",
                table: "batch_obat",
                column: "obat_id");

            migrationBuilder.CreateIndex(
                name: "IX_detail_diagnosis_diagnosis_id",
                table: "detail_diagnosis",
                column: "diagnosis_id");

            migrationBuilder.CreateIndex(
                name: "IX_detail_diagnosis_rekam_medis_id",
                table: "detail_diagnosis",
                column: "rekam_medis_id");

            migrationBuilder.CreateIndex(
                name: "IX_detail_pembelian_obat_obat_id",
                table: "detail_pembelian_obat",
                column: "obat_id");

            migrationBuilder.CreateIndex(
                name: "IX_detail_pembelian_obat_pembelian_obat_id",
                table: "detail_pembelian_obat",
                column: "pembelian_obat_id");

            migrationBuilder.CreateIndex(
                name: "IX_detail_resep_batch_obat_id",
                table: "detail_resep",
                column: "batch_obat_id");

            migrationBuilder.CreateIndex(
                name: "IX_detail_resep_obat_id",
                table: "detail_resep",
                column: "obat_id");

            migrationBuilder.CreateIndex(
                name: "IX_detail_resep_resep_id",
                table: "detail_resep",
                column: "resep_id");

            migrationBuilder.CreateIndex(
                name: "IX_detail_tagihan_tagihan_id",
                table: "detail_tagihan",
                column: "tagihan_id");

            migrationBuilder.CreateIndex(
                name: "IX_dokter_pengguna_id",
                table: "dokter",
                column: "pengguna_id");

            migrationBuilder.CreateIndex(
                name: "IX_dokter_poli_id",
                table: "dokter",
                column: "poli_id");

            migrationBuilder.CreateIndex(
                name: "IX_jadwal_dokter_dokter_id",
                table: "jadwal_dokter",
                column: "dokter_id");

            migrationBuilder.CreateIndex(
                name: "IX_kas_harian_kasir_pengguna_id",
                table: "kas_harian",
                column: "kasir_pengguna_id");

            migrationBuilder.CreateIndex(
                name: "IX_mutasi_obat_batch_obat_id",
                table: "mutasi_obat",
                column: "batch_obat_id");

            migrationBuilder.CreateIndex(
                name: "IX_mutasi_obat_dilakukan_oleh_pengguna_id",
                table: "mutasi_obat",
                column: "dilakukan_oleh_pengguna_id");

            migrationBuilder.CreateIndex(
                name: "IX_mutasi_obat_obat_id",
                table: "mutasi_obat",
                column: "obat_id");

            migrationBuilder.CreateIndex(
                name: "IX_obat_kategori_obat_id",
                table: "obat",
                column: "kategori_obat_id");

            migrationBuilder.CreateIndex(
                name: "IX_obat_kode_obat",
                table: "obat",
                column: "kode_obat",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_obat_satuan_obat_id",
                table: "obat",
                column: "satuan_obat_id");

            migrationBuilder.CreateIndex(
                name: "IX_pasien_nik",
                table: "pasien",
                column: "nik");

            migrationBuilder.CreateIndex(
                name: "IX_pasien_nomor_rekam_medis",
                table: "pasien",
                column: "nomor_rekam_medis",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pembayaran_dibatalkan_oleh_pengguna_id",
                table: "pembayaran",
                column: "dibatalkan_oleh_pengguna_id");

            migrationBuilder.CreateIndex(
                name: "IX_pembayaran_diterima_oleh_pengguna_id",
                table: "pembayaran",
                column: "diterima_oleh_pengguna_id");

            migrationBuilder.CreateIndex(
                name: "IX_pembayaran_nomor_kuitansi",
                table: "pembayaran",
                column: "nomor_kuitansi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pembayaran_tagihan_id",
                table: "pembayaran",
                column: "tagihan_id");

            migrationBuilder.CreateIndex(
                name: "IX_pembelian_obat_dibuat_oleh_pengguna_id",
                table: "pembelian_obat",
                column: "dibuat_oleh_pengguna_id");

            migrationBuilder.CreateIndex(
                name: "IX_pembelian_obat_supplier_id",
                table: "pembelian_obat",
                column: "supplier_id");

            migrationBuilder.CreateIndex(
                name: "IX_pemeriksaan_awal_pendaftaran_id",
                table: "pemeriksaan_awal",
                column: "pendaftaran_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pemeriksaan_awal_perawat_id",
                table: "pemeriksaan_awal",
                column: "perawat_id");

            migrationBuilder.CreateIndex(
                name: "IX_pendaftaran_dibuat_oleh_pengguna_id",
                table: "pendaftaran",
                column: "dibuat_oleh_pengguna_id");

            migrationBuilder.CreateIndex(
                name: "IX_pendaftaran_dokter_id",
                table: "pendaftaran",
                column: "dokter_id");

            migrationBuilder.CreateIndex(
                name: "IX_pendaftaran_nomor_kunjungan",
                table: "pendaftaran",
                column: "nomor_kunjungan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pendaftaran_pasien_id",
                table: "pendaftaran",
                column: "pasien_id");

            migrationBuilder.CreateIndex(
                name: "IX_pendaftaran_poli_id",
                table: "pendaftaran",
                column: "poli_id");

            migrationBuilder.CreateIndex(
                name: "IX_pendaftaran_tanggal_kunjungan",
                table: "pendaftaran",
                column: "tanggal_kunjungan");

            migrationBuilder.CreateIndex(
                name: "IX_perawat_pengguna_id",
                table: "perawat",
                column: "pengguna_id");

            migrationBuilder.CreateIndex(
                name: "IX_poli_kode_poli",
                table: "poli",
                column: "kode_poli",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_rekam_medis_difinalisasi_oleh",
                table: "rekam_medis",
                column: "difinalisasi_oleh");

            migrationBuilder.CreateIndex(
                name: "IX_rekam_medis_dikoreksi_oleh",
                table: "rekam_medis",
                column: "dikoreksi_oleh");

            migrationBuilder.CreateIndex(
                name: "IX_rekam_medis_dokter_id",
                table: "rekam_medis",
                column: "dokter_id");

            migrationBuilder.CreateIndex(
                name: "IX_rekam_medis_pendaftaran_id",
                table: "rekam_medis",
                column: "pendaftaran_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_resep_diserahkan_oleh_pengguna_id",
                table: "resep",
                column: "diserahkan_oleh_pengguna_id");

            migrationBuilder.CreateIndex(
                name: "IX_resep_nomor_resep",
                table: "resep",
                column: "nomor_resep",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_resep_pendaftaran_id",
                table: "resep",
                column: "pendaftaran_id");

            migrationBuilder.CreateIndex(
                name: "IX_resep_rekam_medis_id",
                table: "resep",
                column: "rekam_medis_id");

            migrationBuilder.CreateIndex(
                name: "IX_stok_obat_batch_obat_id",
                table: "stok_obat",
                column: "batch_obat_id");

            migrationBuilder.CreateIndex(
                name: "IX_stok_obat_obat_id",
                table: "stok_obat",
                column: "obat_id");

            migrationBuilder.CreateIndex(
                name: "IX_tagihan_dibuat_oleh_pengguna_id",
                table: "tagihan",
                column: "dibuat_oleh_pengguna_id");

            migrationBuilder.CreateIndex(
                name: "IX_tagihan_nomor_tagihan",
                table: "tagihan",
                column: "nomor_tagihan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tagihan_pasien_id",
                table: "tagihan",
                column: "pasien_id");

            migrationBuilder.CreateIndex(
                name: "IX_tagihan_pendaftaran_id",
                table: "tagihan",
                column: "pendaftaran_id");

            migrationBuilder.CreateIndex(
                name: "IX_tindakan_pasien_rekam_medis_id",
                table: "tindakan_pasien",
                column: "rekam_medis_id");

            migrationBuilder.CreateIndex(
                name: "IX_tindakan_pasien_tindakan_id",
                table: "tindakan_pasien",
                column: "tindakan_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "antrean");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "detail_diagnosis");

            migrationBuilder.DropTable(
                name: "detail_pembelian_obat");

            migrationBuilder.DropTable(
                name: "detail_resep");

            migrationBuilder.DropTable(
                name: "detail_tagihan");

            migrationBuilder.DropTable(
                name: "jadwal_dokter");

            migrationBuilder.DropTable(
                name: "kas_harian");

            migrationBuilder.DropTable(
                name: "log_audit");

            migrationBuilder.DropTable(
                name: "mutasi_obat");

            migrationBuilder.DropTable(
                name: "pembayaran");

            migrationBuilder.DropTable(
                name: "pemeriksaan_awal");

            migrationBuilder.DropTable(
                name: "stok_obat");

            migrationBuilder.DropTable(
                name: "tarif_layanan");

            migrationBuilder.DropTable(
                name: "tindakan_pasien");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "diagnosis");

            migrationBuilder.DropTable(
                name: "pembelian_obat");

            migrationBuilder.DropTable(
                name: "resep");

            migrationBuilder.DropTable(
                name: "tagihan");

            migrationBuilder.DropTable(
                name: "perawat");

            migrationBuilder.DropTable(
                name: "batch_obat");

            migrationBuilder.DropTable(
                name: "tindakan");

            migrationBuilder.DropTable(
                name: "supplier");

            migrationBuilder.DropTable(
                name: "rekam_medis");

            migrationBuilder.DropTable(
                name: "obat");

            migrationBuilder.DropTable(
                name: "pendaftaran");

            migrationBuilder.DropTable(
                name: "kategori_obat");

            migrationBuilder.DropTable(
                name: "satuan_obat");

            migrationBuilder.DropTable(
                name: "dokter");

            migrationBuilder.DropTable(
                name: "pasien");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "poli");
        }
    }
}
