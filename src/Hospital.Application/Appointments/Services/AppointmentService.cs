using Hospital.Application.Appointments.Commands;
using Hospital.Application.Appointments.DTOs;
using Hospital.Application.Appointments.Interfaces;
using Hospital.Domain.Appointments.Entities;

namespace Hospital.Application.Appointments.Services;

public class AppointmentService
{
    private readonly IAppointmentRepository _repository;

    public AppointmentService(IAppointmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentCommand command, CancellationToken cancellationToken = default)
    {
        if (command is null)
            throw new ArgumentNullException(nameof(command));

        // 1. Create Domain Entity
        var appointment = new Appointment(
            command.PatientId,
            command.DoctorId,
            command.AppointmentDate
        );

        // 2. Persist
        await _repository.AddAsync(appointment, cancellationToken);

        // 3. Map to DTO
        return MapToDto(appointment);
    }

    private static AppointmentDto MapToDto(Appointment appointment)
    {
        return new AppointmentDto(
            appointment.Id,
            appointment.PatientId,
            appointment.DoctorId,
            appointment.AppointmentDate,
            appointment.Status,
            appointment.CreatedAt
        );
    }
}
