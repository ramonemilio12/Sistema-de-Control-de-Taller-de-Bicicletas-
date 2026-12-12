using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TallerBicicletas.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PERSONAS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Direccion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PERSONAS", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CLIENTES",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CLIENTES", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CLIENTES_PERSONAS_Id",
                        column: x => x.Id,
                        principalTable: "PERSONAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TECNICOS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Especialidad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TECNICOS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TECNICOS_PERSONAS_Id",
                        column: x => x.Id,
                        principalTable: "PERSONAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BICICLETAS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Marca = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Modelo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Color = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    NumeroSerie = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FechaIngreso = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClienteId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BICICLETAS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BICICLETAS_CLIENTES_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "CLIENTES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "REPARACIONES",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroOrden = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    BicicletaId = table.Column<int>(type: "int", nullable: false),
                    TecnicoId = table.Column<int>(type: "int", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FechaRecepcion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaEntrega = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ManoDeObra = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CostoPiezas = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_REPARACIONES", x => x.Id);
                    table.ForeignKey(
                        name: "FK_REPARACIONES_BICICLETAS_BicicletaId",
                        column: x => x.BicicletaId,
                        principalTable: "BICICLETAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_REPARACIONES_TECNICOS_TecnicoId",
                        column: x => x.TecnicoId,
                        principalTable: "TECNICOS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DIAGNOSTICOS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReparacionId = table.Column<int>(type: "int", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Recomendaciones = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CostoEstimado = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    FechaDiagnostico = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DIAGNOSTICOS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DIAGNOSTICOS_REPARACIONES_ReparacionId",
                        column: x => x.ReparacionId,
                        principalTable: "REPARACIONES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "REPARACIONES_CORRECTIVAS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    EsGarantia = table.Column<bool>(type: "bit", nullable: false),
                    Severidad = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_REPARACIONES_CORRECTIVAS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_REPARACIONES_CORRECTIVAS_REPARACIONES_Id",
                        column: x => x.Id,
                        principalTable: "REPARACIONES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "REPARACIONES_PREVENTIVAS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    RevisionCompleta = table.Column<bool>(type: "bit", nullable: false),
                    ProximoMantenimiento = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_REPARACIONES_PREVENTIVAS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_REPARACIONES_PREVENTIVAS_REPARACIONES_Id",
                        column: x => x.Id,
                        principalTable: "REPARACIONES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BICICLETAS_ClienteId",
                table: "BICICLETAS",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_BICICLETAS_NumeroSerie",
                table: "BICICLETAS",
                column: "NumeroSerie",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DIAGNOSTICOS_ReparacionId",
                table: "DIAGNOSTICOS",
                column: "ReparacionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_REPARACIONES_BicicletaId",
                table: "REPARACIONES",
                column: "BicicletaId");

            migrationBuilder.CreateIndex(
                name: "IX_REPARACIONES_NumeroOrden",
                table: "REPARACIONES",
                column: "NumeroOrden",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_REPARACIONES_TecnicoId",
                table: "REPARACIONES",
                column: "TecnicoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DIAGNOSTICOS");

            migrationBuilder.DropTable(
                name: "REPARACIONES_CORRECTIVAS");

            migrationBuilder.DropTable(
                name: "REPARACIONES_PREVENTIVAS");

            migrationBuilder.DropTable(
                name: "REPARACIONES");

            migrationBuilder.DropTable(
                name: "BICICLETAS");

            migrationBuilder.DropTable(
                name: "TECNICOS");

            migrationBuilder.DropTable(
                name: "CLIENTES");

            migrationBuilder.DropTable(
                name: "PERSONAS");
        }
    }
}
