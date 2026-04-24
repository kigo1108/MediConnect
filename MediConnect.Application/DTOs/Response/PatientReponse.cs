using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs.Response
{
    public class PatientReponse
    {
        public string? FullName { get;  set; }
        public DateTime? DateOfBirth { get; set; }
        public string? NationalId { get; set; }
        public string? PhoneNumber { get;set; }
        public string? sex { get; set; }
    }
}
