namespace Application.MainModule.Common.DTOs.Menu;

public class MenuDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Url { get; set; }
    public string? Icon { get; set; }
    public int Order { get; set; }
    public int? MenuParentId { get; set; }
    public int State { get; set; }
}