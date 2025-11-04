namespace Application.MainModule.Common.DTOs.Menu;

public class MenuActionDto
{
    public int Id { get; set; }
    public int MenuId { get; set; }
    public string Description { get; set; } = null!;
}