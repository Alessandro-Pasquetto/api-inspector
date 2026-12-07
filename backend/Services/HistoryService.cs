
using api_inspector.Data;
using api_inspector.Models;
using Microsoft.EntityFrameworkCore;

namespace api_inspector.Services;

public class HistoryService
{
    private readonly AppDbContext _dbContext;

    public HistoryService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<RequestHistory>> GetAllAsync()
    {
        return await _dbContext.RequestHistory
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task DeleteAllAsync()
    {
        await _dbContext.RequestHistory.ExecuteDeleteAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var request = await _dbContext.RequestHistory.FindAsync(id);

        if (request == null)
            return false;

        _dbContext.RequestHistory.Remove(request);

        await _dbContext.SaveChangesAsync();

        return true;
    }

}
