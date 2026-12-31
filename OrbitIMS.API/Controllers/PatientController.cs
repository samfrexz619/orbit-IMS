using Microsoft.AspNetCore.Mvc;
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
  public async Task<ActionResult<IEnumerable<PatientResponseDto>>> GetAllPatients()
  {
    var patients = await _patientService.GetAllPatientsAsync();

    return Ok(patients);
  }

  [HttpGet("{id:int}")]
  public async Task<ActionResult<PatientResponseDto>> GetPatientById(int id)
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

/*
dotnet run --project OrbitIMS.API --launch-profile https
*/