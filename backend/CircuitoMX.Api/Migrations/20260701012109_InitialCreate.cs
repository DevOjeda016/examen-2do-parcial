using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CircuitoMX.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Audio" },
                    { 2, "Cómputo" },
                    { 3, "Gaming" },
                    { 4, "Wearables" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Description", "ImageUrl", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 1, "Audífonos inalámbricos con cancelación de ruido activa y 30 horas de batería.", "https://picsum.photos/seed/circuitomx-1/600/400", "Audífonos Inalámbricos NovaBeat X2", 899.00m },
                    { 2, 1, "Bocina Bluetooth resistente al agua (IPX6) con 12 horas de batería.", "https://picsum.photos/seed/circuitomx-2/600/400", "Bocina Portátil PulseWave Mini", 549.00m },
                    { 3, 1, "Micrófono de condensador USB con soporte antivibración incluido.", "https://picsum.photos/seed/circuitomx-3/600/400", "Micrófono USB StreamCast Pro", 1299.00m },
                    { 4, 1, "Audífonos con sonido envolvente 7.1 y micrófono retráctil.", "https://picsum.photos/seed/circuitomx-4/600/400", "Audífonos Gamer SonicPulse GX", 749.00m },
                    { 5, 2, "Mouse ergonómico de 2.4GHz con sensor óptico de 1600 DPI.", "https://picsum.photos/seed/circuitomx-5/600/400", "Mouse Inalámbrico OrbitLite M1", 399.00m },
                    { 6, 2, "Teclado mecánico tamaño TKL con switches rojos e iluminación RGB.", "https://picsum.photos/seed/circuitomx-6/600/400", "Teclado Mecánico KeyForge TKL", 1099.00m },
                    { 7, 2, "Hub USB-C con HDMI, lector de tarjetas y 3 puertos USB 3.0.", "https://picsum.photos/seed/circuitomx-7/600/400", "Hub USB-C ConnectAll 7-en-1", 649.00m },
                    { 8, 2, "Base enfriadora para laptop con dos ventiladores silenciosos.", "https://picsum.photos/seed/circuitomx-8/600/400", "Base Enfriadora CoolBase Slim", 499.00m },
                    { 9, 3, "Control inalámbrico compatible con PC y consolas, doble vibración.", "https://picsum.photos/seed/circuitomx-9/600/400", "Control Inalámbrico GameGrip Pro", 899.00m },
                    { 10, 3, "Mousepad extendido con iluminación RGB perimetral.", "https://picsum.photos/seed/circuitomx-10/600/400", "Mousepad XL ArenaGlow RGB", 349.00m },
                    { 11, 3, "Soporte de escritorio con base antideslizante y puerto USB.", "https://picsum.photos/seed/circuitomx-11/600/400", "Soporte para Audífonos StandUp Neo", 249.00m },
                    { 12, 3, "Volante con force feedback y pedales para juegos de carreras.", "https://picsum.photos/seed/circuitomx-12/600/400", "Volante para Carreras TurboWheel Lite", 1899.00m },
                    { 13, 4, "Banda inteligente con monitor de ritmo cardiaco y notificaciones.", "https://picsum.photos/seed/circuitomx-13/600/400", "Smartband FitPulse Band 2", 699.00m },
                    { 14, 4, "Smartwatch con GPS, resistencia al agua y 7 días de batería.", "https://picsum.photos/seed/circuitomx-14/600/400", "Reloj Inteligente ChronoFit Active", 1599.00m },
                    { 15, 4, "Audífonos de conducción ósea para correr, no bloquean el oído.", "https://picsum.photos/seed/circuitomx-15/600/400", "Audífonos de Hueso BoneSound Run", 999.00m },
                    { 16, 4, "Anillo inteligente con seguimiento de sueño y actividad.", "https://picsum.photos/seed/circuitomx-16/600/400", "Anillo Inteligente PulseRing Mini", 2199.00m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
