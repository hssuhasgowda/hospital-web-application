using Hospital.Domain.Appointments.Enums;
using Hospital.Domain.Appointments.Events;
using Hospital.Domain.SharedKernel;

namespace Hospital.Domain.Appointments.Entities;

public class Appointment : BaseEntity
{
    public Guid PatientId { get; private set; }
    public Guid DoctorId { get; private set; }
    public DateTime AppointmentDate { get; private set; }
    public AppointmentStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // Private constructor for persistence mechanisms (if needed later)
    private Appointment() { }

    public Appointment(Guid patientId, Guid doctorId, DateTime appointmentDate)
    {
        if (patientId == Guid.Empty)
            throw new ArgumentException("PatientId cannot be empty.", nameof(patientId));
        
        if (doctorId == Guid.Empty)
            throw new ArgumentException("DoctorId cannot be empty.", nameof(doctorId));

        if (appointmentDate <= DateTime.UtcNow)
            throw new ArgumentException("Appointment date cannot be in the past.", nameof(appointmentDate));

        PatientId = patientId;
        DoctorId = doctorId;
        AppointmentDate = appointmentDate;
        Status = AppointmentStatus.Pending;
        CreatedAt = DateTime.UtcNow;

        AddDomainEvent(new AppointmentCreatedEvent(Id));
    }

    public void Confirm()
    {
        if (Status != AppointmentStatus.Pending)
            throw new InvalidOperationException("Only pending appointments can be confirmed.");

        Status = AppointmentStatus.Confirmed;
    }

    public void Cancel()
    {
        if (Status == AppointmentStatus.Cancelled)
            throw new InvalidOperationException("Appointment is already cancelled.");

        if (Status == AppointmentStatus.Completed)
            throw new InvalidOperationException("Cannot cancel a completed appointment.");

        Status = AppointmentStatus.Cancelled;
    }

    public void Complete()
    {
        if (Status != AppointmentStatus.Confirmed)
            throw new InvalidOperationException("Only confirmed appointments can be completed.");

        Status = AppointmentStatus.Completed;
    }
}
