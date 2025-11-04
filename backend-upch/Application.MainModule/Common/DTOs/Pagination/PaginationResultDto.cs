namespace Application.MainModule.Common.DTOs.Pagination;

public sealed class PaginationResultDto<T> where T : class
{
    public int Count { get; set; }
    public IEnumerable<T> Entities { get; set; } = new List<T>();
}