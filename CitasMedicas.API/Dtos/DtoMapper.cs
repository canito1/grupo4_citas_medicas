using CitasMedicas.API.Models;

namespace CitasMedicas.API.Dtos;

public static class DtoMapper
{
    public static Paciente ToModel(this PacienteRequestDto dto) => new()
    {
        Nombre = dto.Nombre,
        Apellido = dto.Apellido,
        Dni = dto.Dni,
        Telefono = dto.Telefono,
        Email = dto.Email,
        FechaNacimiento = dto.FechaNacimiento
    };

    public static PacienteResponseDto ToDto(this Paciente paciente) => new()
    {
        Id = paciente.Id,
        Nombre = paciente.Nombre,
        Apellido = paciente.Apellido,
        Dni = paciente.Dni,
        Telefono = paciente.Telefono,
        Email = paciente.Email,
        FechaNacimiento = paciente.FechaNacimiento
    };

    public static Medico ToModel(this MedicoRequestDto dto) => new()
    {
        Nombre = dto.Nombre,
        Apellido = dto.Apellido,
        Especialidad = dto.Especialidad,
        NumeroColegiatura = dto.NumeroColegiatura,
        Email = dto.Email
    };

    public static MedicoResponseDto ToDto(this Medico medico) => new()
    {
        Id = medico.Id,
        Nombre = medico.Nombre,
        Apellido = medico.Apellido,
        Especialidad = medico.Especialidad,
        NumeroColegiatura = medico.NumeroColegiatura,
        Email = medico.Email
    };

    public static Cita ToModel(this CitaRequestDto dto) => new()
    {
        PacienteId = dto.PacienteId,
        MedicoId = dto.MedicoId,
        FechaHora = dto.FechaHora,
        Motivo = dto.Motivo,
        Observaciones = dto.Observaciones
    };

    public static CitaResponseDto ToDto(this Cita cita) => new()
    {
        Id = cita.Id,
        PacienteId = cita.PacienteId,
        MedicoId = cita.MedicoId,
        FechaHora = cita.FechaHora,
        Motivo = cita.Motivo,
        Estado = cita.Estado,
        Observaciones = cita.Observaciones,
        Paciente = cita.Paciente?.ToDto(),
        Medico = cita.Medico?.ToDto()
    };
}
