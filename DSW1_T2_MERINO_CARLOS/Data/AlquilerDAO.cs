using Microsoft.Data.SqlClient;
using System.Data;
using DSW1_T2_MERINO_CARLOS.Models;

namespace DSW1_T2_MERINO_CARLOS.Data
{
    public class AlquilerDAO
    {
        private readonly Conexion _conexion;

        public AlquilerDAO(Conexion conexion)
        {
            _conexion = conexion;
        }

        // 1. LISTAR TODOS LOS ALQUILERES
        public List<Alquiler> GetAlquileres()
        {
            List<Alquiler> lista = new List<Alquiler>();

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand(
                    "usp_ListarAlquileres", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Alquiler
                            {
                                IdAlquiler = Convert.ToInt32(dr["id_alquiler"]),
                                FechaAlquiler = Convert.ToDateTime(dr["fecha_alquiler"]),
                                FechaDevolucion = Convert.ToDateTime(dr["fecha_devolucion"]),
                                PrecioTotal = Convert.ToDecimal(dr["precio_total"]),
                                Estado = dr["estado"].ToString()!,
                                IdCliente = Convert.ToInt32(dr["id_cliente"]),
                                NomCliente = dr["nomcliente"].ToString()!,
                                IdVehiculo = Convert.ToInt32(dr["id_vehiculo"]),
                                Marca = dr["marca"].ToString()!,
                                Modelo = dr["modelo"].ToString()!,
                                Placa = dr["placa"].ToString()!
                            });
                        }
                    }
                }
            }

            return lista;
        }

        // 2. LISTAR TODOS LOS CLIENTES
        public List<Cliente> GetClientes()
        {
            List<Cliente> lista = new List<Cliente>();

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand(
                    "usp_ListarClientes", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Cliente
                            {
                                IdCliente = Convert.ToInt32(dr["IdCliente"]),
                                Nombres = dr["Nombres"].ToString()!,
                                Apellidos = dr["Apellidos"].ToString()!,
                                DNI = dr["DNI"].ToString()!,
                                Telefono = dr["Telefono"] == DBNull.Value ? "" : dr["Telefono"].ToString()!,
                                Correo = dr["Correo"] == DBNull.Value ? "" : dr["Correo"].ToString()!,
                                Direccion = dr["Direccion"] == DBNull.Value ? "" : dr["Direccion"].ToString()!
                            });
                        }
                    }
                }
            }

            return lista;
        }

        // 3. OBTENER UN ALQUILER POR ID
        public Alquiler? GetAlquilerPorId(int id)
        {
            Alquiler? alquiler = null;

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand(
                    "usp_ObtenerAlquiler", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@IdAlquiler", SqlDbType.Int).Value = id;

                    cn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            alquiler = new Alquiler
                            {
                                IdAlquiler = Convert.ToInt32(dr["id_alquiler"]),
                                IdCliente = Convert.ToInt32(dr["id_cliente"]),
                                IdVehiculo = Convert.ToInt32(dr["id_vehiculo"]),
                                FechaAlquiler = Convert.ToDateTime(dr["fecha_alquiler"]),
                                FechaDevolucion = Convert.ToDateTime(dr["fecha_devolucion"]),
                                PrecioTotal = Convert.ToDecimal(dr["precio_total"]),
                                Estado = dr["estado"].ToString()!
                            };
                        }
                    }
                }
            }

            return alquiler;
        }

        // 4. ACTUALIZAR UN ALQUILER
        public string ActualizarAlquiler(Alquiler alquiler)
        {
            string mensaje = "";

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand(
                    "usp_ActualizarAlquiler", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@IdAlquiler", SqlDbType.Int).Value =
                        alquiler.IdAlquiler;

                    cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value =
                        alquiler.IdCliente;

                    cmd.Parameters.Add("@IdVehiculo", SqlDbType.Int).Value =
                        alquiler.IdVehiculo;

                    cmd.Parameters.Add("@FechaAlquiler", SqlDbType.Date).Value =
                        alquiler.FechaAlquiler;

                    cmd.Parameters.Add("@FechaDevolucion", SqlDbType.Date).Value =
                        alquiler.FechaDevolucion;

                    cmd.Parameters.Add("@PrecioTotal", SqlDbType.Decimal).Value =
                        alquiler.PrecioTotal;

                    cmd.Parameters["@PrecioTotal"].Precision = 10;
                    cmd.Parameters["@PrecioTotal"].Scale = 2;

                    cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value =
                        alquiler.Estado;

                    cn.Open();

                    object? resultado = cmd.ExecuteScalar();

                    mensaje = resultado?.ToString() ??
                        "No se recibió respuesta del procedimiento.";
                }
            }

            return mensaje;
        }
    }
}
