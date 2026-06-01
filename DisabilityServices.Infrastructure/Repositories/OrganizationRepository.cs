using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using DisabilityServices.Core.Interfaces.Repositories;
using DisabilityServices.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace DisabilityServices.Infrastructure.Repositories
{
    public class OrganizationRepository : IOrganizationRepository
    {
        private readonly DisabilityServicesDbContext _context;
        private readonly DbSet<Organization> _dbSet;
        private readonly ILogger<OrganizationRepository> _logger;

        public OrganizationRepository(DisabilityServicesDbContext context, ILogger<OrganizationRepository> logger)
        {
            _context = context;
            _dbSet = context.Set<Organization>();
            _logger = logger;
        }

        public IQueryable<Organization> Query => _dbSet.Where(o => o.IsActive);

        public IQueryable<Organization> AsQueryable()
        {
            return _dbSet.Where(o => o.IsActive);
        }

        public async Task<Organization?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(o => o.Users.Where(u => u.IsActive))
                .Include(o => o.Services.Where(s => s.IsActive))
                .FirstOrDefaultAsync(o => o.Id == id && o.IsActive, cancellationToken);
        }

        public async Task<IEnumerable<Organization>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(o => o.IsActive)
                .Include(o => o.Users.Where(u => u.IsActive))
                .Include(o => o.Services.Where(s => s.IsActive))
                .OrderBy(o => o.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Organization>> FindAsync(Expression<Func<Organization, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(predicate)
                .Where(o => o.IsActive)
                .Include(o => o.Users.Where(u => u.IsActive))
                .Include(o => o.Services.Where(s => s.IsActive))
                .ToListAsync(cancellationToken);
        }

        public async Task<Organization> AddAsync(Organization entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Adding organization: {Name}", entity.Name);

                // BaseEntity should handle these, but let's be explicit for debugging
                entity.CreatedAt = DateTime.UtcNow;
                entity.UpdatedAt = DateTime.UtcNow;
                // IsActive and IsDeleted should already be set by BaseEntity defaults

                _logger.LogInformation("Entity values before save: IsActive={IsActive}, IsDeleted={IsDeleted}, CreatedAt={CreatedAt}",
                    entity.IsActive, entity.IsDeleted, entity.CreatedAt);

                // Add to context
                await _dbSet.AddAsync(entity, cancellationToken);

                // Save changes to database
                var savedCount = await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("SaveChanges completed. Saved {Count} entities for organization: {Id}",
                    savedCount, entity.Id);

                if (savedCount == 0)
                {
                    throw new InvalidOperationException("Failed to save organization to database");
                }

                return entity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding organization: {Name}", entity.Name);
                throw;
            }
        }

        public async Task<Organization> UpdateAsync(Organization entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Updating organization: {Id}", entity.Id);

                entity.UpdatedAt = DateTime.UtcNow;
                _dbSet.Update(entity);

                // **ADD SAVECHANGES HERE TOO**
                var savedCount = await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Update completed. Saved {Count} entities for organization: {Id}", savedCount, entity.Id);

                return entity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating organization: {Id}", entity.Id);
                throw;
            }
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await GetByIdAsync(id, cancellationToken);
            if (entity != null)
            {
                entity.IsActive = false;
                entity.UpdatedAt = DateTime.UtcNow;
                await UpdateAsync(entity, cancellationToken); // This now calls SaveChanges
            }
        }

        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(e => e.Id == id && e.IsActive, cancellationToken);
        }

        public async Task<int> CountAsync(Expression<Func<Organization, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            if (predicate == null)
                return await _dbSet.CountAsync(o => o.IsActive, cancellationToken);

            return await _dbSet.Where(predicate).CountAsync(o => o.IsActive, cancellationToken);
        }

        // IOrganizationRepository specific methods
        public async Task<IEnumerable<Organization>> GetByTypeAsync(OrganizationType type, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(o => o.OrganizationType == type && o.IsActive)
                .Include(o => o.Users.Where(u => u.IsActive))
                .Include(o => o.Services.Where(s => s.IsActive))
                .OrderBy(o => o.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Organization>> GetByProvinceAsync(string province, CancellationToken cancellationToken = default)
        {
            // If Province is an enum in your entity, convert string to enum
            if (Enum.TryParse<Province>(province, out var provinceEnum))
            {
                return await _dbSet
                    .Where(o => o.Province == provinceEnum && o.IsActive)
                    .Include(o => o.Users.Where(u => u.IsActive))
                    .Include(o => o.Services.Where(s => s.IsActive))
                    .OrderBy(o => o.Name)
                    .ToListAsync(cancellationToken);
            }

            // If conversion fails, return empty list
            return new List<Organization>();
        }

        public async Task<Organization?> GetByRegistrationNumberAsync(string registrationNumber, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .FirstOrDefaultAsync(o => o.RegistrationNumber == registrationNumber && o.IsActive, cancellationToken);
        }

        public async Task<IEnumerable<Organization>> GetActiveOrganizationsAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting active organizations");

                // Step 1: Try without includes first to isolate the issue
                var organizationsQuery = _dbSet.Where(o => o.IsActive);

                _logger.LogInformation("Executing query without includes...");
                var organizations = await organizationsQuery.ToListAsync(cancellationToken);
                _logger.LogInformation("Found {Count} organizations without includes", organizations.Count);

                // Step 2: If basic query works, try with includes one by one
                try
                {
                    _logger.LogInformation("Executing query with Users include...");
                    var orgsWithUsers = await _dbSet
                        .Where(o => o.IsActive)
                        .Include(o => o.Users.Where(u => u.IsActive))
                        .ToListAsync(cancellationToken);
                    _logger.LogInformation("Users include successful");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error with Users include");
                    // Continue without Users include
                }

                try
                {
                    _logger.LogInformation("Executing query with Services include...");
                    var orgsWithServices = await _dbSet
                        .Where(o => o.IsActive)
                        .Include(o => o.Services.Where(s => s.IsActive))
                        .ToListAsync(cancellationToken);
                    _logger.LogInformation("Services include successful");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error with Services include");
                    // Continue without Services include
                }

                // Step 3: Return basic organizations for now
                var finalResult = await _dbSet
                    .Where(o => o.IsActive)
                    .OrderBy(o => o.Name)
                    .ToListAsync(cancellationToken);

                _logger.LogInformation("Found {Count} active organizations", finalResult.Count);
                return finalResult;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active organizations");
                throw;
            }
        }

        // Alternative method to check for NULL values in database
        public async Task<Dictionary<string, int>> CheckForNullValuesAsync()
        {
            try
            {
                var results = new Dictionary<string, int>();

                // Check Organizations table for NULL GUIDs
                var nullOrgIds = await _context.Database.ExecuteSqlRawAsync(
                    "SELECT COUNT(*) FROM Organizations WHERE Id IS NULL");
                results.Add("Organizations.Id", nullOrgIds);

                var nullOrgCreatedBy = await _context.Database.ExecuteSqlRawAsync(
                    "SELECT COUNT(*) FROM Organizations WHERE CreatedById IS NULL");
                results.Add("Organizations.CreatedById", nullOrgCreatedBy);

                var nullOrgUpdatedBy = await _context.Database.ExecuteSqlRawAsync(
                    "SELECT COUNT(*) FROM Organizations WHERE UpdatedById IS NULL");
                results.Add("Organizations.UpdatedById", nullOrgUpdatedBy);

                // Check Users table if it exists
                try
                {
                    var nullUserOrgIds = await _context.Database.ExecuteSqlRawAsync(
                        "SELECT COUNT(*) FROM AspNetUsers WHERE OrganizationId IS NULL");
                    results.Add("Users.OrganizationId", nullUserOrgIds);
                }
                catch
                {
                    // Table might not exist or column name different
                }

                // Check Services table if it exists
                try
                {
                    var nullServiceOrgIds = await _context.Database.ExecuteSqlRawAsync(
                        "SELECT COUNT(*) FROM Services WHERE ProviderOrganizationId IS NULL");
                    results.Add("Services.ProviderOrganizationId", nullServiceOrgIds);
                }
                catch
                {
                    // Table might not exist or column name different
                }

                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking for null values");
                throw;
            }
        }
    }
}