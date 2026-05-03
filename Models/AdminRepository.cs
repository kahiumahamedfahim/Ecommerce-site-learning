using EcommerceRazorApp.Data;
using EcommerceRazorApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceRazorApp.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<bool> DeleteAsync(int id);
        Task<bool> SaveChangesAsync();
    }

    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<T> _dbSet;
        private readonly ILogger<Repository<T>> _logger;

        public Repository(ApplicationDbContext context, ILogger<Repository<T>> logger)
        {
            _context = context;
            _dbSet = context.Set<T>();
            _logger = logger;
        }

        public async Task<List<T>> GetAllAsync()
        {
            try
            {
                _logger.LogInformation("Fetching all {EntityName}", typeof(T).Name);
                return await _dbSet.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all {EntityName}", typeof(T).Name);
                throw;
            }
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Fetching {EntityName} with ID {Id}", typeof(T).Name, id);
                return await _dbSet.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching {EntityName} with ID {Id}", typeof(T).Name, id);
                throw;
            }
        }

        public async Task<T> AddAsync(T entity)
        {
            try
            {
                _logger.LogInformation("Adding new {EntityName}", typeof(T).Name);
                await _dbSet.AddAsync(entity);
                return entity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding {EntityName}", typeof(T).Name);
                throw;
            }
        }

        public async Task<T> UpdateAsync(T entity)
        {
            try
            {
                _logger.LogInformation("Updating {EntityName}", typeof(T).Name);
                _dbSet.Update(entity);
                return await Task.FromResult(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating {EntityName}", typeof(T).Name);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                _logger.LogInformation("Deleting {EntityName} with ID {Id}", typeof(T).Name, id);
                var entity = await _dbSet.FindAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("{EntityName} with ID {Id} not found", typeof(T).Name, id);
                    return false;
                }

                _dbSet.Remove(entity);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting {EntityName} with ID {Id}", typeof(T).Name, id);
                throw;
            }
        }

        public async Task<bool> SaveChangesAsync()
        {
            try
            {
                var result = await _context.SaveChangesAsync();
                _logger.LogInformation("{Changes} changes saved to database", result);
                return result > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving changes to database");
                throw;
            }
        }
    }
}