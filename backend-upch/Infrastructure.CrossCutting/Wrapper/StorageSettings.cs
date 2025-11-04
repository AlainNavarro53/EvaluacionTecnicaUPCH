namespace Infrastructure.CrossCutting.Wrapper;

public sealed class StorageSettings
{
    public string LocalStoragePhysicalPath { get; set; } = null!;
    public string LocalStorageVirtualPath { get; set; } = null!;
}