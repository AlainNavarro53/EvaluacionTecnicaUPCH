namespace Application.MainModule.Common.DTOs.Menu;

public class MenuRoleDto
{
    public MenuRoleDto()
    {
        SubMenuRoleDtos = new List<MenuRoleDto>();
        MenuActionDtos = new List<MenuActionDto>();
    }

    public int MenuId { get; set; }
    public string Name { get; set; } = null!;
    public List<MenuRoleDto> SubMenuRoleDtos { get; set; }
    public List<MenuActionDto> MenuActionDtos { get; set; }
}