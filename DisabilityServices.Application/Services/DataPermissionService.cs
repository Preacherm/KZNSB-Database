using AutoMapper;
using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Exceptions;
using DisabilityServices.Core.Interfaces;
using DisabilityServices.Core.Interfaces.Services;
using DisabilityServices.Core.Models;
using DisabilityServices.Core.Models.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace DisabilityServices.Application.Services
{
    public class DataPermissionService : IDataPermissionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<DataPermissionService> _logger;
        private readonly IAuditService _auditService;
        private readonly ICurrentUserService _currentUserService;

        public DataPermissionService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<DataPermissionService> logger,
            IAuditService auditService,
            ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _auditService = auditService;
            _currentUserService = currentUserService;
        }

        public async Task<PagedResult<DataPermissionDto>> SearchDataPermissionsAsync(DataPermissionSearchDto searchDto)
        {
            var query = _unitOfWork.DataPermissions.AsQueryable()
                .Include(dp => dp.Organization)
                .Include(dp => dp.User)
                .AsQueryable();

            // Apply filters - use EntityId instead of PersonId since that's what your entity has
            if (searchDto.PersonId.HasValue)
                query = query.Where(dp => dp.EntityType == "Person" && dp.EntityId == searchDto.PersonId.Value);

            if (searchDto.OrganizationId.HasValue)
                query = query.Where(dp => dp.OrganizationId == searchDto.OrganizationId.Value);

            if (searchDto.UserId.HasValue)
                query = query.Where(dp => dp.UserId == searchDto.UserId.Value);

            if (!string.IsNullOrWhiteSpace(searchDto.PermissionType))
                query = query.Where(dp => dp.Permission == searchDto.PermissionType);

            if (searchDto.DataCategories?.Any() == true)
            {
                foreach (var category in searchDto.DataCategories)
                {
                    query = query.Where(dp => dp.Conditions.Contains(category));
                }
            }

            if (searchDto.IsActive.HasValue)
                query = query.Where(dp => dp.IsActive == searchDto.IsActive.Value);

            if (searchDto.IsExpired == true)
            {
                var today = DateTime.UtcNow.Date;
                query = query.Where(dp => dp.ExpiryDate.HasValue && dp.ExpiryDate.Value.Date < today);
            }

            if (searchDto.GrantedDateFrom.HasValue)
                query = query.Where(dp => dp.GrantedDate >= searchDto.GrantedDateFrom.Value);

            if (searchDto.GrantedDateTo.HasValue)
                query = query.Where(dp => dp.GrantedDate <= searchDto.GrantedDateTo.Value);

            var totalCount = await query.CountAsync();

            var permissions = await query
                .OrderByDescending(dp => dp.GrantedDate)
                .Skip((searchDto.Page - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToListAsync();

            var permissionDtos = _mapper.Map<List<DataPermissionDto>>(permissions);

            return new PagedResult<DataPermissionDto>
            {
                Items = permissionDtos,
                TotalCount = totalCount,
                Page = searchDto.Page,
                PageSize = searchDto.PageSize
            };
        }

        public async Task<DataPermissionDto?> GetDataPermissionByIdAsync(Guid id)
        {
            var permission = await _unitOfWork.DataPermissions.AsQueryable()
                .Include(dp => dp.Organization)
                .Include(dp => dp.User)
                .FirstOrDefaultAsync(dp => dp.Id == id);

            if (permission == null)
                return null;

            // Get person details separately if needed
            Person? person = null;
            if (permission.EntityType == "Person")
            {
                person = await _unitOfWork.Persons.GetByIdAsync(permission.EntityId);
            }

            await _auditService.LogAsync(
                action: "Read",
                tableName: "DataPermission",
                recordId: id,
                userId: _currentUserService.UserId,
                personId: permission.EntityType == "Person" ? permission.EntityId : null,
                oldValues: null,
                newValues: $"Data permission accessed for {(person != null ? $"{person.FirstName} {person.LastName}" : "entity")}",
                ipAddress: null,
                userAgent: null);

            return _mapper.Map<DataPermissionDto>(permission);
        }

        public async Task<DataPermissionDto> CreateDataPermissionAsync(CreateDataPermissionDto createDto, Guid userId)
        {
            // Validate person exists
            var person = await _unitOfWork.Persons.GetByIdAsync(createDto.PersonId);
            if (person == null)
                throw new NotFoundException($"Person with ID {createDto.PersonId} not found");

            // Check for existing active permission
            var existingPermission = await _unitOfWork.DataPermissions.AsQueryable()
                .AnyAsync(dp => dp.EntityType == "Person" &&
                               dp.EntityId == createDto.PersonId &&
                               dp.OrganizationId == createDto.OrganizationId &&
                               dp.UserId == createDto.UserId &&
                               dp.Permission == createDto.PermissionType &&
                               dp.IsActive);

            if (existingPermission)
                throw new BusinessException("Active data permission already exists for this combination");

            var permission = _mapper.Map<DataPermission>(createDto);
            permission.Id = Guid.NewGuid();
            permission.EntityType = "Person";
            permission.EntityId = createDto.PersonId;
            permission.GrantedDate = DateTime.UtcNow;
            permission.GrantedBy = userId.ToString(); // Convert to string as per entity
            permission.CreatedAt = DateTime.UtcNow;
            permission.UpdatedAt = DateTime.UtcNow;
            permission.CreatedById = userId;
            permission.UpdatedById = userId;

            await _unitOfWork.DataPermissions.AddAsync(permission);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                action: "Create",
                tableName: "DataPermission",
                recordId: permission.Id,
                userId: userId,
                personId: createDto.PersonId,
                oldValues: null,
                newValues: $"Data permission granted for person {person.FirstName} {person.LastName}",
                ipAddress: null,
                userAgent: null);

            _logger.LogInformation("Data permission {PermissionId} created for person {PersonId} by user {UserId}",
                permission.Id, createDto.PersonId, userId);

            return await GetDataPermissionByIdAsync(permission.Id) ??
                throw new InvalidOperationException("Failed to retrieve created data permission");
        }

        public async Task<DataPermissionDto> UpdateDataPermissionAsync(Guid id, UpdateDataPermissionDto updateDto, Guid userId)
        {
            var permission = await _unitOfWork.DataPermissions.GetByIdAsync(id);
            if (permission == null)
                throw new NotFoundException($"Data permission with ID {id} not found");

            var oldValues = new
            {
                Permission = permission.Permission,
                IsActive = permission.IsActive,
                ExpiryDate = permission.ExpiryDate,
                Conditions = permission.Conditions
            };

            _mapper.Map(updateDto, permission);
            permission.UpdatedAt = DateTime.UtcNow;
            permission.UpdatedById = userId;

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                action: "Update",
                tableName: "DataPermission",
                recordId: id,
                userId: userId,
                personId: permission.EntityType == "Person" ? permission.EntityId : null,
                oldValues: oldValues,
                newValues: "Data permission updated",
                ipAddress: null,
                userAgent: null);

            return await GetDataPermissionByIdAsync(id) ??
                throw new InvalidOperationException("Failed to retrieve updated data permission");
        }

        public async Task<bool> WithdrawDataPermissionAsync(Guid id, WithdrawDataPermissionDto withdrawDto, Guid userId)
        {
            var permission = await _unitOfWork.DataPermissions.GetByIdAsync(id);
            if (permission == null)
                return false;

            // Note: CanWithdraw property doesn't exist in your entity, so remove this check or add the property
            // if (!permission.CanWithdraw)
            //     throw new BusinessException("This data permission cannot be withdrawn");

            permission.IsActive = false;
            permission.Reason = withdrawDto.WithdrawalReason; // Use Reason field for withdrawal reason
            permission.UpdatedAt = DateTime.UtcNow;
            permission.UpdatedById = userId;

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                action: "Update",
                tableName: "DataPermission",
                recordId: id,
                userId: userId,
                personId: permission.EntityType == "Person" ? permission.EntityId : null,
                oldValues: new { IsActive = true },
                newValues: $"Data permission withdrawn: {withdrawDto.WithdrawalReason}",
                ipAddress: null,
                userAgent: null);

            return true;
        }

        public async Task<List<DataPermissionDto>> GetDataPermissionsByPersonAsync(Guid personId)
        {
            var permissions = await _unitOfWork.DataPermissions.AsQueryable()
                .Include(dp => dp.Organization)
                .Include(dp => dp.User)
                .Where(dp => dp.EntityType == "Person" && dp.EntityId == personId)
                .OrderByDescending(dp => dp.GrantedDate)
                .ToListAsync();

            return _mapper.Map<List<DataPermissionDto>>(permissions);
        }

        public async Task<List<DataPermissionDto>> GetDataPermissionsByOrganizationAsync(Guid organizationId)
        {
            var permissions = await _unitOfWork.DataPermissions.AsQueryable()
                .Include(dp => dp.User)
                .Where(dp => dp.OrganizationId == organizationId && dp.IsActive)
                .OrderByDescending(dp => dp.GrantedDate)
                .ToListAsync();

            return _mapper.Map<List<DataPermissionDto>>(permissions);
        }

        public async Task<bool> HasPermissionAsync(Guid personId, string permissionType, List<string> dataCategories, Guid? organizationId = null, Guid? userId = null)
        {
            var query = _unitOfWork.DataPermissions.AsQueryable()
                .Where(dp => dp.EntityType == "Person" &&
                           dp.EntityId == personId &&
                           dp.Permission == permissionType &&
                           dp.IsActive &&
                           (!dp.ExpiryDate.HasValue || dp.ExpiryDate.Value > DateTime.UtcNow));

            if (organizationId.HasValue)
                query = query.Where(dp => dp.OrganizationId == organizationId.Value);

            if (userId.HasValue)
                query = query.Where(dp => dp.UserId == userId.Value);

            var permissions = await query.ToListAsync();

            foreach (var permission in permissions)
            {
                try
                {
                    if (!string.IsNullOrEmpty(permission.Conditions))
                    {
                        var conditionsDict = JsonSerializer.Deserialize<Dictionary<string, object>>(permission.Conditions);
                        if (conditionsDict != null && conditionsDict.ContainsKey("DataCategories"))
                        {
                            var permissionCategories = JsonSerializer.Deserialize<List<string>>(conditionsDict["DataCategories"].ToString() ?? "[]");
                            if (permissionCategories != null && dataCategories.All(dc => permissionCategories.Contains(dc)))
                                return true;
                        }
                    }
                }
                catch (JsonException)
                {
                    // Skip malformed JSON
                    continue;
                }
            }

            return false;
        }

        public async Task<List<DataPermissionDto>> GetExpiringPermissionsAsync(int daysAhead = 30)
        {
            var expiryDate = DateTime.UtcNow.AddDays(daysAhead);

            var permissions = await _unitOfWork.DataPermissions.AsQueryable()
                .Include(dp => dp.Organization)
                .Include(dp => dp.User)
                .Where(dp => dp.IsActive &&
                           dp.ExpiryDate.HasValue &&
                           dp.ExpiryDate.Value <= expiryDate)
                .OrderBy(dp => dp.ExpiryDate)
                .ToListAsync();

            return _mapper.Map<List<DataPermissionDto>>(permissions);
        }

        public async Task<List<DataPermissionDto>> GetPermissionsRequiringReconfirmationAsync()
        {
            // Since RequiresReconfirmation and LastReconfirmed don't exist in your entity,
            // you'll need to implement this based on your business logic
            // For now, returning permissions older than 12 months
            var reconfirmationDate = DateTime.UtcNow.AddMonths(-12);

            var permissions = await _unitOfWork.DataPermissions.AsQueryable()
                .Include(dp => dp.Organization)
                .Include(dp => dp.User)
                .Where(dp => dp.IsActive && dp.GrantedDate < reconfirmationDate)
                .OrderBy(dp => dp.GrantedDate)
                .ToListAsync();

            return _mapper.Map<List<DataPermissionDto>>(permissions);
        }

        public async Task<bool> ReconfirmPermissionAsync(Guid id, Guid userId)
        {
            var permission = await _unitOfWork.DataPermissions.GetByIdAsync(id);
            if (permission == null)
                return false;

            // Update the granted date as a form of reconfirmation
            permission.GrantedDate = DateTime.UtcNow;
            permission.UpdatedAt = DateTime.UtcNow;
            permission.UpdatedById = userId;

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                action: "Update",
                tableName: "DataPermission",
                recordId: id,
                userId: userId,
                personId: permission.EntityType == "Person" ? permission.EntityId : null,
                oldValues: null,
                newValues: "Data permission reconfirmed",
                ipAddress: null,
                userAgent: null);

            return true;
        }
    }
}