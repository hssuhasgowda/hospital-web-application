using System;
using System.Collections.Generic;
using System.Text;
using Hospital.Domain.Entities.Appointment;

namespace Hospital.Domain.Entities.Doctor
{
    public class Doctor
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Specialization { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public ICollection<Appointment.Appointment> Appointments { get; set; } = new List<Appointment.Appointment>();
    }
}
