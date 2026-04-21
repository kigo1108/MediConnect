using MediConnect.Application.DTOs.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Interfaces
{
    public interface IInvoiceService
    {
        Task<List<InvoiceResponse>> GetInvoicesByPatientAsync(Guid patientId, bool onlyUnpaid = false);
        Task<bool> ConfirmPaymentAsync(Guid invoiceId);
        Task<bool> RequestPaymentAsync(Guid invoiceId);
        Task<List<InvoiceResponse>> GetPendingInvoicesAsync();
    }
}
