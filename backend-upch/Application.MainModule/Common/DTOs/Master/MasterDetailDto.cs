namespace Application.MainModule.Common.DTOs.Master;

public sealed class MasterDetailDto
{
    public int Id { get; set; }
    public string Key { get; set; } = null!;
    public string Value { get; set; } = null!;
    public string Description { get; set; } = null!;
}