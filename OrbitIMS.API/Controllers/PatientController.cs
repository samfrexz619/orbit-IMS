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
}

/*
dotnet run --project OrbitIMS.API --launch-profile https
*/