using Hospital.Domain.SharedKernel;

namespace Hospital.Domain.Appointments.Events;

public record AppointmentCreatedEvent(Guid AppointmentId) : IDomainEvent;
