using Microsoft.Data.SqlClient;
using PracticaFinalMVCNetCore.Models;
using System.Data;

namespace PracticaFinalMVCNetCore.Repositories
{
    public class RepositoryUsuariosTajamar
    {
        private DataTable tablaUsuarios;
        private SqlConnection cn;
        private SqlCommand com;

        public RepositoryUsuariosTajamar()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=COSASMARTES;Persist Security Info=True;User ID=SA;Trust Server Certificate=True";
            string sql = "select * from USUARIOSTAJAMAR";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
            SqlDataAdapter ad = new SqlDataAdapter(sql, connectionString);
            this.tablaUsuarios = new DataTable();
            ad.Fill(this.tablaUsuarios);
        }

        public List<UsuarioResumen> GetUsuarios()
        {
            List<UsuarioResumen> usuarios = new List<UsuarioResumen>();
            var consulta = from datos in this.tablaUsuarios.AsEnumerable()
                           orderby datos.Field<string>("APELLIDOS"), datos.Field<string>("NOMBRE")
                           select datos;

            foreach (var row in consulta)
            {
                UsuarioResumen usuario = new UsuarioResumen
                {
                    IDUSUARIO = row.Field<int>("IDUSUARIO"),
                    NOMBRE = row.Field<string>("NOMBRE"),
                    APELLIDOS = row.Field<string>("APELLIDOS"),
                    EMAIL = row.Field<string>("EMAIL")
                };
                usuarios.Add(usuario);
            }

            return usuarios;
        }

        public async Task<UsuarioDetalle> GetUsuarioDetalleAsync(int idUsuario)
        {
            string sql = @"
                SELECT 
                    U.IDUSUARIO,
                    U.NOMBRE,
                    U.APELLIDOS,
                    U.EMAIL,
                    U.IMAGEN,
                    C.NOMBRE AS NOMBRE_CURSO,
                    A.nombre AS NOMBRE_ACTIVIDAD,
                    E.fecha_evento AS FECHA_EVENTO,
                    I.quiere_ser_capitan AS QUIERE_SER_CAPITAN
                FROM USUARIOSTAJAMAR U
                INNER JOIN CURSOSTAJAMAR C ON U.IDCURSO = C.IDCURSO
                LEFT JOIN inscripciones I ON U.IDUSUARIO = I.id_usuario
                LEFT JOIN evento_actividades EA ON I.IdEventoActividad = EA.IdEventoActividad
                LEFT JOIN actividades A ON EA.IdActividad = A.id_actividad
                LEFT JOIN eventos E ON EA.IdEvento = E.id_evento
                WHERE U.IDUSUARIO = @IdUsuario";

            this.com.Parameters.AddWithValue("@IdUsuario", idUsuario);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;

            await this.cn.OpenAsync();
            SqlDataReader reader = await this.com.ExecuteReaderAsync();

            UsuarioDetalle detalle = null;
            if (await reader.ReadAsync())
            {
                detalle = new UsuarioDetalle
                {
                    IDUSUARIO = int.Parse((reader["IDUSUARIO"].ToString())),
                    NOMBRE = reader["NOMBRE"].ToString(),
                    APELLIDOS = reader["APELLIDOS"].ToString(),
                    EMAIL = reader["EMAIL"].ToString(),
                    IMAGEN = reader["IMAGEN"].ToString(),
                    NOMBRE_CURSO = reader["NOMBRE_CURSO"].ToString(),
                    NOMBRE_ACTIVIDAD = reader["NOMBRE_ACTIVIDAD"].ToString(),
                    FECHA_EVENTO = reader["FECHA_EVENTO"] as DateTime?,
                    QUIERE_SER_CAPITAN = Convert.ToBoolean(reader["QUIERE_SER_CAPITAN"])
                };
            }

            await reader.CloseAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();

            return detalle;
        }
    }
}
