using DisabilityServices.Core.Interfaces.Repositories;
using DisabilityServices.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DisabilityServices.Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly DisabilityServicesDbContext _context;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly DbSet<IdentityRole<Guid>> _dbSet;

        public RoleRepository(
            DisabilityServicesDbContext context,
            RoleManager<IdentityRole<Guid>> roleManager)
        {
            _context = context;
            _roleManager = roleManager;
            _dbSet = context.Set<IdentityRole<Guid>>();
        }

        public IQueryable<IdentityRole<Guid>> Query => _dbSet;

        public async Task<IdentityRole<Guid>?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _roleManager.FindByIdAsync(id.ToString());
        }

        public async Task<IdentityRole<Guid>?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            return await _roleManager.FindByNameAsync(name);
        }

        public async Task<IEnumerable<IdentityRole<Guid>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet.ToListAsync(cancellationToken);
        }

        public async Task<IdentityRole<Guid>> CreateAsync(IdentityRole<Guid> role, CancellationToken cancellationToken = default)
        {
            var result = await _roleManager.CreateAsync(role);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Failed to create role: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
            return role;
        }

        public async Task<IdentityRole<Guid>> UpdateAsync(IdentityRole<Guid> role, CancellationToken cancellationToken = default)
        {
            var result = await _roleManager.UpdateAsync(role);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Failed to update role: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
            return role;
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var role = await GetByIdAsync(id, cancellationToken);
            if (role != null)
            {
                var result = await _roleManager.DeleteAsync(role);
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException($"Failed to delete role: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
        }

        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(x => x.Id == id, cancellationToken);
        }
    }
}