using CitasMedicas.API.Models;

namespace CitasMedicas.API.Dtos;

public class CitaResponseDto
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public int MedicoId { get; set; }
    public DateTime FechaHora { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public EstadoCita Estado { get; set; }
    public string? Observaciones { get; set; }
    public PacienteResponseDto? Paciente { get; set; }
    public MedicoResponseDto? Medico { get; set; }
}
