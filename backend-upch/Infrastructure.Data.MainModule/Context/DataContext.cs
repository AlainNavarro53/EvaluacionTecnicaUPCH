using Application.MainModule.Common.DTOs.User;
using Application.MainModule.Common.Interfaces;
using Domain.MainModule.Common;
using Domain.MainModule.Entities;
using Infrastructure.Data.MainModule.EntityConfig;
using Infrastructure.Data.MainModule.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.MainModule.Context;

public class DataContext(
    DbContextOptions<DataContext> options,
    ICurrentSessionAppService currentSessionService)
    : DbContext(options)
{
    private readonly UserSession _userSession = currentSessionService.GetCurrentUser();
    public DbSet<Auto> Auto { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfiguration(new AutoEntityConfig());
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        //var auditEntries = OnSaveChangesExtension.OnBeforeSaveChanges(ChangeTracker, Audit, _userSession);
        var result = await base.SaveChangesAsync(cancellationToken);
        //await OnAfterSaveChanges(auditEntries);
        return result;
    }

    #region Private methods


    //private Task OnAfterSaveChanges(List<AuditEntry> auditEntries)
    //{
    //    if (!auditEntries.Any() || auditEntries.Count == 0)
    //        return Task.CompletedTask;

    //    foreach (var auditEntry in auditEntries)
    //    {
    //        // Get the final value of the temporary properties
    //        foreach (var prop in auditEntry.TemporaryProperties)
    //            if (prop.Metadata.IsPrimaryKey())
    //                auditEntry.KeyValues[prop.Metadata.Name] = prop.CurrentValue;
    //            else
    //                auditEntry.NewValues[prop.Metadata.Name] = prop.CurrentValue;

    //        // Save the Audit entry
    //        Audit.Add(auditEntry.ToAudit());
    //    }

    //    return SaveChangesAsync();
    //}

    #endregion
}