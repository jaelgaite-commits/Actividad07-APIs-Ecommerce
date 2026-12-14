using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTOs;

public record ItemPedidoRequestDto(
    [property: Range(1, int.MaxValue, ErrorMessage = "ProductoId debe ser mayor que 0.")] int ProductoId,
    [property: Range(1, 1000, ErrorMessage = "La cantidad debe estar entre 1 y 1000 unidades.")] int Cantidad);

public record CrearPedidoDto(
    [property: Required(ErrorMessage = "El nombre del cliente es obligatorio."), StringLength(100)]
    string ClienteNombre,
    [property: Required(ErrorMessage = "El correo del cliente es obligatorio."), EmailAddress(ErrorMessage = "El correo del cliente no tiene un formato válido."), StringLength(150)]
    string ClienteEmail,
    [property: Required(ErrorMessage = "El pedido debe incluir al menos un ítem."), MinLength(1, ErrorMessage = "El pedido debe incluir al menos un ítem.")]
    List<ItemPedidoRequestDto> Items);
