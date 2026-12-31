
using Microsoft.AspNetCore.Mvc;
using OrbitIMS.API.Common.DTOs;
using OrbitIMS.API.Modules.Patients.DTOs;
using OrbitIMS.API.Modules.Patients.Interfaces;

namespace OrbitIMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientController : ControllerBase
{
  private readonly IPatientService _patientService;

  public PatientController(IPatientService patientService)
  {
    _patientService = patientService;
  }

  [HttpPost]
  public async Task<ActionResult<PatientResponseDto>> CreatePatient(
      CreatePatientDto request)
  {
    var patient = await _patientService.CreatePatientAsync(request);

    return CreatedAtAction(
        nameof(GetPatientById),
        new { id = patient.Id },
        patient
    );
  }

  [HttpGet]
  public async Task<ActionResult<PagedResponseDto<PatientResponseDto>>> GetAllPatients(
      [FromQuery] int pageNumber = 1,
      [FromQuery] int pageSize = 10)
  {
    if (pageNumber < 1)
    {
      return BadRequest(new
      {
        message = "Page number must be greater than zero."
      });
    }

    if (pageSize < 1 || pageSize > 100)
    {
      return BadRequest(new
      {
        message = "Page size must be between 1 and 100."
      });
    }

    var patients = await _patientService.GetAllPatientsAsync(
        pageNumber,
        pageSize);

    return Ok(patients);
  }

  [HttpGet("{id:int}")]
  public async Task<ActionResult<PatientResponseDto>> GetPatientById(
      int id)
  {
    var patient = await _patientService.GetPatientByIdAsync(id);

    if (patient is null)
    {
      return NotFound(new
      {
        message = $"Patient with ID {id} was not found."
      });
    }

    return Ok(patient);
  }

  [HttpPut("{id:int}")]
  public async Task<ActionResult<PatientResponseDto>> UpdatePatient(
      int id,
      UpdatePatientDto request)
  {
    var patient = await _patientService.UpdatePatientAsync(id, request);

    if (patient is null)
    {
      return NotFound(new
      {
        message = $"Patient with ID {id} was not found."
      });
    }

    return Ok(patient);
  }

  [HttpPatch("{id:int}")]
  public async Task<ActionResult<PatientResponseDto>> PatchPatient(
      int id,
      PatchPatientDto request)
  {
    try
    {
      var patient = await _patientService.PatchPatientAsync(id, request);

      if (patient is null)
      {
        return NotFound(new
        {
          message = $"Patient with ID {id} was not found."
        });
      }

      return Ok(patient);
    }
    catch (ArgumentException exception)
    {
      return BadRequest(new
      {
        message = exception.Message
      });
    }
  }

  [HttpDelete("{id:int}")]
  public async Task<IActionResult> DeletePatient(int id)
  {
    var deleted = await _patientService.DeletePatientAsync(id);

    if (!deleted)
    {
      return NotFound(new
      {
        message = $"Patient with ID {id} was not found."
      });
    }

    return NoContent();
  }
}
