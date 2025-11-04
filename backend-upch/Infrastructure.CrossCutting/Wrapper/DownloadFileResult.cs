namespace Infrastructure.CrossCutting.Wrapper;

public sealed class DownloadFileResult
{
    public byte[] Bytes { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public string NameFileAttach { get; set; } = null!;
}