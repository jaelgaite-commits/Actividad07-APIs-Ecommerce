namespace EcommerceApi.DTOs;

public record TopProductoDto(int ProductoId, string Nombre, int CantidadVendida, decimal IngresoGenerado);

public record StockCriticoDto(int ProductoId, string Nombre, int StockActual);

public record ResumenEcommerceDto(
    decimal IngresosTotales,
    int TotalPedidos,
    List<TopProductoDto> TopProductos,
    List<StockCriticoDto> AlertasStock);
