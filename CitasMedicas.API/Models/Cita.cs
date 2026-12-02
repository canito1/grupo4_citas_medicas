namespace CitasMedicas.API.Models;

/// <summary>
/// Estado posible de una cita médica.
/// </summary>
public enum EstadoCita
{
    Programada,
    Confirmada,
    Cancelada,
    Completada
}

/// <summary>
/// Representa una cita médica agendada en la clínica.
/// </summary>
public class Cita
{
    public int Id { get; set; }

    public int PacienteId { get; set; }

    public int MedicoId { get; set; }

    public DateTime FechaHora { get; set; }

    public string Motivo { get; set; } = string.Empty;

    public EstadoCita Estado { get; set; } = EstadoCita.Programada;

    public string? Observaciones { get; set; }

    // Propiedades de navegación (solo lectura, populadas por el servicio)
    public Paciente? Paciente { get; set; }
    public Medico? Medico { get; set; }
}
