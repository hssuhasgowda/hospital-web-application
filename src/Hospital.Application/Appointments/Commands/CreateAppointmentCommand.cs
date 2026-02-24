namespace Hospital.Application.Appointments.Commands;

public record CreateAppointmentCommand(Guid PatientId, Guid DoctorId, DateTime AppointmentDate);
