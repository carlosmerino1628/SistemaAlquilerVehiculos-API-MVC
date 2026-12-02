using Microsoft.Data.SqlClient;

namespace DSW1_T2_MERINO_CARLOS.Data
{
    public class Conexion
    {
        private readonly IConfiguration _configuration;

        public Conexion(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public SqlConnection ObtenerConexion()
        {
            string cadena = _configuration
                .GetConnectionString("Conexion");

            return new SqlConnection(cadena);
        }
    }
}
