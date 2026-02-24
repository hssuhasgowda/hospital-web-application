using Hospital.Domain.Appointments.Enums;

namespace Hospital.Application.Appointments.DTOs;

public record AppointmentDto(
    Guid Id,
    Guid PatientId,
    Guid DoctorId,
    DateTime AppointmentDate,
    AppointmentStatus Status,
    DateTime CreatedAt
);
