using DisabilityServices.Core.Interfaces.Services;
using DisabilityServices.Core.Models.External;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DisabilityServices.Infrastructure.Services
{
    public class HealthSystemIntegrationService : IHealthSystemIntegrationService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<HealthSystemIntegrationService> _logger;

        public HealthSystemIntegrationService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<HealthSystemIntegrationService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<IEnumerable<MedicalRecord>> GetMedicalRecordsAsync(
            string idNumber,
            string consentToken,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var baseUrl = _configuration["ExternalApis:HealthSystem:BaseUrl"];
                var apiKey = _configuration["ExternalApis:HealthSystem:ApiKey"];

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
                _httpClient.DefaultRequestHeaders.Add("X-Consent-Token", consentToken);

                var response = await _httpClient.GetAsync(
                    $"{baseUrl}/medical-records/{idNumber}", cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync(cancellationToken);
                    var records = JsonSerializer.Deserialize<List<MedicalRecord>>(content);

                    _logger.LogInformation("Retrieved {Count} medical records for ID: {IdNumber}",
                        records?.Count ?? 0, idNumber);

                    return records ?? new List<MedicalRecord>();
                }
                else if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    _logger.LogWarning("Access denied to medical records for ID: {IdNumber}", idNumber);
                    return new List<MedicalRecord>();
                }
                else
                {
                    _logger.LogError("Health system API error: {StatusCode} for ID: {IdNumber}",
                        response.StatusCode, idNumber);
                    return new List<MedicalRecord>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving medical records for ID: {IdNumber}", idNumber);
                return new List<MedicalRecord>();
            }
        }

        public async Task<IEnumerable<RehabilitationService>> GetAvailableServicesAsync(
            string province,
            string district,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var baseUrl = _configuration["ExternalApis:HealthSystem:BaseUrl"];
                var apiKey = _configuration["ExternalApis:HealthSystem:ApiKey"];

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                var response = await _httpClient.GetAsync(
                    $"{baseUrl}/rehabilitation-services?province={province}&district={district}",
                    cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync(cancellationToken);
                    var services = JsonSerializer.Deserialize<List<RehabilitationService>>(content);

                    _logger.LogInformation("Retrieved {Count} rehabilitation services for {Province}, {District}",
                        services?.Count ?? 0, province, district);

                    return services ?? new List<RehabilitationService>();
                }
                else
                {
                    _logger.LogError("Health system API error: {StatusCode} for {Province}, {District}",
                        response.StatusCode, province, district);
                    return new List<RehabilitationService>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving rehabilitation services for {Province}, {District}",
                    province, district);
                return new List<RehabilitationService>();
            }
        }

        public async Task<Appointment> BookAppointmentAsync(
            BookAppointmentRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var baseUrl = _configuration["ExternalApis:HealthSystem:BaseUrl"];
                var apiKey = _configuration["ExternalApis:HealthSystem:ApiKey"];

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(
                    $"{baseUrl}/appointments", content, cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                    var appointment = JsonSerializer.Deserialize<Appointment>(responseContent);

                    _logger.LogInformation("Appointment booked: {AppointmentId} for person: {PersonId}",
                        appointment?.AppointmentId, request.PersonId);

                    return appointment ?? new Appointment { Status = "Failed" };
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                    _logger.LogError("Failed to book appointment: {Error}", errorContent);

                    return new Appointment { Status = "Failed", Notes = errorContent };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error booking appointment for person: {PersonId}", request.PersonId);
                return new Appointment { Status = "Failed", Notes = ex.Message };
            }
        }
    }
}
