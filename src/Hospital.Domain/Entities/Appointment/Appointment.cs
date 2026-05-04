using System;
using System.Collections.Generic;
using System.Text;
using Hospital.Domain.Entities.Doctor;
using Hospital.Domain.Entities.Patient;

namespace Hospital.Domain.Entities.Appointment
{
    public class Appointment
    {
        public int Id { get; set; }

        public DateTime AppointmentDate { get; set; }

        public int DoctorId { get; set; }

        public Doctor.Doctor Doctor { get; set; } = default!;

        public int PatientId { get; set; }

        public Patient.Patient Patient { get; set; } = default!;
    }
}
