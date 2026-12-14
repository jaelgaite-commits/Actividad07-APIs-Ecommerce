namespace EcommerceApi.DTOs;

public record PedidoConfirmadoDto(int PedidoId, DateTime Fecha, string Cliente, decimal Total, int TotalArticulos);
