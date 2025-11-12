using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Datos.Migrations
{
    /// <inheritdoc />
    public partial class InitialStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "CEF");

            migrationBuilder.CreateTable(
                name: "Carreras",
                schema: "CEF",
                columns: table => new
                {
                    IdCarrera = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClaveCarrera = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    NombreCarrera = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AliasCarrera = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EstadoCarrera = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carreras", x => x.IdCarrera);
                });

            migrationBuilder.CreateTable(
                name: "E_AreaConocimiento",
                columns: table => new
                {
                    IdAreaConocimiento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClaveAreaConocimiento = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DescripcionAreaConocimiento = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_E_AreaConocimiento", x => x.IdAreaConocimiento);
                });

            migrationBuilder.CreateTable(
                name: "Etapas",
                columns: table => new
                {
                    IdEtapa = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreEtapa = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etapas", x => x.IdEtapa);
                });

            migrationBuilder.CreateTable(
                name: "HoraUniversitaria",
                columns: table => new
                {
                    IdHoraUniversitaria = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Periodo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoraUniversitaria", x => x.IdHoraUniversitaria);
                });

            migrationBuilder.CreateTable(
                name: "Materias",
                columns: table => new
                {
                    IdMateria = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClaveMateria = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NombreMateria = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HC = table.Column<int>(type: "int", nullable: false),
                    HL = table.Column<int>(type: "int", nullable: false),
                    HT = table.Column<int>(type: "int", nullable: false),
                    HPC = table.Column<int>(type: "int", nullable: false),
                    HCL = table.Column<int>(type: "int", nullable: false),
                    HE = table.Column<int>(type: "int", nullable: false),
                    CR = table.Column<int>(type: "int", nullable: false),
                    PropositoGeneral = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Competencia = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Evidencia = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Metodologia = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Criterios = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BibliografiaBasica = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BibliografiaComplementaria = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PerfilDocente = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PathPUA = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstadoMateria = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Materias", x => x.IdMateria);
                });

            migrationBuilder.CreateTable(
                name: "Rol",
                columns: table => new
                {
                    IdRol = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rol", x => x.IdRol);
                });

            migrationBuilder.CreateTable(
                name: "PlanEstudios",
                columns: table => new
                {
                    IdPlanEstudio = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlanEstudio = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalCreditos = table.Column<int>(type: "int", nullable: false),
                    CreditosOptativos = table.Column<int>(type: "int", nullable: false),
                    CreditosObligatorios = table.Column<int>(type: "int", nullable: false),
                    PerfilDeIngreso = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PerfilDeEgreso = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CampoOcupacional = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Comentarios = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstadoPlanEstudio = table.Column<bool>(type: "bit", nullable: false),
                    IdCarrera = table.Column<int>(type: "int", nullable: false),
                    CarreraIdCarrera = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanEstudios", x => x.IdPlanEstudio);
                    table.ForeignKey(
                        name: "FK_PlanEstudios_Carreras_CarreraIdCarrera",
                        column: x => x.CarreraIdCarrera,
                        principalSchema: "CEF",
                        principalTable: "Carreras",
                        principalColumn: "IdCarrera");
                });

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRol = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Contraseña = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.IdUsuario);
                    table.ForeignKey(
                        name: "FK_Usuario_Rol_IdRol",
                        column: x => x.IdRol,
                        principalTable: "Rol",
                        principalColumn: "IdRol",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "E_PlanEstudioMateria",
                columns: table => new
                {
                    IdPlanEstudioMateria = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdPlanEstudio = table.Column<int>(type: "int", nullable: false),
                    IdMateria = table.Column<int>(type: "int", nullable: false),
                    IdEtapa = table.Column<int>(type: "int", nullable: false),
                    IdAreaConocimiento = table.Column<int>(type: "int", nullable: false),
                    Semestre = table.Column<int>(type: "int", nullable: false),
                    PlanEstudioIdPlanEstudio = table.Column<int>(type: "int", nullable: true),
                    MateriaIdMateria = table.Column<int>(type: "int", nullable: true),
                    EtapaIdEtapa = table.Column<int>(type: "int", nullable: true),
                    AreaConocimientoIdAreaConocimiento = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_E_PlanEstudioMateria", x => x.IdPlanEstudioMateria);
                    table.ForeignKey(
                        name: "FK_E_PlanEstudioMateria_E_AreaConocimiento_AreaConocimientoIdAreaConocimiento",
                        column: x => x.AreaConocimientoIdAreaConocimiento,
                        principalTable: "E_AreaConocimiento",
                        principalColumn: "IdAreaConocimiento");
                    table.ForeignKey(
                        name: "FK_E_PlanEstudioMateria_Etapas_EtapaIdEtapa",
                        column: x => x.EtapaIdEtapa,
                        principalTable: "Etapas",
                        principalColumn: "IdEtapa");
                    table.ForeignKey(
                        name: "FK_E_PlanEstudioMateria_Materias_MateriaIdMateria",
                        column: x => x.MateriaIdMateria,
                        principalTable: "Materias",
                        principalColumn: "IdMateria");
                    table.ForeignKey(
                        name: "FK_E_PlanEstudioMateria_PlanEstudios_PlanEstudioIdPlanEstudio",
                        column: x => x.PlanEstudioIdPlanEstudio,
                        principalTable: "PlanEstudios",
                        principalColumn: "IdPlanEstudio");
                });

            migrationBuilder.CreateTable(
                name: "Actividad",
                columns: table => new
                {
                    IdActividad = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdHoraUniversitaria = table.Column<int>(type: "int", nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    NombreActividad = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LugarAsignado = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Horario = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Modalidad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DatosPonente = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Link = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Actividad", x => x.IdActividad);
                    table.ForeignKey(
                        name: "FK_Actividad_HoraUniversitaria_IdHoraUniversitaria",
                        column: x => x.IdHoraUniversitaria,
                        principalTable: "HoraUniversitaria",
                        principalColumn: "IdHoraUniversitaria",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Actividad_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Alumno",
                columns: table => new
                {
                    IdAlumno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    Matricula = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Facultad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Carrera = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Semestre = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alumno", x => x.IdAlumno);
                    table.ForeignKey(
                        name: "FK_Alumno_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Asistencia",
                columns: table => new
                {
                    IdAsistencia = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdActividad = table.Column<int>(type: "int", nullable: false),
                    IdAlumno = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Asistencia", x => x.IdAsistencia);
                    table.ForeignKey(
                        name: "FK_Asistencia_Actividad_IdActividad",
                        column: x => x.IdActividad,
                        principalTable: "Actividad",
                        principalColumn: "IdActividad",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Asistencia_Alumno_IdAlumno",
                        column: x => x.IdAlumno,
                        principalTable: "Alumno",
                        principalColumn: "IdAlumno",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConstanciaCreditoOptativo",
                columns: table => new
                {
                    IdCreditoOptativo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdAlumno = table.Column<int>(type: "int", nullable: false),
                    Semestre = table.Column<int>(type: "int", nullable: false),
                    FechaEmision = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConstanciaCreditoOptativo", x => x.IdCreditoOptativo);
                    table.ForeignKey(
                        name: "FK_ConstanciaCreditoOptativo_Alumno_IdAlumno",
                        column: x => x.IdAlumno,
                        principalTable: "Alumno",
                        principalColumn: "IdAlumno",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Actividad_IdHoraUniversitaria",
                table: "Actividad",
                column: "IdHoraUniversitaria");

            migrationBuilder.CreateIndex(
                name: "IX_Actividad_IdUsuario",
                table: "Actividad",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Alumno_IdUsuario",
                table: "Alumno",
                column: "IdUsuario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Asistencia_IdActividad",
                table: "Asistencia",
                column: "IdActividad");

            migrationBuilder.CreateIndex(
                name: "IX_Asistencia_IdAlumno",
                table: "Asistencia",
                column: "IdAlumno");

            migrationBuilder.CreateIndex(
                name: "UK_AliasCarrera",
                schema: "CEF",
                table: "Carreras",
                column: "AliasCarrera",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UK_ClaveCarrera",
                schema: "CEF",
                table: "Carreras",
                column: "ClaveCarrera",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UK_NombreCarrera",
                schema: "CEF",
                table: "Carreras",
                column: "NombreCarrera",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConstanciaCreditoOptativo_IdAlumno",
                table: "ConstanciaCreditoOptativo",
                column: "IdAlumno");

            migrationBuilder.CreateIndex(
                name: "IX_E_PlanEstudioMateria_AreaConocimientoIdAreaConocimiento",
                table: "E_PlanEstudioMateria",
                column: "AreaConocimientoIdAreaConocimiento");

            migrationBuilder.CreateIndex(
                name: "IX_E_PlanEstudioMateria_EtapaIdEtapa",
                table: "E_PlanEstudioMateria",
                column: "EtapaIdEtapa");

            migrationBuilder.CreateIndex(
                name: "IX_E_PlanEstudioMateria_MateriaIdMateria",
                table: "E_PlanEstudioMateria",
                column: "MateriaIdMateria");

            migrationBuilder.CreateIndex(
                name: "IX_E_PlanEstudioMateria_PlanEstudioIdPlanEstudio",
                table: "E_PlanEstudioMateria",
                column: "PlanEstudioIdPlanEstudio");

            migrationBuilder.CreateIndex(
                name: "IX_PlanEstudios_CarreraIdCarrera",
                table: "PlanEstudios",
                column: "CarreraIdCarrera");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_IdRol",
                table: "Usuario",
                column: "IdRol");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Asistencia");

            migrationBuilder.DropTable(
                name: "ConstanciaCreditoOptativo");

            migrationBuilder.DropTable(
                name: "E_PlanEstudioMateria");

            migrationBuilder.DropTable(
                name: "Actividad");

            migrationBuilder.DropTable(
                name: "Alumno");

            migrationBuilder.DropTable(
                name: "E_AreaConocimiento");

            migrationBuilder.DropTable(
                name: "Etapas");

            migrationBuilder.DropTable(
                name: "Materias");

            migrationBuilder.DropTable(
                name: "PlanEstudios");

            migrationBuilder.DropTable(
                name: "HoraUniversitaria");

            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.DropTable(
                name: "Carreras",
                schema: "CEF");

            migrationBuilder.DropTable(
                name: "Rol");
        }
    }
}
