using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Interfaces
{
    public interface IAppointmentCleanupService
    {
        Task CleanupPendingAppointmentsAsync();
    }
}
