using AutoMapper;
using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.DTOs.Request;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using DisabilityServices.Core.Interfaces.Repositories;
using DisabilityServices.Core.Interfaces.Services;
using DisabilityServices.Core.Models.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Services
{
    public class PersonService : IPersonService
    {
        private readonly IPersonRepository _personRepository;
        private readonly IDataPermissionRepository _dataPermissionRepository;
        private readonly IConsentService _consentService;
        private readonly IAuditService _auditService;
        private readonly IMapper _mapper;
        private readonly ILogger<PersonService> _logger;

        public PersonService(
            IPersonRepository personRepository,
            IDataPermissionRepository dataPermissionRepository,
            IConsentService consentService,
            IAuditService auditService,
            IMapper mapper,
            ILogger<PersonService> logger)
        {
            _personRepository = personRepository;
            _dataPermissionRepository = dataPermissionRepository;
            _consentService = consentService;
            _auditService = auditService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PagedResult<PersonDto>> SearchPersonsAsync(
            PersonSearchRequest request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Searching persons with term: {SearchTerm}, User: {UserId}, OrgScope: {OrgId}, WorkerScope: {WorkerId}",
                request.SearchTerm, currentUserId, request.ScopeOrganizationId, request.ScopeWorkerId);

            var persons = await _personRepository.SearchAsync(
                request.SearchTerm ?? string.Empty,
                request.Province,
                request.DisabilityType,
                request.HasActiveCases,
                request.ScopeWorkerId,
                request.ScopeOrganizationId,
                cancellationToken);

            var personsList = persons.ToList();

            // Apply pagination
            var totalCount = personsList.Count;
            var pagedPersons = personsList
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var personDtos = _mapper.Map<List<PersonDto>>(pagedPersons);

            return new PagedResult<PersonDto>
            {
                Items = personDtos,
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize
            };
        }

        public async Task<PersonDto?> GetPersonByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var person = await _personRepository.GetByIdAsync(id, cancellationToken);
            if (person == null)
                return null;

            return _mapper.Map<PersonDto>(person);
        }

        public async Task<PersonDto?> GetPersonByIdNumberAsync(string idNumber, CancellationToken cancellationToken = default)
        {
            var person = await _personRepository.GetByIdNumberAsync(idNumber, cancellationToken);
            if (person == null)
                return null;

            return _mapper.Map<PersonDto>(person);
        }

        public async Task<PersonDto> CreatePersonAsync(
            CreatePersonRequest request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Creating new person: {FirstName} {LastName}",
                request.FirstName, request.LastName);

            // Check for duplicate ID number if provided - using correct property name
            // Note: Adjust property name based on your actual CreatePersonRequest DTO
            var idNumberProperty = request.GetType().GetProperty("IdentityNumber") ?? request.GetType().GetProperty("IdNumber");
            if (idNumberProperty != null)
            {
                var idNumberValue = idNumberProperty.GetValue(request) as string;
                if (!string.IsNullOrEmpty(idNumberValue))
                {
                    try
                    {
                        var existingPerson = await _personRepository.GetByIdNumberAsync(idNumberValue, cancellationToken);
                        if (existingPerson != null)
                        {
                            throw new InvalidOperationException("A person with this ID number already exists.");
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            try
            {
                // Trim whitespace from text fields (handles data pasted from Excel)
                request.FirstName = request.FirstName?.Trim() ?? string.Empty;
                request.LastName = request.LastName?.Trim() ?? string.Empty;
                request.IdNumber = request.IdNumber?.Replace(" ", "")?.Trim();
                request.Email = request.Email?.Trim();
                request.Phone = request.Phone?.Trim();
                request.Address = request.Address?.Trim();
                request.District = request.District?.Trim();
                request.Municipality = request.Municipality?.Trim();
                request.Ward = request.Ward?.Trim();

                var person = _mapper.Map<Person>(request);
                person.CreatedById = currentUserId;
                person.UpdatedById = currentUserId;
                person.CreatedAt = DateTime.UtcNow;
                person.UpdatedAt = DateTime.UtcNow;

                // Auto-assign the creating user as the worker (admin can override)
                person.AssignedWorkerId = request.AssignedWorkerId ?? currentUserId;

                // Add disability profiles if provided
                if (request.DisabilityProfiles?.Any() == true)
                {
                    person.DisabilityProfiles = _mapper.Map<List<DisabilityProfile>>(request.DisabilityProfiles);
                    foreach (var profile in person.DisabilityProfiles)
                    {
                        profile.PersonId = person.Id;
                        profile.CreatedById = currentUserId; // Fixed: Use Guid instead of string
                        profile.UpdatedById = currentUserId; // Fixed: Use Guid instead of string
                        profile.CreatedAt = DateTime.UtcNow;
                        profile.UpdatedAt = DateTime.UtcNow;
                    }
                }

                var createdPerson = await _personRepository.AddAsync(person, cancellationToken);

                await _auditService.LogAsync(
                    "CREATE", "Persons", createdPerson.Id, currentUserId, createdPerson.Id,
                    null, createdPerson, null, null, cancellationToken);

                _logger.LogInformation("Person created successfully: {PersonId}", createdPerson.Id);

                return _mapper.Map<PersonDto>(createdPerson);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating person: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<PersonDto?> UpdatePersonAsync(
    Guid id,
    UpdatePersonRequest request,
    Guid currentUserId,
    CancellationToken cancellationToken = default)
        {
            try
            {
                // ── Step 1: Load person WITH tracking ──
                // EF Core takes a snapshot of all property values at load time.
                // We keep it tracked so change detection works via snapshot comparison.
                // DO NOT clear the change tracker or detach/reattach — that was causing
                // DbUpdateConcurrencyException because re-attaching forces re-encryption
                // of ALL properties through value converters with new random IVs.
                var existingPerson = await _personRepository.GetByIdForUpdateAsync(id, cancellationToken);
                if (existingPerson == null)
                    return null;

                _logger.LogInformation(
                    "Loaded person {PersonId} for update, Id={EntityId}",
                    id, existingPerson.Id);

                var oldValues = _mapper.Map<PersonDto>(existingPerson);

                // Trim whitespace from text fields (handles data pasted from Excel)
                request.FirstName = request.FirstName?.Trim();
                request.LastName = request.LastName?.Trim();
                request.Email = request.Email?.Trim();
                request.Phone = request.Phone?.Trim();
                request.Address = request.Address?.Trim();
                request.District = request.District?.Trim();
                request.Municipality = request.Municipality?.Trim();
                request.Ward = request.Ward?.Trim();

                // ── Step 2: Remove existing disability profiles via EF Core ──
                // RemoveRange marks them as Deleted; SaveChanges generates DELETE SQL.
                if (request.DisabilityProfiles != null)
                {
                    await _personRepository.RemoveDisabilityProfilesAsync(id, existingPerson, cancellationToken);
                }

                // ── Step 3: Map request onto the TRACKED person ──
                // AutoMapper only overwrites non-null source members (ForAllMembers condition).
                // Id, IdentityNumber, and system fields are Ignored in the mapping profile.
                // EF Core detects changes by comparing CLR values to the snapshot —
                // only truly changed columns appear in the UPDATE SET clause.
                _mapper.Map(request, existingPerson);
                existingPerson.UpdatedById = currentUserId;

                // ── Step 4: Add new disability profiles ──
                if (request.DisabilityProfiles != null && request.DisabilityProfiles.Any())
                {
                    var newProfiles = _mapper.Map<List<DisabilityProfile>>(request.DisabilityProfiles);
                    foreach (var profile in newProfiles)
                    {
                        // Reset Id so EF Core treats this as a NEW entity (Added state).
                        // BaseEntity initializes Id = Guid.NewGuid(), but when added to a
                        // TRACKED entity's navigation collection, EF Core sees the non-default
                        // key and assumes it already exists in the DB (Unchanged/Modified state).
                        // Setting Id = default signals "this is new, generate a key for me."
                        profile.Id = Guid.Empty;
                        profile.PersonId = id;
                        profile.CreatedById = currentUserId;
                        profile.UpdatedById = currentUserId;
                        profile.CreatedAt = DateTime.UtcNow;
                        profile.UpdatedAt = DateTime.UtcNow;
                        existingPerson.DisabilityProfiles.Add(profile);
                    }
                }

                // ── Step 5: Save ──
                // EF Core generates: DELETE for old profiles, UPDATE for Person
                // (only changed columns), INSERT for new profiles.
                // The UPDATE WHERE clause is just WHERE [Id] = @id (no concurrency token).
                await _personRepository.SaveChangesAsync(cancellationToken);

                await _auditService.LogAsync(
                    "UPDATE", "Persons", existingPerson.Id, currentUserId, existingPerson.Id,
                    oldValues, existingPerson, null, null, cancellationToken);

                _logger.LogInformation("Person updated successfully: {PersonId}", existingPerson.Id);
                return _mapper.Map<PersonDto>(existingPerson);
            }
            catch (DbUpdateConcurrencyException cex)
            {
                foreach (var entry in cex.Entries)
                {
                    var entityType = entry.Entity.GetType().Name;
                    _logger.LogError(
                        "Concurrency conflict on entity {EntityType}, State={State}, PK={PrimaryKey}",
                        entityType, entry.State, entry.Property("Id").CurrentValue);

                    // Log every modified property so we can see exactly what EF tried to save
                    foreach (var prop in entry.Properties.Where(p => p.IsModified))
                    {
                        _logger.LogError(
                            "  Modified: {Property} Current={Current} Original={Original}",
                            prop.Metadata.Name, prop.CurrentValue, prop.OriginalValue);
                    }
                }
                _logger.LogError(cex, "DbUpdateConcurrencyException updating person {PersonId}", id);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating person {PersonId}: {Message}", id, ex.Message);
                throw;
            }
        }

        public async Task DeletePersonAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var person = await _personRepository.GetByIdAsync(id, cancellationToken);
            if (person == null)
                return;

            await _personRepository.DeleteAsync(id, cancellationToken);

            await _auditService.LogAsync(
                "DELETE", "Persons", id, null, id,
                person, null, null, null, cancellationToken);

            _logger.LogInformation("Person deleted successfully: {PersonId}", id);
        }

        public async Task GrantDataConsentAsync(
            Guid personId,
            GrantConsentRequest request,
            Guid grantedBy,
            CancellationToken cancellationToken = default)
        {
            var person = await _personRepository.GetByIdAsync(personId, cancellationToken);
            if (person == null)
                throw new ArgumentException("Person not found", nameof(personId));

            // Create data permissions using correct entity structure
            var permissions = new List<DataPermission>();
            foreach (var permissionRequest in request.Permissions)
            {
                var permission = new DataPermission
                {
                    Id = Guid.NewGuid(),
                    UserId = permissionRequest.UserId ?? Guid.Empty, // Handle nullable UserId
                    EntityType = "Person", // Set entity type since it's required
                    EntityId = personId, // Use personId as the entity being granted permission for
                    Permission = permissionRequest.PermissionType, // Use Permission property instead of PermissionType
                    GrantedBy = grantedBy.ToString(), // Convert Guid to string as expected by entity
                    GrantedDate = DateTime.UtcNow,
                    ExpiryDate = permissionRequest.ExpiryDate,
                    OrganizationId = permissionRequest.OrganizationId,
                    IsActive = true,
                    Conditions = string.Join(",", permissionRequest.DataCategories), // Store data categories in Conditions
                    CreatedById = grantedBy,
                    UpdatedById = grantedBy,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                permissions.Add(permission);
            }

            await _consentService.GrantConsentAsync(personId, permissions, grantedBy, cancellationToken);

            _logger.LogInformation("Data consent granted for person: {PersonId} by {GrantedBy}",
                personId, grantedBy);
        }

        public async Task RevokeDataConsentAsync(
            Guid personId,
            RevokeConsentRequest request,
            Guid revokedBy,
            CancellationToken cancellationToken = default)
        {
            await _consentService.RevokeConsentAsync(personId, request.ConsentId, request.Reason, revokedBy, cancellationToken);

            _logger.LogInformation("Data consent revoked for person: {PersonId} by {RevokedBy}",
                personId, revokedBy);
        }

        public async Task<IEnumerable<PersonLookupDto>> LookupPersonsAsync(
            PersonSearchRequest request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.SearchTerm) || request.SearchTerm.Length < 2)
                return Enumerable.Empty<PersonLookupDto>();

            var persons = await _personRepository.SearchAsync(
                request.SearchTerm,
                request.Province,
                request.DisabilityType,
                request.HasActiveCases,
                request.ScopeWorkerId,
                request.ScopeOrganizationId,
                cancellationToken);

            return _mapper.Map<IEnumerable<PersonLookupDto>>(persons.Take(request.PageSize > 0 ? request.PageSize : 10));
        }

        public async Task<PersonDto?> ReassignPersonWorkerAsync(
            Guid personId,
            Guid? newWorkerId,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var person = await _personRepository.GetByIdAsync(personId, cancellationToken);
            if (person == null) return null;

            var oldWorkerId = person.AssignedWorkerId;
            person.AssignedWorkerId = newWorkerId;
            person.UpdatedById = currentUserId;
            person.UpdatedAt = DateTime.UtcNow;

            var updated = await _personRepository.UpdateAsync(person, cancellationToken);
            await _personRepository.SaveChangesAsync(cancellationToken);

            await _auditService.LogAsync(
                "REASSIGN_WORKER", "Persons", personId, currentUserId, personId,
                new { OldWorkerId = oldWorkerId }, new { NewWorkerId = newWorkerId },
                null, null, cancellationToken);

            _logger.LogInformation("Person {PersonId} reassigned from worker {OldWorker} to {NewWorker}",
                personId, oldWorkerId, newWorkerId);

            return _mapper.Map<PersonDto>(updated);
        }
    }
}
