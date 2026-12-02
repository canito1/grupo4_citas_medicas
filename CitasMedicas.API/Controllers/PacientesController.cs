using CitasMedicas.API.Interfaces;
using CitasMedicas.API.Dtos;
using CitasMedicas.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace CitasMedicas.API.Controllers;

/// <summary>
/// Controlador para la gestión de Pacientes.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PacientesController : ControllerBase
{
    private readonly IPacienteService _pacienteService;

    public PacientesController(IPacienteService pacienteService)
    {
        _pacienteService = pacienteService;
    }

    /// <summary>
    /// Obtiene todos los pacientes registrados.
    /// </summary>
    /// <returns>Lista de pacientes.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PacienteResponseDto>), StatusCodes.Status200OK)]
    public IActionResult ObtenerTodos()
    {
        var pacientes = _pacienteService.ObtenerTodos().Select(paciente => new PacienteResponseDto
        {
            Id = paciente.Id,
            Nombre = paciente.Nombre,
            Apellido = paciente.Apellido,
            Dni = paciente.Dni,
            Telefono = paciente.Telefono,
            Email = paciente.Email,
            FechaNacimiento = paciente.FechaNacimiento
        });
        return Ok(pacientes);
    }

    /// <summary>
    /// Obtiene un paciente por su ID.
    /// </summary>
    /// <param name="id">ID del paciente.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PacienteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult ObtenerPorId(int id)
    {
        var modelo = _pacienteService.ObtenerPorId(id);
        var paciente = new PacienteResponseDto
        {
            Id = modelo.Id,
            Nombre = modelo.Nombre,
            Apellido = modelo.Apellido,
            Dni = modelo.Dni,
            Telefono = modelo.Telefono,
            Email = modelo.Email,
            FechaNacimiento = modelo.FechaNacimiento
        };
        return Ok(paciente);
    }

    /// <summary>
    /// Registra un nuevo paciente.
    /// </summary>
    /// <param name="paciente">Datos del paciente a registrar.</param>
    [HttpPost]
    [ProducesResponseType(typeof(PacienteResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Crear([FromBody] PacienteRequestDto paciente)
    {
        var modelo = new Paciente
        {
            Nombre = paciente.Nombre,
            Apellido = paciente.Apellido,
            Dni = paciente.Dni,
            Telefono = paciente.Telefono,
            Email = paciente.Email,
            FechaNacimiento = paciente.FechaNacimiento
        };
        var creadoModelo = _pacienteService.Crear(modelo);
        var creado = new PacienteResponseDto
        {
            Id = creadoModelo.Id,
            Nombre = creadoModelo.Nombre,
            Apellido = creadoModelo.Apellido,
            Dni = creadoModelo.Dni,
            Telefono = creadoModelo.Telefono,
            Email = creadoModelo.Email,
            FechaNacimiento = creadoModelo.FechaNacimiento
        };
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    /// <summary>
    /// Actualiza los datos de un paciente existente.
    /// </summary>
    /// <param name="id">ID del paciente a actualizar.</param>
    /// <param name="paciente">Nuevos datos del paciente.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(PacienteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Actualizar(int id, [FromBody] PacienteRequestDto paciente)
    {
        var modelo = new Paciente
        {
            Nombre = paciente.Nombre,
            Apellido = paciente.Apellido,
            Dni = paciente.Dni,
            Telefono = paciente.Telefono,
            Email = paciente.Email,
            FechaNacimiento = paciente.FechaNacimiento
        };
        var actualizadoModelo = _pacienteService.Actualizar(id, modelo);
        var actualizado = new PacienteResponseDto
        {
            Id = actualizadoModelo.Id,
            Nombre = actualizadoModelo.Nombre,
            Apellido = actualizadoModelo.Apellido,
            Dni = actualizadoModelo.Dni,
            Telefono = actualizadoModelo.Telefono,
            Email = actualizadoModelo.Email,
            FechaNacimiento = actualizadoModelo.FechaNacimiento
        };
        return Ok(actualizado);
    }

    /// <summary>
    /// Elimina un paciente por su ID.
    /// </summary>
    /// <param name="id">ID del paciente a eliminar.</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Eliminar(int id)
    {
        _pacienteService.Eliminar(id);
        return NoContent();
    }
}
