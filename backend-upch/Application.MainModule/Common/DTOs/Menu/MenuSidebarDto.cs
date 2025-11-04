namespace Application.MainModule.Common.DTOs.Menu;

public class MenuSidebarDto
{
    public int MenuId { get; set; }
    public string parentCode { get; set; }
    public string code { get; set; }
    public string label { get; set; } = null!;
    public string Link { get; set; }
    public string Icon { get; set; }
}