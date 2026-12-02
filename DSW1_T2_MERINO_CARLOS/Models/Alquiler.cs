namespace DSW1_T2_MERINO_CARLOS.Models
{
    public class Alquiler
    {
        public int IdAlquiler { get; set; }
        public int IdCliente { get; set; }
        public int IdVehiculo { get; set; }
        public DateTime FechaAlquiler { get; set; }
        public DateTime FechaDevolucion { get; set; }
        public decimal PrecioTotal { get; set; }
        public string Estado { get; set; }

        // Datos relacionados del cliente y vehículo
        public string? NomCliente { get; set; }
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public string? Placa { get; set; }
    }
}