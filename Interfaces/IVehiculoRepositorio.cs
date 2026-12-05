using DSW1_T2_PortasMariluz.Models;

namespace DSW1_T2_PortasMariluz.Interfaces
{
    public interface IVehiculoRepositorio
    {
        IEnumerable<Vehiculo> ListarVehiculos();

        Vehiculo? BuscarPorId(int id);

        int RegistrarVehiculo(Vehiculo vehiculo);

        int ActualizarVehiculo(Vehiculo vehiculo);

        int EliminarVehiculo(int id);


        IEnumerable<Vehiculo> BuscarVehiculos(string marca, string modelo);

        int ReservarVehiculo(int id);

        int FinalizarReserva(int id);


    }
}