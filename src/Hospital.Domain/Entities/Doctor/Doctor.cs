using System;
using System.Collections.Generic;
using System.Text;
using Hospital.Domain.Entities.Appointment;

namespace Hospital.Domain.Entities.Doctor
{
    public class Doctor
    {
        public int Id { get; set; }

        public string DoctorCode { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public string Designation { get; set; } = string.Empty;

        public string Qualification { get; set; } = string.Empty;

        public int ExperienceYears { get; set; }

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public DateTime DateOfJoining { get; set; }

        public string ProfileImageUrl { get; set; } = string.Empty;

        public string About { get; set; } = string.Empty;

        public bool IsAvailableForConsultation { get; set; } = true;

        public bool IsActive { get; set; } = true;

        public ICollection<Appointment.Appointment> Appointments { get; set; }
            = new List<Appointment.Appointment>();
    }
}
