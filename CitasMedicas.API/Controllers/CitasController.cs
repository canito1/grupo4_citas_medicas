using CitasMedicas.API.Dtos;
using CitasMedicas.API.Interfaces;
using CitasMedicas.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace CitasMedicas.API.Controllers;

/// <summary>
/// Controlador para la gestión de Citas médicas.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CitasController : ControllerBase
{
    private readonly ICitaService _citaService;

    public CitasController(ICitaService citaService)
    {
        _citaService = citaService;
    }

    /// <summary>
    /// Obtiene todas las citas médicas registradas.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CitaResponseDto>), StatusCodes.Status200OK)]
    public IActionResult ObtenerTodas()
    {
        return Ok(_citaService.ObtenerTodas().Select(MapearRespuesta));
    }

    /// <summary>
    /// Obtiene una cita por su ID.
    /// </summary>
    /// <param name="id">ID de la cita.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CitaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult ObtenerPorId(int id)
    {
        return Ok(MapearRespuesta(_citaService.ObtenerPorId(id)));
    }

    /// <summary>
    /// Obtiene todas las citas de un paciente específico.
    /// </summary>
    /// <param name="pacienteId">ID del paciente.</param>
    [HttpGet("paciente/{pacienteId:int}")]
    [ProducesResponseType(typeof(IEnumerable<CitaResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult ObtenerPorPaciente(int pacienteId)
    {
        return Ok(_citaService.ObtenerPorPaciente(pacienteId).Select(MapearRespuesta));
    }

    /// <summary>
    /// Obtiene todas las citas de un médico específico.
    /// </summary>
    /// <param name="medicoId">ID del médico.</param>
    [HttpGet("medico/{medicoId:int}")]
    [ProducesResponseType(typeof(IEnumerable<CitaResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult ObtenerPorMedico(int medicoId)
    {
        return Ok(_citaService.ObtenerPorMedico(medicoId).Select(MapearRespuesta));
    }

    /// <summary>
    /// Agenda una nueva cita médica.
    /// </summary>
    /// <param name="cita">Datos de la cita a agendar.</param>
    [HttpPost]
    [ProducesResponseType(typeof(CitaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Crear([FromBody] CitaRequestDto cita)
    {
        var modelo = new Cita
        {
            PacienteId = cita.PacienteId,
            MedicoId = cita.MedicoId,
            FechaHora = cita.FechaHora,
            Motivo = cita.Motivo,
            Observaciones = cita.Observaciones
        };
        var creada = MapearRespuesta(_citaService.Crear(modelo));
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.Id }, creada);
    }

    /// <summary>
    /// Actualiza los datos de una cita existente.
    /// </summary>
    /// <param name="id">ID de la cita a actualizar.</param>
    /// <param name="cita">Nuevos datos de la cita.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CitaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Actualizar(int id, [FromBody] CitaRequestDto cita)
    {
        var modelo = new Cita
        {
            PacienteId = cita.PacienteId,
            MedicoId = cita.MedicoId,
            FechaHora = cita.FechaHora,
            Motivo = cita.Motivo,
            Observaciones = cita.Observaciones
        };
        return Ok(MapearRespuesta(_citaService.Actualizar(id, modelo)));
    }

    /// <summary>
    /// Cambia el estado de una cita (Programada, Confirmada, Cancelada, Completada).
    /// </summary>
    /// <param name="id">ID de la cita.</param>
    /// <param name="estado">Nuevo estado de la cita.</param>
    [HttpPatch("{id:int}/estado")]
    [ProducesResponseType(typeof(CitaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult CambiarEstado(int id, [FromBody] EstadoCita estado)
    {
        return Ok(MapearRespuesta(_citaService.CambiarEstado(id, estado)));
    }

    /// <summary>
    /// Elimina una cita por su ID.
    /// </summary>
    /// <param name="id">ID de la cita a eliminar.</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Eliminar(int id)
    {
        _citaService.Eliminar(id);
        return NoContent();
    }

    private static CitaResponseDto MapearRespuesta(Cita cita) => new()
    {
        Id = cita.Id,
        PacienteId = cita.PacienteId,
        MedicoId = cita.MedicoId,
        FechaHora = cita.FechaHora,
        Motivo = cita.Motivo,
        Estado = cita.Estado,
        Observaciones = cita.Observaciones,
        Paciente = cita.Paciente is null ? null : new PacienteResponseDto
        {
            Id = cita.Paciente.Id,
            Nombre = cita.Paciente.Nombre,
            Apellido = cita.Paciente.Apellido,
            Dni = cita.Paciente.Dni,
            Telefono = cita.Paciente.Telefono,
            Email = cita.Paciente.Email,
            FechaNacimiento = cita.Paciente.FechaNacimiento
        },
        Medico = cita.Medico is null ? null : new MedicoResponseDto
        {
            Id = cita.Medico.Id,
            Nombre = cita.Medico.Nombre,
            Apellido = cita.Medico.Apellido,
            Especialidad = cita.Medico.Especialidad,
            NumeroColegiatura = cita.Medico.NumeroColegiatura,
            Email = cita.Medico.Email
        }
    };
}
