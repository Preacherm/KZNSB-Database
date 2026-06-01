using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using DisabilityServices.Core.Interfaces.Repositories;
using DisabilityServices.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace DisabilityServices.Infrastructure.Repositories
{
    public class ApplicationUserRepository : IApplicationUserRepository
    {
        private readonly DisabilityServicesDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly DbSet<ApplicationUser> _dbSet;

        public ApplicationUserRepository(
            DisabilityServicesDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
            _dbSet = context.Set<ApplicationUser>();
        }

        public IQueryable<ApplicationUser> Query => _dbSet.Where(x => x.IsActive);

        public async Task<ApplicationUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _userManager.FindByIdAsync(id.ToString());
        }

        public async Task<ApplicationUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return await _userManager.FindByEmailAsync(email);
        }

        public async Task<ApplicationUser?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default)
        {
            return await _userManager.FindByNameAsync(userName);
        }

        public async Task<IEnumerable<ApplicationUser>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet.Where(x => x.IsActive).ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<ApplicationUser>> FindAsync(Expression<Func<ApplicationUser, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbSet.Where(predicate).Where(x => x.IsActive).ToListAsync(cancellationToken);
        }

        public async Task<ApplicationUser> CreateAsync(ApplicationUser user, string password, CancellationToken cancellationToken = default)
        {
            user.CreatedAt = DateTime.UtcNow;
            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Failed to create user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
            return user;
        }

        public async Task<ApplicationUser> UpdateAsync(ApplicationUser user, CancellationToken cancellationToken = default)
        {
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Failed to update user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
            return user;
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var user = await GetByIdAsync(id, cancellationToken);
            if (user != null)
            {
                user.IsActive = false;
                await UpdateAsync(user, cancellationToken);
            }
        }

        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(x => x.Id == id && x.IsActive, cancellationToken);
        }

        public async Task<int> CountAsync(Expression<Func<ApplicationUser, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            if (predicate == null)
                return await _dbSet.CountAsync(x => x.IsActive, cancellationToken);

            return await _dbSet.Where(predicate).CountAsync(x => x.IsActive, cancellationToken);
        }

        public async Task<IEnumerable<ApplicationUser>> GetByOrganizationAsync(Guid organizationId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(x => x.OrganizationId == organizationId && x.IsActive)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<ApplicationUser>> GetByRoleAsync(UserRole role, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(x => x.Role == role && x.IsActive)
                .ToListAsync(cancellationToken);
        }
    }
}