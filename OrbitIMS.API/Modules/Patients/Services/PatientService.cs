
using Microsoft.EntityFrameworkCore;
using OrbitIMS.API.Infrastructure;
using OrbitIMS.API.Modules.Patients.DTOs;
using OrbitIMS.API.Modules.Patients.Interfaces;
using OrbitIMS.API.Modules.Patients.Models;

namespace OrbitIMS.API.Modules.Patients.Services;

public class PatientService : IPatientService
{
  private readonly ApplicationDbContext _context;

  public PatientService(ApplicationDbContext context)
  {
    _context = context;
  }

  public async Task<PatientResponseDto> CreatePatientAsync(
      CreatePatientDto request)
  {
    var patient = new Patient
    {
      FirstName = request.FirstName,
      LastName = request.LastName,
      Address = request.Address
    };

    _context.Patients.Add(patient);

    await _context.SaveChangesAsync();

    return MapToResponseDto(patient);
  }

  public async Task<PatientResponseDto?> GetPatientByIdAsync(int id)
  {
    var patient = await _context.Patients
        .FirstOrDefaultAsync(p => p.Id == id);

    if (patient is null)
    {
      return null;
    }

    return MapToResponseDto(patient);
  }

  public async Task<IEnumerable<PatientResponseDto>> GetAllPatientsAsync()
  {
    var patients = await _context.Patients.ToListAsync();

    return patients.Select(MapToResponseDto);
  }

  private static PatientResponseDto MapToResponseDto(Patient patient)
  {
    return new PatientResponseDto
    {
      Id = patient.Id,
      FirstName = patient.FirstName.Trim(),
      LastName = patient.LastName.Trim(),
      Address = patient.Address.Trim(),
      CreatedAtUtc = patient.CreatedAtUtc
    };
  }
}
