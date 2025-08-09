using System.ComponentModel.DataAnnotations;

namespace ProductosApp.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(30, ErrorMessage = "Maximo 30 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required, Range(0.01, 9999999, ErrorMessage = "Ingrese un precio valido.")]
        public decimal Precio { get; set; }
    }
}