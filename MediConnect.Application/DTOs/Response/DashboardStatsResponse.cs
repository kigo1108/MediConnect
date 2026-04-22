using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs.Response
{
    public class DashboardStatsResponse
    {
        public int TotalPatients { get; set; }
        public int TotalDoctors { get; set; }
        public int TodayAppointments { get; set; }
        public int PendingAppointments { get; set; }
        public decimal TodayRevenue { get; set; }
        public decimal Last7DaysRevenue { get; set; }
        public decimal TotalRevenue { get; set; }

        // Dữ liệu biểu đồ cột (Lịch khám 7 ngày qua)
        public List<ChartData> AppointmentsLast7Days { get; set; } = new();

        // Dữ liệu biểu đồ tròn (Tỷ lệ đặt lịch theo khoa)
        public List<ChartData> AppointmentsByDepartment { get; set; } = new();
    }
    public class ChartData
    {
        public string Label { get; set; }
        public int Value { get; set; }
    }
}
