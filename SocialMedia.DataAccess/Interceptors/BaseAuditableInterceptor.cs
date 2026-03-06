using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SocialMedia.Core.Common;
using SocialMedia.DataAccess.Context;

namespace SocialMedia.DataAccess.Interceptors
{
    public class BaseAuditableInterceptor : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            UpdateAuditTable(eventData);
            return base.SavingChanges(eventData, result);
        }


        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            UpdateAuditTable(eventData);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private void UpdateAuditTable(DbContextEventData eventData)
        {
            if (eventData.Context is AppDbContext appDbContext)
            {
                var entities = appDbContext.ChangeTracker.Entries<BaseAuditableEntity>().ToList();

                foreach (var entry in entities)
                {
                    switch (entry.State)
                    {
                        case EntityState.Added:
                            entry.Entity.CreatedDate = DateTime.UtcNow;
                            break;
                        case EntityState.Modified:
                            entry.Entity.UpdatedDate = DateTime.UtcNow;
                            break;
                        case EntityState.Deleted:

                            if (entry.Entity.IsHardDeleted)
                                break;

                            entry.Entity.DeletedDate = DateTime.UtcNow;
                            entry.Entity.IsDeleted = true;
                            entry.State = EntityState.Modified;
                            break;

                    }


                }

            }
        }
    }

}
