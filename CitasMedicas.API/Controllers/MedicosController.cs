using CitasMedicas.API.Interfaces;
using CitasMedicas.API.Dtos;
using CitasMedicas.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace CitasMedicas.API.Controllers;

/// <summary>
/// Controlador para la gestión de Médicos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MedicosController : ControllerBase
{
    private readonly IMedicoService _medicoService;

    public MedicosController(IMedicoService medicoService)
    {
        _medicoService = medicoService;
    }

    /// <summary>
    /// Obtiene todos los médicos registrados.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<MedicoResponseDto>), StatusCodes.Status200OK)]
    public IActionResult ObtenerTodos()
    {
        var medicos = _medicoService.ObtenerTodos().Select(medico => new MedicoResponseDto
        {
            Id = medico.Id,
            Nombre = medico.Nombre,
            Apellido = medico.Apellido,
            Especialidad = medico.Especialidad,
            NumeroColegiatura = medico.NumeroColegiatura,
            Email = medico.Email
        });
        return Ok(medicos);
    }

    /// <summary>
    /// Obtiene un médico por su ID.
    /// </summary>
    /// <param name="id">ID del médico.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(MedicoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult ObtenerPorId(int id)
    {
        var modelo = _medicoService.ObtenerPorId(id);
        var medico = new MedicoResponseDto
        {
            Id = modelo.Id,
            Nombre = modelo.Nombre,
            Apellido = modelo.Apellido,
            Especialidad = modelo.Especialidad,
            NumeroColegiatura = modelo.NumeroColegiatura,
            Email = modelo.Email
        };
        return Ok(medico);
    }

    /// <summary>
    /// Registra un nuevo médico.
    /// </summary>
    /// <param name="medico">Datos del médico a registrar.</param>
    [HttpPost]
    [ProducesResponseType(typeof(MedicoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Crear([FromBody] MedicoRequestDto medico)
    {
        var modelo = new Medico
        {
            Nombre = medico.Nombre,
            Apellido = medico.Apellido,
            Especialidad = medico.Especialidad,
            NumeroColegiatura = medico.NumeroColegiatura,
            Email = medico.Email
        };
        var creadoModelo = _medicoService.Crear(modelo);
        var creado = new MedicoResponseDto
        {
            Id = creadoModelo.Id,
            Nombre = creadoModelo.Nombre,
            Apellido = creadoModelo.Apellido,
            Especialidad = creadoModelo.Especialidad,
            NumeroColegiatura = creadoModelo.NumeroColegiatura,
            Email = creadoModelo.Email
        };
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    /// <summary>
    /// Actualiza los datos de un médico existente.
    /// </summary>
    /// <param name="id">ID del médico a actualizar.</param>
    /// <param name="medico">Nuevos datos del médico.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(MedicoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Actualizar(int id, [FromBody] MedicoRequestDto medico)
    {
        var modelo = new Medico
        {
            Nombre = medico.Nombre,
            Apellido = medico.Apellido,
            Especialidad = medico.Especialidad,
            NumeroColegiatura = medico.NumeroColegiatura,
            Email = medico.Email
        };
        var actualizadoModelo = _medicoService.Actualizar(id, modelo);
        var actualizado = new MedicoResponseDto
        {
            Id = actualizadoModelo.Id,
            Nombre = actualizadoModelo.Nombre,
            Apellido = actualizadoModelo.Apellido,
            Especialidad = actualizadoModelo.Especialidad,
            NumeroColegiatura = actualizadoModelo.NumeroColegiatura,
            Email = actualizadoModelo.Email
        };
        return Ok(actualizado);
    }

    /// <summary>
    /// Elimina un médico por su ID.
    /// </summary>
    /// <param name="id">ID del médico a eliminar.</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Eliminar(int id)
    {
        _medicoService.Eliminar(id);
        return NoContent();
    }
}
