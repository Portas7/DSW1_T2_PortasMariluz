using System.ComponentModel.DataAnnotations;
namespace DSW1_T2_PortasMariluz.Models
{
    public class Vehiculo
    {
        
        public int Id { get; set; }

        [Required(ErrorMessage = "Ingrese la Placa")]
        [StringLength(10)]
        public string Placa { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la Marca")]
        [StringLength(60)]
        public string Marca { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el Modelo")]
        [StringLength(60)]
        public string Modelo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el año")]
        [Range(1900, 2026, ErrorMessage = "Ingrese un año valido")]
        public int Anio { get; set; }

        [Required(ErrorMessage = "Ingrese el precio")]
        [Range(0.01, 99999999.99,
            ErrorMessage="Ingrese un precio válido mayor a cero")]    
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "Selecione el estado")]
        [RegularExpression("^(Disponible|Reservado|Mantenimiento)$",
            ErrorMessage = "Seleccione un estado válido")]
        public string Estado { get; set; } = string.Empty;
    }
}
