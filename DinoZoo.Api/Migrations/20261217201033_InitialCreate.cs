using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DinoZoo.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Especies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Alimentacao = table.Column<int>(type: "int", nullable: false),
                    NivelPerigo = table.Column<int>(type: "int", nullable: false),
                    Habitat = table.Column<int>(type: "int", nullable: false),
                    MinPeso = table.Column<double>(type: "float", nullable: false),
                    MaxPeso = table.Column<double>(type: "float", nullable: false),
                    MinTamanho = table.Column<double>(type: "float", nullable: false),
                    MaxTamanho = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Especies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposRecintos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Terreno = table.Column<int>(type: "int", nullable: false),
                    Clima = table.Column<int>(type: "int", nullable: false),
                    Vegetacao = table.Column<int>(type: "int", nullable: false),
                    QtdMaximoDino = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposRecintos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Zoos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zoos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RecintosZoo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ZooId = table.Column<int>(type: "int", nullable: false),
                    TipoRecintoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecintosZoo", x => x.Id);
                    table.UniqueConstraint("AK_RecintosZoo_Id_ZooId", x => new { x.Id, x.ZooId });
                    table.ForeignKey(
                        name: "FK_RecintosZoo_TiposRecintos_TipoRecintoId",
                        column: x => x.TipoRecintoId,
                        principalTable: "TiposRecintos",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RecintosZoo_Zoos_ZooId",
                        column: x => x.ZooId,
                        principalTable: "Zoos",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Dinossauros",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Sexo = table.Column<int>(type: "int", nullable: false),
                    Tamanho = table.Column<double>(type: "float", nullable: false),
                    Peso = table.Column<double>(type: "float", nullable: false),
                    EspecieId = table.Column<int>(type: "int", nullable: false),
                    ZooId = table.Column<int>(type: "int", nullable: false),
                    RecintoZooId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dinossauros", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dinossauros_Especies_EspecieId",
                        column: x => x.EspecieId,
                        principalTable: "Especies",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Dinossauros_RecintosZoo_RecintoZooId_ZooId",
                        columns: x => new { x.RecintoZooId, x.ZooId },
                        principalTable: "RecintosZoo",
                        principalColumns: new[] { "Id", "ZooId" });
                    table.ForeignKey(
                        name: "FK_Dinossauros_Zoos_ZooId",
                        column: x => x.ZooId,
                        principalTable: "Zoos",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dinossauros_EspecieId",
                table: "Dinossauros",
                column: "EspecieId");

            migrationBuilder.CreateIndex(
                name: "IX_Dinossauros_RecintoZooId_ZooId",
                table: "Dinossauros",
                columns: new[] { "RecintoZooId", "ZooId" });

            migrationBuilder.CreateIndex(
                name: "IX_Dinossauros_ZooId",
                table: "Dinossauros",
                column: "ZooId");

            migrationBuilder.CreateIndex(
                name: "IX_RecintosZoo_TipoRecintoId",
                table: "RecintosZoo",
                column: "TipoRecintoId");

            migrationBuilder.CreateIndex(
                name: "IX_RecintosZoo_ZooId",
                table: "RecintosZoo",
                column: "ZooId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Dinossauros");

            migrationBuilder.DropTable(
                name: "Especies");

            migrationBuilder.DropTable(
                name: "RecintosZoo");

            migrationBuilder.DropTable(
                name: "TiposRecintos");

            migrationBuilder.DropTable(
                name: "Zoos");
        }
    }
}
