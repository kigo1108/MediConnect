using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace MediConnect.Application.DTOs.Request
{
    public class UpdatePatientProfileRequest
    {
        public DateTime date {  get; set; }
        public string? nationalId {  get; set; }
        public string? phoneNumber {  get; set; }
        public bool? isMale { get; set; }
    }
}
