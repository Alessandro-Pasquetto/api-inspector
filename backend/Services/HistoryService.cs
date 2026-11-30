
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
}
