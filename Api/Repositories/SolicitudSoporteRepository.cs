using Api.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Api.Repositories
{
    public static class SolicitudSoporteRepository
    {
        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings["SoporteTIConnection"].ConnectionString;

        public static List<SolicitudSoporte> ObtenerTodas()
        {
            var solicitudes = new List<SolicitudSoporte>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        Id,
                        NombreCompleto,
                        Correo,
                        AreaSolicitante,
                        TipoProblema,
                        Descripcion,
                        Prioridad,
                        FechaSolicitud,
                        Estado,
                        FechaRegistro
                    FROM SolicitudesSoporte
                    ORDER BY Id DESC";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    solicitudes.Add(new SolicitudSoporte
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        NombreCompleto = reader["NombreCompleto"].ToString(),
                        Correo = reader["Correo"].ToString(),
                        AreaSolicitante = reader["AreaSolicitante"].ToString(),
                        TipoProblema = reader["TipoProblema"].ToString(),
                        Descripcion = reader["Descripcion"].ToString(),
                        Prioridad = reader["Prioridad"].ToString(),
                        FechaSolicitud = Convert.ToDateTime(reader["FechaSolicitud"]),
                        Estado = reader["Estado"].ToString(),
                        FechaRegistro = Convert.ToDateTime(reader["FechaRegistro"])
                    });
                }
            }

            return solicitudes;
        }

        public static SolicitudSoporte ObtenerPorId(int id)
        {
            SolicitudSoporte solicitud = null;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        Id,
                        NombreCompleto,
                        Correo,
                        AreaSolicitante,
                        TipoProblema,
                        Descripcion,
                        Prioridad,
                        FechaSolicitud,
                        Estado,
                        FechaRegistro
                    FROM SolicitudesSoporte
                    WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    solicitud = new SolicitudSoporte
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        NombreCompleto = reader["NombreCompleto"].ToString(),
                        Correo = reader["Correo"].ToString(),
                        AreaSolicitante = reader["AreaSolicitante"].ToString(),
                        TipoProblema = reader["TipoProblema"].ToString(),
                        Descripcion = reader["Descripcion"].ToString(),
                        Prioridad = reader["Prioridad"].ToString(),
                        FechaSolicitud = Convert.ToDateTime(reader["FechaSolicitud"]),
                        Estado = reader["Estado"].ToString(),
                        FechaRegistro = Convert.ToDateTime(reader["FechaRegistro"])
                    };
                }
            }

            return solicitud;
        }

        public static SolicitudSoporte Agregar(SolicitudSoporte solicitud)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO SolicitudesSoporte
                    (
                        NombreCompleto,
                        Correo,
                        AreaSolicitante,
                        TipoProblema,
                        Descripcion,
                        Prioridad,
                        FechaSolicitud,
                        Estado,
                        FechaRegistro
                    )
                    OUTPUT INSERTED.Id
                    VALUES
                    (
                        @NombreCompleto,
                        @Correo,
                        @AreaSolicitante,
                        @TipoProblema,
                        @Descripcion,
                        @Prioridad,
                        @FechaSolicitud,
                        @Estado,
                        @FechaRegistro
                    )";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.Add("@NombreCompleto", SqlDbType.NVarChar, 100).Value = solicitud.NombreCompleto;
                cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 100).Value = solicitud.Correo;
                cmd.Parameters.Add("@AreaSolicitante", SqlDbType.NVarChar, 100).Value = solicitud.AreaSolicitante;
                cmd.Parameters.Add("@TipoProblema", SqlDbType.NVarChar, 100).Value = solicitud.TipoProblema;
                cmd.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 500).Value = solicitud.Descripcion;
                cmd.Parameters.Add("@Prioridad", SqlDbType.NVarChar, 20).Value = solicitud.Prioridad;
                cmd.Parameters.Add("@FechaSolicitud", SqlDbType.Date).Value = solicitud.FechaSolicitud;
                cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, 50).Value = "Pendiente";
                cmd.Parameters.Add("@FechaRegistro", SqlDbType.DateTime).Value = DateTime.Now;

                con.Open();

                int idGenerado = Convert.ToInt32(cmd.ExecuteScalar());

                solicitud.Id = idGenerado;
                solicitud.Estado = "Pendiente";
                solicitud.FechaRegistro = DateTime.Now;
            }

            return solicitud;
        }

        public static bool ActualizarEstado(int id, string nuevoEstado)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE SolicitudesSoporte
                    SET Estado = @Estado
                    WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, 50).Value = nuevoEstado;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                con.Open();

                int filasAfectadas = cmd.ExecuteNonQuery();

                return filasAfectadas > 0;
            }
        }

        public static bool Eliminar(int id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    DELETE FROM SolicitudesSoporte
                    WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                con.Open();

                int filasAfectadas = cmd.ExecuteNonQuery();

                return filasAfectadas > 0;
            }
        }
    }
}