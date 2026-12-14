using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Models;

public class Pedido
{
    public int Id { get; set; }

    public DateTime Fecha { get; set; } = DateTime.UtcNow;

    [Required, StringLength(100)]
    public string ClienteNombre { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string ClienteEmail { get; set; } = string.Empty;

    [Precision(18, 2)]
    public decimal Total { get; set; }

    public virtual ICollection<DetallePedido> Detalles { get; set; } = new HashSet<DetallePedido>();
}
