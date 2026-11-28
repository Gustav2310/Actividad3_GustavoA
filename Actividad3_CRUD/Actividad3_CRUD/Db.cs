using System.Data;
using System.Data.SqlClient;

namespace Actividad3_CRUD
{
    public static class Db
    {
        public const string Cadena =
            "Server=localhost;Database=Zapateria;Integrated Security=True;TrustServerCertificate=True;";

        public static DataTable Consultar(string sql, params SqlParameter[] parametros)
        {
            using (SqlConnection cn = new SqlConnection(Cadena))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
            {
                da.SelectCommand.Parameters.AddRange(parametros);
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                return tabla;
            }
        }

        public static int Ejecutar(string sql, params SqlParameter[] parametros)
        {
            using (SqlConnection cn = new SqlConnection(Cadena))
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddRange(parametros);
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}