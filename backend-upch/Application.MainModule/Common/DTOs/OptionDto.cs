namespace Application.MainModule.Common.DTOs;

public class OptionDto<T>
{
    public string Label { get; set; } = null!;
    public T Value { get; set; }
    public object? DataAdditional { get; set; }
}

public class OptionDto : OptionDto<int>
{
}