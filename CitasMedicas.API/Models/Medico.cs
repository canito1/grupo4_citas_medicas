namespace CitasMedicas.API.Models;

/// <summary>
/// Representa un médico registrado en la clínica.
/// </summary>
public class Medico
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Apellido { get; set; } = string.Empty;

    public string Especialidad { get; set; } = string.Empty;

    public string NumeroColegiatura { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}
