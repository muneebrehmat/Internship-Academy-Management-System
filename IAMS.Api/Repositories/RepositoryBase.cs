using IAMS.Api.Data;

namespace IAMS.Api.Repositories;

// Every repository shares this class so it can reach the database and save.
public class RepositoryBase
{
    protected readonly ApplicationDbContext Context;

    protected RepositoryBase(ApplicationDbContext context)
    {
        Context = context;
    }

    public Task SaveAsync()
    {
        return Context.SaveChangesAsync();
    }

    // Runs several saves together. If one step fails, none of them are kept.
    public async Task RunInTransactionAsync(Func<Task> action)
    {
        await using var transaction = await Context.Database.BeginTransactionAsync();
        await action();
        await transaction.CommitAsync();
    }
}
