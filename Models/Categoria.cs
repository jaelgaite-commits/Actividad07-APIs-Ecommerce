using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.Models;

public class Categoria
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Nombre { get; set; } = string.Empty;

    public virtual ICollection<Producto> Productos { get; set; } = new HashSet<Producto>();
}
