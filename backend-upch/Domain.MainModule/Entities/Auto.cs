using Domain.MainModule.Common;

namespace Domain.MainModule.Entities;

public class Auto : BaseEntity
{
    public string Marca { get; set; } = null!;
    public string Modelo { get; set; } = null!;
    public short Año { get; set; }
    public string? TipoAuto { get; set; }
    public short? CantidadAsientos { get; set; }
    public string? Color { get; set; }
    public string? Vin { get; set; }
    public decimal? Precio { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

