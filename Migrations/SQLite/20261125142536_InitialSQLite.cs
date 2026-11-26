using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketSale.Migrations.SQLite
{
    /// <inheritdoc />
    public partial class InitialSQLite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Correo = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Rol = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Activo = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                    table.CheckConstraint("CK_Clientes_Rol", "[Rol] IN ('Administrador', 'Cliente')");
                });

            migrationBuilder.CreateTable(
                name: "Eventos",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Lugar = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Fecha = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Categoria = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Activo = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Eventos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposTicket",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    EventoId = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    StockInicial = table.Column<int>(type: "INTEGER", nullable: false),
                    StockDisponible = table.Column<int>(type: "INTEGER", nullable: false),
                    Activo = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposTicket", x => x.Id);
                    table.CheckConstraint("CK_TiposTicket_Precio", "[Precio] >= 0");
                    table.CheckConstraint("CK_TiposTicket_StockDisponible", "[StockDisponible] >= 0");
                    table.CheckConstraint("CK_TiposTicket_StockInicial", "[StockInicial] >= 0");
                    table.ForeignKey(
                        name: "FK_TiposTicket_Eventos_EventoId",
                        column: x => x.EventoId,
                        principalTable: "Eventos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Ventas",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    ClienteId = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    TipoTicketId = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    EventoNombre = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    TipoTicketNombre = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Cantidad = table.Column<int>(type: "INTEGER", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    Estado = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Fecha = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ventas", x => x.Id);
                    table.CheckConstraint("CK_Ventas_Cantidad", "[Cantidad] > 0");
                    table.CheckConstraint("CK_Ventas_Estado", "[Estado] IN ('Pagado', 'Cancelada')");
                    table.ForeignKey(
                        name: "FK_Ventas_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ventas_TiposTicket_TipoTicketId",
                        column: x => x.TipoTicketId,
                        principalTable: "TiposTicket",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TicketsEmitidos",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    VentaId = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    ClienteId = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    EventoNombre = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    TipoTicketNombre = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Codigo = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Estado = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TicketsEmitidos", x => x.Id);
                    table.CheckConstraint("CK_TicketsEmitidos_Estado", "[Estado] IN ('Valido', 'Anulado')");
                    table.ForeignKey(
                        name: "FK_TicketsEmitidos_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TicketsEmitidos_Ventas_VentaId",
                        column: x => x.VentaId,
                        principalTable: "Ventas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Correo",
                table: "Clientes",
                column: "Correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Eventos_Activo_Fecha",
                table: "Eventos",
                columns: new[] { "Activo", "Fecha" });

            migrationBuilder.CreateIndex(
                name: "IX_TicketsEmitidos_ClienteId",
                table: "TicketsEmitidos",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_TicketsEmitidos_Codigo",
                table: "TicketsEmitidos",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TicketsEmitidos_VentaId",
                table: "TicketsEmitidos",
                column: "VentaId");

            migrationBuilder.CreateIndex(
                name: "IX_TiposTicket_EventoId",
                table: "TiposTicket",
                column: "EventoId");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_ClienteId_Fecha",
                table: "Ventas",
                columns: new[] { "ClienteId", "Fecha" });

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_TipoTicketId",
                table: "Ventas",
                column: "TipoTicketId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TicketsEmitidos");

            migrationBuilder.DropTable(
                name: "Ventas");

            migrationBuilder.DropTable(
                name: "Clientes");

            migrationBuilder.DropTable(
                name: "TiposTicket");

            migrationBuilder.DropTable(
                name: "Eventos");
        }
    }
}
