namespace MediConnect.Application.DTOs.Response
{
    public class MedicalResponse
    {
        public Guid id { get; set; }
        public Guid AppointmentId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string Symptoms { get; set; } = string.Empty;
        public string Diagnosis { get; set; } = string.Empty;
        public RecordStatus RecordStatus { get; set; }

        public List<MedicineItemResponse> Medicines { get; set; } = new();
        public List<AttachmentItemResponse> Attachments { get; set; } = new();

        public class MedicineItemResponse
        {
            public string MedicineName { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public string Instructions { get; set; } = string.Empty;
        }

        public class AttachmentItemResponse
        {
            public string? FileUrl { get; set; }
            public string? Description { get; set; }
        }
    }
}