using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs.Request
{
    public class CreateMedines
    {
        public string name { set; get; }
        public decimal unitPrice { set; get; }
        public int stockQuantity { set; get; }
        public string unit { set; get; }

    }
}
