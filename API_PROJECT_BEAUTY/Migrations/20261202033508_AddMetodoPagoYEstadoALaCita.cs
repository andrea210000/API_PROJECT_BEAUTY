using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API_PROJECT_BEAUTY.Migrations
{
    /// <inheritdoc />
    public partial class AddMetodoPagoYEstadoALaCita : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "categoria_producto",
                columns: table => new
                {
                    ID_CATEGORIA_PRODUCTO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NOMBRE_CATEGORIA = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ID_CATEGORIA_PRODUCTO);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "categoria_servicio",
                columns: table => new
                {
                    ID_CATEGORIA_SERVICIO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NOMBRE_CATEGORIA = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ID_CATEGORIA_SERVICIO);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "estado",
                columns: table => new
                {
                    ID_ESTADO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NOMBRE = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ID_ESTADO);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "metodo_pago",
                columns: table => new
                {
                    ID_METODO_PAGO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NOMBRE_METODO = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ID_METODO_PAGO);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "rol",
                columns: table => new
                {
                    ID_ROL = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NOMBRE = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ID_ROL);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "tipo_identificacion",
                columns: table => new
                {
                    ID_TIPO_IDENTIFICACION = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NOMBRE = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ID_TIPO_IDENTIFICACION);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "producto",
                columns: table => new
                {
                    ID_PRODUCTO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ID_CATEGORIA_PRODUCTO = table.Column<int>(type: "int", nullable: false),
                    NOMBRE = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DESCRIPCION = table.Column<string>(type: "text", nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PRECIO = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    STOCK = table.Column<int>(type: "int", nullable: false),
                    MEDIDA = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Estado = table.Column<string>(type: "longtext", nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ID_PRODUCTO);
                    table.ForeignKey(
                        name: "producto_ibfk_1",
                        column: x => x.ID_CATEGORIA_PRODUCTO,
                        principalTable: "categoria_producto",
                        principalColumn: "ID_CATEGORIA_PRODUCTO");
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "servicio",
                columns: table => new
                {
                    ID_SERVICIOS = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NOMBRE = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DESCRIPCION = table.Column<string>(type: "varchar(225)", maxLength: 225, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    COSTO = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    INSUMOS = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    DURACION_MINUTOS = table.Column<int>(type: "int", nullable: false),
                    ID_ESTADO = table.Column<int>(type: "int", nullable: false),
                    ID_CATEGORIA_SERVICIO = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ID_SERVICIOS);
                    table.ForeignKey(
                        name: "FK_SERVICIO_CATEGORIA",
                        column: x => x.ID_CATEGORIA_SERVICIO,
                        principalTable: "categoria_servicio",
                        principalColumn: "ID_CATEGORIA_SERVICIO");
                    table.ForeignKey(
                        name: "FK_SERVICIO_ESTADO",
                        column: x => x.ID_ESTADO,
                        principalTable: "estado",
                        principalColumn: "ID_ESTADO");
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "cliente",
                columns: table => new
                {
                    ID_CLIENTE = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NOMBRES = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    APELLIDOS = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CORREO = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TELEFONO = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ID_TIPO_IDENTIFICACION = table.Column<int>(type: "int", nullable: false),
                    NUMERO_IDENTIFICACION = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ID_CLIENTE);
                    table.ForeignKey(
                        name: "FK_CLIENTE_TIPO_IDENTIFICACION",
                        column: x => x.ID_TIPO_IDENTIFICACION,
                        principalTable: "tipo_identificacion",
                        principalColumn: "ID_TIPO_IDENTIFICACION");
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "usuario",
                columns: table => new
                {
                    ID_USUARIO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ID_CLIENTE = table.Column<int>(type: "int", nullable: true),
                    NOMBRE = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CONTRASENA = table.Column<string>(type: "varchar(225)", maxLength: 225, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ID_ESTADO = table.Column<int>(type: "int", nullable: false),
                    FECHA_REGISTRO = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ID_ROL = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ID_USUARIO);
                    table.ForeignKey(
                        name: "FK_USUARIO_CLIENTE",
                        column: x => x.ID_CLIENTE,
                        principalTable: "cliente",
                        principalColumn: "ID_CLIENTE");
                    table.ForeignKey(
                        name: "FK_USUARIO_ESTADO",
                        column: x => x.ID_ESTADO,
                        principalTable: "estado",
                        principalColumn: "ID_ESTADO");
                    table.ForeignKey(
                        name: "FK_USUARIO_ROL",
                        column: x => x.ID_ROL,
                        principalTable: "rol",
                        principalColumn: "ID_ROL");
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "venta",
                columns: table => new
                {
                    ID_VENTA = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ID_CLIENTE = table.Column<int>(type: "int", nullable: false),
                    FECHA = table.Column<DateTime>(type: "datetime", nullable: false),
                    TOTAL = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ID_VENTA);
                    table.ForeignKey(
                        name: "venta_ibfk_1",
                        column: x => x.ID_CLIENTE,
                        principalTable: "cliente",
                        principalColumn: "ID_CLIENTE");
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "cita",
                columns: table => new
                {
                    ID_CITA = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ID_CLIENTE = table.Column<int>(type: "int", nullable: false),
                    ID_USUARIO = table.Column<int>(type: "int", nullable: false),
                    ID_ESTADO = table.Column<int>(type: "int", nullable: false),
                    FECHA_HORA = table.Column<DateTime>(type: "datetime", nullable: false),
                    NOTAS = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IdMetodoPago = table.Column<int>(type: "int", nullable: true),
                    IdMetodoPagoNavigationIdMetodoPago = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ID_CITA);
                    table.ForeignKey(
                        name: "FK_CITA_CLIENTE",
                        column: x => x.ID_CLIENTE,
                        principalTable: "cliente",
                        principalColumn: "ID_CLIENTE");
                    table.ForeignKey(
                        name: "FK_CITA_ESTADO",
                        column: x => x.ID_ESTADO,
                        principalTable: "estado",
                        principalColumn: "ID_ESTADO");
                    table.ForeignKey(
                        name: "FK_CITA_USUARIO",
                        column: x => x.ID_USUARIO,
                        principalTable: "usuario",
                        principalColumn: "ID_USUARIO");
                    table.ForeignKey(
                        name: "FK_cita_metodo_pago_IdMetodoPagoNavigationIdMetodoPago",
                        column: x => x.IdMetodoPagoNavigationIdMetodoPago,
                        principalTable: "metodo_pago",
                        principalColumn: "ID_METODO_PAGO",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "usuario_token",
                columns: table => new
                {
                    ID_TOKEN_USUARIO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ID_USUARIO = table.Column<int>(type: "int", nullable: false),
                    TOKEN = table.Column<string>(type: "longtext", nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FECHA_EXPIRACION = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    ESTADO = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuario_token", x => x.ID_TOKEN_USUARIO);
                    table.ForeignKey(
                        name: "FK_usuario_token_usuario_ID_USUARIO",
                        column: x => x.ID_USUARIO,
                        principalTable: "usuario",
                        principalColumn: "ID_USUARIO",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "detalle_venta",
                columns: table => new
                {
                    ID_DETALLE_VENTA = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ID_VENTA = table.Column<int>(type: "int", nullable: false),
                    ID_PRODUCTO = table.Column<int>(type: "int", nullable: false),
                    CANTIDAD = table.Column<int>(type: "int", nullable: false),
                    PRECIO_UNITARIO = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    SUBTOTAL = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ID_DETALLE_VENTA);
                    table.ForeignKey(
                        name: "detalle_venta_ibfk_1",
                        column: x => x.ID_VENTA,
                        principalTable: "venta",
                        principalColumn: "ID_VENTA");
                    table.ForeignKey(
                        name: "detalle_venta_ibfk_2",
                        column: x => x.ID_PRODUCTO,
                        principalTable: "producto",
                        principalColumn: "ID_PRODUCTO");
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "pago_venta",
                columns: table => new
                {
                    ID_PAGO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ID_VENTA = table.Column<int>(type: "int", nullable: false),
                    MONTO = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    ID_METODO_PAGO = table.Column<int>(type: "int", nullable: false),
                    FECHA_PAGO = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ID_PAGO);
                    table.ForeignKey(
                        name: "pago_venta_ibfk_1",
                        column: x => x.ID_VENTA,
                        principalTable: "venta",
                        principalColumn: "ID_VENTA");
                    table.ForeignKey(
                        name: "pago_venta_ibfk_2",
                        column: x => x.ID_METODO_PAGO,
                        principalTable: "metodo_pago",
                        principalColumn: "ID_METODO_PAGO");
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "cita_servicio",
                columns: table => new
                {
                    ID_CITA_SERVICIO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ID_CITA = table.Column<int>(type: "int", nullable: false),
                    ID_SERVICIO = table.Column<int>(type: "int", nullable: false),
                    PRECIO_APLICADO = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ID_CITA_SERVICIO);
                    table.ForeignKey(
                        name: "FK_CS_CITA",
                        column: x => x.ID_CITA,
                        principalTable: "cita",
                        principalColumn: "ID_CITA");
                    table.ForeignKey(
                        name: "FK_CS_SERVICIO",
                        column: x => x.ID_SERVICIO,
                        principalTable: "servicio",
                        principalColumn: "ID_SERVICIOS");
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "pago",
                columns: table => new
                {
                    ID_PAGO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ID_CITA = table.Column<int>(type: "int", nullable: false),
                    ID_METODO_PAGO = table.Column<int>(type: "int", nullable: false),
                    MONTO_TOTAL = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    FECHA_PAGO = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ID_ESTADO = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ID_PAGO);
                    table.ForeignKey(
                        name: "FK_PAGO_CITA",
                        column: x => x.ID_CITA,
                        principalTable: "cita",
                        principalColumn: "ID_CITA");
                    table.ForeignKey(
                        name: "FK_PAGO_ESTADO",
                        column: x => x.ID_ESTADO,
                        principalTable: "estado",
                        principalColumn: "ID_ESTADO");
                    table.ForeignKey(
                        name: "FK_PAGO_METODO",
                        column: x => x.ID_METODO_PAGO,
                        principalTable: "metodo_pago",
                        principalColumn: "ID_METODO_PAGO");
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateIndex(
                name: "NOMBRE_CATEGORIA",
                table: "categoria_producto",
                column: "NOMBRE_CATEGORIA",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "NOMBRE_CATEGORIA1",
                table: "categoria_servicio",
                column: "NOMBRE_CATEGORIA",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "FK_CITA_CLIENTE",
                table: "cita",
                column: "ID_CLIENTE");

            migrationBuilder.CreateIndex(
                name: "FK_CITA_ESTADO",
                table: "cita",
                column: "ID_ESTADO");

            migrationBuilder.CreateIndex(
                name: "FK_CITA_USUARIO",
                table: "cita",
                column: "ID_USUARIO");

            migrationBuilder.CreateIndex(
                name: "IX_cita_IdMetodoPagoNavigationIdMetodoPago",
                table: "cita",
                column: "IdMetodoPagoNavigationIdMetodoPago");

            migrationBuilder.CreateIndex(
                name: "FK_CS_CITA",
                table: "cita_servicio",
                column: "ID_CITA");

            migrationBuilder.CreateIndex(
                name: "FK_CS_SERVICIO",
                table: "cita_servicio",
                column: "ID_SERVICIO");

            migrationBuilder.CreateIndex(
                name: "CORREO",
                table: "cliente",
                column: "CORREO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "FK_CLIENTE_TIPO_IDENTIFICACION",
                table: "cliente",
                column: "ID_TIPO_IDENTIFICACION");

            migrationBuilder.CreateIndex(
                name: "ID_PRODUCTO",
                table: "detalle_venta",
                column: "ID_PRODUCTO");

            migrationBuilder.CreateIndex(
                name: "ID_VENTA",
                table: "detalle_venta",
                column: "ID_VENTA");

            migrationBuilder.CreateIndex(
                name: "NOMBRE",
                table: "estado",
                column: "NOMBRE",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "FK_PAGO_CITA",
                table: "pago",
                column: "ID_CITA");

            migrationBuilder.CreateIndex(
                name: "FK_PAGO_ESTADO",
                table: "pago",
                column: "ID_ESTADO");

            migrationBuilder.CreateIndex(
                name: "FK_PAGO_METODO",
                table: "pago",
                column: "ID_METODO_PAGO");

            migrationBuilder.CreateIndex(
                name: "ID_METODO_PAGO",
                table: "pago_venta",
                column: "ID_METODO_PAGO");

            migrationBuilder.CreateIndex(
                name: "ID_VENTA1",
                table: "pago_venta",
                column: "ID_VENTA",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ID_CATEGORIA_PRODUCTO",
                table: "producto",
                column: "ID_CATEGORIA_PRODUCTO");

            migrationBuilder.CreateIndex(
                name: "NOMBRE1",
                table: "rol",
                column: "NOMBRE",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "FK_SERVICIO_CATEGORIA",
                table: "servicio",
                column: "ID_CATEGORIA_SERVICIO");

            migrationBuilder.CreateIndex(
                name: "FK_SERVICIO_ESTADO",
                table: "servicio",
                column: "ID_ESTADO");

            migrationBuilder.CreateIndex(
                name: "NOMBRE2",
                table: "servicio",
                column: "NOMBRE",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "NOMBRE3",
                table: "tipo_identificacion",
                column: "NOMBRE",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "FK_USUARIO_ESTADO",
                table: "usuario",
                column: "ID_ESTADO");

            migrationBuilder.CreateIndex(
                name: "FK_USUARIO_ROL",
                table: "usuario",
                column: "ID_ROL");

            migrationBuilder.CreateIndex(
                name: "NOMBRE4",
                table: "usuario",
                column: "NOMBRE",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UNQ_CLIENTE",
                table: "usuario",
                column: "ID_CLIENTE",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_usuario_token_ID_USUARIO",
                table: "usuario_token",
                column: "ID_USUARIO");

            migrationBuilder.CreateIndex(
                name: "ID_CLIENTE",
                table: "venta",
                column: "ID_CLIENTE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cita_servicio");

            migrationBuilder.DropTable(
                name: "detalle_venta");

            migrationBuilder.DropTable(
                name: "pago");

            migrationBuilder.DropTable(
                name: "pago_venta");

            migrationBuilder.DropTable(
                name: "usuario_token");

            migrationBuilder.DropTable(
                name: "servicio");

            migrationBuilder.DropTable(
                name: "producto");

            migrationBuilder.DropTable(
                name: "cita");

            migrationBuilder.DropTable(
                name: "venta");

            migrationBuilder.DropTable(
                name: "categoria_servicio");

            migrationBuilder.DropTable(
                name: "categoria_producto");

            migrationBuilder.DropTable(
                name: "usuario");

            migrationBuilder.DropTable(
                name: "metodo_pago");

            migrationBuilder.DropTable(
                name: "cliente");

            migrationBuilder.DropTable(
                name: "estado");

            migrationBuilder.DropTable(
                name: "rol");

            migrationBuilder.DropTable(
                name: "tipo_identificacion");
        }
    }
}
