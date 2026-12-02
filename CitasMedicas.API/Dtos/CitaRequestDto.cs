using System.ComponentModel.DataAnnotations;

namespace CitasMedicas.API.Dtos;

public class CitaRequestDto
{
    [Required(ErrorMessage = "El ID del paciente es obligatorio.")]
    public int PacienteId { get; set; }

    [Required(ErrorMessage = "El ID del médico es obligatorio.")]
    public int MedicoId { get; set; }

    [Required(ErrorMessage = "La fecha y hora de la cita son obligatorias.")]
    public DateTime FechaHora { get; set; }

    [Required(ErrorMessage = "El motivo de la cita es obligatorio.")]
    [StringLength(500, MinimumLength = 5, ErrorMessage = "El motivo debe tener entre 5 y 500 caracteres.")]
    public string Motivo { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Las observaciones no pueden superar los 1000 caracteres.")]
    public string? Observaciones { get; set; }
}
