namespace MediConnect.Application.DTOs.Response
{
    public class MedicalResponse
    {
        public Guid id {  get; set; }
        public Guid AppointmentId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string Symptoms { get; set; } = string.Empty;
        public string Diagnosis { get; set; } = string.Empty;
        public string Prescription { get; set; } = string.Empty;

        public RecordStatus RecordStatus { get; set; }

    }
}
