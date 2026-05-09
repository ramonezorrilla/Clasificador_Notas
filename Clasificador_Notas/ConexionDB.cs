using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Clasificador_Notas
{
    public class ConexionDB
    {
        // ── Cadena de Conexión ───────────────────────────────────────
        // Cambia "localhost\SQLEXPRESS" si tu servidor tiene otro nombre.
        // TrustServerCertificate=True es obligatorio en Microsoft.Data.SqlClient
        // para conexiones locales sin certificado SSL configurado.
        private static readonly string _cadena =
            @"Server=.;Database=Clasificador;" +
            "Trusted_Connection=True;TrustServerCertificate=True;";

        /// <summary>
        /// Devuelve una conexión ya abierta a SQL Server.
        /// Se llama desde EstudianteDAL cada vez que se necesita la BD.
        /// </summary>
        public static SqlConnection ObtenerConexion()
        {
            var conexion = new SqlConnection(_cadena);
            conexion.Open();
            return conexion;
        }
    }
}