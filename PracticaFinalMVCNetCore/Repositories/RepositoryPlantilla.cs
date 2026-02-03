using Microsoft.Data.SqlClient;
using PracticaFinalMVCNetCore.Models;
using System.Data;

#region
//CREATE PROCEDURE SP_UPSERT_PLANTILLA
//(
//    @HOSPITAL_COD INT,
//    @SALA_COD     INT,
//    @EMPLEADO_NO  INT,
//    @APELLIDO     NVARCHAR(50),
//    @FUNCION      NVARCHAR(50),
//    @T            NVARCHAR(50),
//    @SALARIO      INT
//)
//AS
//BEGIN
//    IF EXISTS (
//        SELECT *
//        FROM PLANTILLA
//        WHERE HOSPITAL_COD = @HOSPITAL_COD
//          AND SALA_COD     = @SALA_COD
//          AND EMPLEADO_NO  = @EMPLEADO_NO
//    )
//    BEGIN
//        -- UPDATE
//        UPDATE PLANTILLA
//        SET APELLIDO = @APELLIDO,
//            FUNCION = @FUNCION,
//            T = @T,
//            SALARIO = @SALARIO
//        WHERE HOSPITAL_COD = @HOSPITAL_COD
//          AND SALA_COD     = @SALA_COD
//          AND EMPLEADO_NO  = @EMPLEADO_NO;
//END
//ELSE
//    BEGIN
//        -- INSERT
//        INSERT INTO PLANTILLA
//        (
//            HOSPITAL_COD,
//        SALA_COD,
//        EMPLEADO_NO,
//        APELLIDO,
//        FUNCION,
//        T,
//        SALARIO
//        )
//        VALUES
//        (
//            @HOSPITAL_COD,
//        @SALA_COD,
//        @EMPLEADO_NO,
//        @APELLIDO,
//        @FUNCION,
//        @T,
//        @SALARIO
//        );
//END
//END
//GO
#endregion

namespace PracticaFinalMVCNetCore.Repositories
{
    public class RepositoryPlantilla
    {
        private DataTable tablaPlantilla;
        private SqlConnection cn;
        private SqlCommand com;

        public RepositoryPlantilla()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Trust Server Certificate=True";
            string sql = "select * from PLANTILLA";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
            SqlDataAdapter ad = new SqlDataAdapter(sql, connectionString);
            this.tablaPlantilla = new DataTable();
            ad.Fill(this.tablaPlantilla);
        }

        public List<Empleado> GetPlantilla()
        {
            List<Empleado> empleados = new List<Empleado>();
            var consulta = from datos in this.tablaPlantilla.AsEnumerable() select datos;
            foreach (var row in consulta)
            {
                Empleado emp = new Empleado
                {
                    HOSPITAL_COD = row.Field<int>("HOSPITAL_COD"),
                    SALA_COD = row.Field<int>("SALA_COD"),
                    EMPLEADO_NO = row.Field<int>("EMPLEADO_NO"),
                    APELLIDO = row.Field<string>("APELLIDO"),
                    FUNCION = row.Field<string>("FUNCION"),
                    T = row.Field<string>("T"),
                    SALARIO = row.Field<int>("SALARIO")
                };
                empleados.Add(emp);
            }

            return empleados;
        }

        public Empleado FindEmpleado(int id)
        {
            var consulta = from datos in this.tablaPlantilla.AsEnumerable() where datos.Field<int>("EMPLEADO_NO") == id select datos;
            var row = consulta.First();
            Empleado emp = new Empleado
            {
                HOSPITAL_COD = row.Field<int>("HOSPITAL_COD"),
                SALA_COD = row.Field<int>("SALA_COD"),
                EMPLEADO_NO = row.Field<int>("EMPLEADO_NO"),
                APELLIDO = row.Field<string>("APELLIDO"),
                FUNCION = row.Field<string>("FUNCION"),
                T = row.Field<string>("T"),
                SALARIO = row.Field<int>("SALARIO")
            };
            return emp;
        }

        public async Task DeleteEmpleado(int id)
        {
            string sql = "DELETE FROM PLANTILLA WHERE EMPLEADO_NO = @id";
            this.com.Parameters.AddWithValue("@id", id);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }

        public async Task UpsertEmpleadoAsync(int idHospital, int idSala, int idEmpleado, string apellido
           , string funcion, string t, int salario)
        {
            string sql = "SP_UPSERT_PLANTILLA";
            this.com.Parameters.AddWithValue("@HOSPITAL_COD", idHospital);
            this.com.Parameters.AddWithValue("@SALA_COD", idSala);
            this.com.Parameters.AddWithValue("@EMPLEADO_NO", idEmpleado);
            this.com.Parameters.AddWithValue("@APELLIDO", apellido);
            this.com.Parameters.AddWithValue("@FUNCION", funcion);
            this.com.Parameters.AddWithValue("@T", t);
            this.com.Parameters.AddWithValue("@SALARIO", salario);
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }

        public List<string> GetFunciones()
        {
            var consulta = (from datos in this.tablaPlantilla.AsEnumerable()
                            select datos.Field<string>("FUNCION")).Distinct();

            return consulta.ToList();
        }

        public ResumenPlantilla GetEmpleadosFuncion(string funcion)
        {
            var consulta = from datos in this.tablaPlantilla.AsEnumerable()
                           where datos.Field<string>("FUNCION") == funcion
                           select datos;

            //QUISIERA ORDENAR LOS EMPLEADOS POR SU SALARIO
            consulta = consulta.OrderBy(z => z.Field<int>("SALARIO"));
            int suma = consulta.Sum(x => x.Field<int>("SALARIO"));
            int maximo = consulta.Max(x => x.Field<int>("SALARIO"));
            double media = consulta.Average(x => x.Field<int>("SALARIO"));

            List<Empleado> empleados = new List<Empleado>();
            foreach (var row in consulta)
            {
                Empleado empleado = new Empleado
                {
                    HOSPITAL_COD = row.Field<int>("HOSPITAL_COD"),
                    SALA_COD = row.Field<int>("SALA_COD"),
                    EMPLEADO_NO = row.Field<int>("EMPLEADO_NO"),
                    APELLIDO = row.Field<string>("APELLIDO"),
                    FUNCION = row.Field<string>("FUNCION"),
                    T = row.Field<string>("T"),
                    SALARIO = row.Field<int>("SALARIO")
                };
                empleados.Add(empleado);
            }
            ResumenPlantilla resumen = new ResumenPlantilla();
            resumen.MaximoSalario = maximo;
            resumen.SumaSalarial = suma;
            resumen.MediaSalarial = media;
            resumen.Empleados = empleados;
            return resumen;
        }
    }
}
