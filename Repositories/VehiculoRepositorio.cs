using Microsoft.Data.SqlClient;
using System.Data;
using DSW1_T2_PortasMariluz.Models;
using DSW1_T2_PortasMariluz.Interfaces;

namespace DSW1_T2_PortasMariluz.Repositories
{
    public class VehiculoRepositorio : IVehiculoRepositorio
    {
        private readonly string cadenaConexion;

        public VehiculoRepositorio(IConfiguration configuration)
        {
            cadenaConexion = configuration.GetConnectionString("cnVehiculos")
                ?? throw new InvalidOperationException(
                    "No se encontró la cadena de conexión.");
        }

        public int ActualizarVehiculo(Vehiculo vehiculo)
        {
            using SqlConnection cn = new SqlConnection(cadenaConexion);

            using SqlCommand cmd = new SqlCommand("usp_ActualizarVehiculo", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = vehiculo.Id;
            cmd.Parameters.Add("@Placa", SqlDbType.VarChar, 10).Value = vehiculo.Placa;
            cmd.Parameters.Add("@Marca", SqlDbType.VarChar, 60).Value = vehiculo.Marca;
            cmd.Parameters.Add("@Modelo", SqlDbType.VarChar, 60).Value = vehiculo.Modelo;
            cmd.Parameters.Add("@Anio", SqlDbType.Int).Value = vehiculo.Anio;

            SqlParameter precio = cmd.Parameters.Add("@Precio", SqlDbType.Decimal);
            precio.Precision = 10;
            precio.Scale = 2;
            precio.Value = vehiculo.Precio;

            cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value = vehiculo.Estado;

            cn.Open();

            return cmd.ExecuteNonQuery();
        }

        public Vehiculo? BuscarPorId(int id)
        {
            return ListarVehiculos()
        .FirstOrDefault(v => v.Id == id);
        }

        public int EliminarVehiculo(int id)
        {
            using SqlConnection cn = new SqlConnection(cadenaConexion);

            using SqlCommand cmd = new SqlCommand("usp_EliminarVehiculo", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            cn.Open();

            return cmd.ExecuteNonQuery();
        }

        public IEnumerable<Vehiculo> ListarVehiculos()
     
        {
            List<Vehiculo> lista = new List<Vehiculo>();

            using SqlConnection cn = new SqlConnection(cadenaConexion);

            using SqlCommand cmd = new SqlCommand("usp_ListarVehiculos", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new Vehiculo
                {
                    Id = dr.GetInt32(0),
                    Placa = dr.GetString(1),
                    Marca = dr.GetString(2),
                    Modelo = dr.GetString(3),
                    Anio = dr.GetInt32(4),
                    Precio = dr.GetDecimal(5),
                    Estado = dr.GetString(6)
                });
            }

            return lista;
        }

        public int RegistrarVehiculo(Vehiculo vehiculo)
        {
            using SqlConnection cn = new SqlConnection(cadenaConexion);

            using SqlCommand cmd = new SqlCommand("usp_RegistrarVehiculo", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Placa", SqlDbType.VarChar, 10).Value = vehiculo.Placa;
            cmd.Parameters.Add("@Marca", SqlDbType.VarChar, 60).Value = vehiculo.Marca;
            cmd.Parameters.Add("@Modelo", SqlDbType.VarChar, 60).Value = vehiculo.Modelo;
            cmd.Parameters.Add("@Anio", SqlDbType.Int).Value = vehiculo.Anio;

            SqlParameter precio = cmd.Parameters.Add("@Precio", SqlDbType.Decimal);
            precio.Precision = 10;
            precio.Scale = 2;
            precio.Value = vehiculo.Precio;

            cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value = vehiculo.Estado;

            cn.Open();

            return cmd.ExecuteNonQuery();
        }

        public IEnumerable<Vehiculo> BuscarVehiculos(string marca, string modelo)
        {
            List<Vehiculo> lista = new List<Vehiculo>();

            using SqlConnection cn = new SqlConnection(cadenaConexion);

            using SqlCommand cmd = new SqlCommand("usp_BuscarVehiculos", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Marca", SqlDbType.VarChar, 60).Value =
                marca ?? string.Empty;

            cmd.Parameters.Add("@Modelo", SqlDbType.VarChar, 60).Value =
                modelo ?? string.Empty;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new Vehiculo
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    Placa = dr["Placa"].ToString() ?? "",
                    Marca = dr["Marca"].ToString() ?? "",
                    Modelo = dr["Modelo"].ToString() ?? "",
                    Anio = Convert.ToInt32(dr["Anio"]),
                    Precio = Convert.ToDecimal(dr["Precio"]),
                    Estado = dr["Estado"].ToString() ?? ""
                });
            }

            return lista;
        }

        public int ReservarVehiculo(int id)
        {
            using SqlConnection cn = new SqlConnection(cadenaConexion);

            using SqlCommand cmd = new SqlCommand("usp_ReservarVehiculo", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            cn.Open();

            return cmd.ExecuteNonQuery();
        }

        public int FinalizarReserva(int id)
        {
            using SqlConnection cn = new SqlConnection(cadenaConexion);

            using SqlCommand cmd = new SqlCommand("usp_FinalizarReserva", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            cn.Open();

            return cmd.ExecuteNonQuery();
        }



    }
}