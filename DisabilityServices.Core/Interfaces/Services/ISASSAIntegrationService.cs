using DisabilityServices.Core.Models.External;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Interfaces.Services
{
    public interface ISASSAIntegrationService
    {
        Task<SASSAGrantStatus> CheckGrantStatusAsync(string idNumber, CancellationToken cancellationToken = default);
        Task<SASSAApplicationResult> SubmitGrantApplicationAsync(SASSAGrantApplication application, CancellationToken cancellationToken = default);
        Task SyncGrantStatusesAsync(CancellationToken cancellationToken = default);
    }

    public interface IHealthSystemIntegrationService
    {
        Task<IEnumerable<MedicalRecord>> GetMedicalRecordsAsync(string idNumber, string consentToken, CancellationToken cancellationToken = default);
        Task<IEnumerable<RehabilitationService>> GetAvailableServicesAsync(string province, string district, CancellationToken cancellationToken = default);
        Task<Appointment> BookAppointmentAsync(BookAppointmentRequest request, CancellationToken cancellationToken = default);
    }
}
