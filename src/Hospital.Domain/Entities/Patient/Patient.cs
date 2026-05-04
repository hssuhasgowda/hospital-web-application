using System;
using System.Collections.Generic;
using System.Text;
using Hospital.Domain.Entities.Appointment;

namespace Hospital.Domain.Entities.Patient
{
    public class Patient
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public string PhoneNumber { get; set; } = string.Empty;

        public ICollection<Appointment.Appointment> Appointments { get; set; } = new List<Appointment.Appointment>();
    }
}
