using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Domain.Entities
{
    public class MedicalRecordAttachment
    {
        public Guid Id { get; private set; }
        public Guid MedicalRecordId { get; private set; }
        public string? FileUrl { get; private set; }
        public string? Description { get; private set; }

        public MedicalRecordAttachment(Guid medicalRecordId, string? fileUrl, string? description)
        {
            if (medicalRecordId == Guid.Empty) throw new ArgumentException("MedicalRecordId không hợp lệ.");
            Id = Guid.NewGuid();
            MedicalRecordId = medicalRecordId;
            FileUrl = fileUrl;
            Description = description;
        }
    }
}
