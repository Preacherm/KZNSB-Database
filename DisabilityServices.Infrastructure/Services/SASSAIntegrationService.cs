using DisabilityServices.Core.Enums;
using DisabilityServices.Core.Interfaces.Services;
using DisabilityServices.Core.Models.External;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DisabilityServices.Infrastructure.Services
{
    public class SASSAIntegrationService : ISASSAIntegrationService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<SASSAIntegrationService> _logger;

        public SASSAIntegrationService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<SASSAIntegrationService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<SASSAGrantStatus> CheckGrantStatusAsync(
            string idNumber,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var baseUrl = _configuration["ExternalApis:SASSA:BaseUrl"];
                var apiKey = _configuration["ExternalApis:SASSA:ApiKey"];

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("X-API-Key", apiKey);

                var response = await _httpClient.GetAsync(
                    $"{baseUrl}/disability-grants/status/{idNumber}", cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync(cancellationToken);
                    var status = JsonSerializer.Deserialize<SASSAGrantStatus>(content);

                    _logger.LogInformation("SASSA grant status retrieved for ID: {IdNumber}", idNumber);

                    return status ?? new SASSAGrantStatus { Status = GrantStatus.Unknown };
                }
                else
                {
                    _logger.LogWarning("SASSA API returned status: {StatusCode} for ID: {IdNumber}",
                        response.StatusCode, idNumber);

                    return new SASSAGrantStatus
                    {
                        Status = GrantStatus.Unknown,
                        Message = "Unable to retrieve status"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking SASSA grant status for ID: {IdNumber}", idNumber);
                return new SASSAGrantStatus { Status = GrantStatus.Unknown, Message = ex.Message };
            }
        }

        public async Task<SASSAApplicationResult> SubmitGrantApplicationAsync(
            SASSAGrantApplication application,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var baseUrl = _configuration["ExternalApis:SASSA:BaseUrl"];
                var apiKey = _configuration["ExternalApis:SASSA:ApiKey"];

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("X-API-Key", apiKey);

                var json = JsonSerializer.Serialize(application);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(
                    $"{baseUrl}/disability-grants/applications", content, cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                    var result = JsonSerializer.Deserialize<SASSAApplicationResult>(responseContent);

                    _logger.LogInformation("SASSA grant application submitted: {ApplicationNumber}",
                        result?.ApplicationNumber);

                    return result ?? new SASSAApplicationResult { Status = "Failed" };
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                    _logger.LogError("SASSA application submission failed: {Error}", errorContent);

                    return new SASSAApplicationResult
                    {
                        Status = "Failed",
                        Message = errorContent
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting SASSA grant application");
                return new SASSAApplicationResult { Status = "Failed", Message = ex.Message };
            }
        }

        public async Task SyncGrantStatusesAsync(CancellationToken cancellationToken = default)
        {
            // This would typically iterate through persons and update their grant statuses
            // For now, we'll just log that the sync was requested
            _logger.LogInformation("SASSA grant status sync requested");

            // Implementation would go here to:
            // 1. Get all persons with ID numbers
            // 2. Check their grant status with SASSA
            // 3. Update local records
            // 4. Handle rate limiting and retries

            await Task.CompletedTask;
        }
    }
}
