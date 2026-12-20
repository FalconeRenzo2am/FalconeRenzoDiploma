using System.ComponentModel.DataAnnotations;

namespace GestionMaterialesConstruccion.Modelos
{
    public class Cliente : Persona
    {
        [Required, MaxLength(20)]
        public string Codigo { get; set; }

        [MaxLength(30)]
        public string Telefono { get; set; }

        [MaxLength(100)]
        public string Email { get; set; }

        [MaxLength(150)]
        public string Direccion { get; set; }

        public List<Venta> Ventas { get; set; } = new();

        public override string ToString() => $"{Codigo} - {Apellido}, {Nombre}";
    }
}
