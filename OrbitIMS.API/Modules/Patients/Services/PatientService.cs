
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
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
  public async Task<PatientResponseDto?> UpdatePatientAsync(
  int id, UpdatePatientDto request
)
  {
    var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.Id == id);

    if (patient is null)
    {
      return null;
    }

    patient.FirstName = request.FirstName.Trim();
    patient.LastName = request.LastName.Trim();
    patient.Address = request.Address.Trim();

    await _context.SaveChangesAsync();

    return MapToResponseDto(patient);
  }


  public async Task<PatientResponseDto?> PatchPatientAsync(
      int id,
      PatchPatientDto request)
  {
    var patient = await _context.Patients
        .FirstOrDefaultAsync(p => p.Id == id);

    if (patient is null)
    {
      return null;
    }

    if (request.FirstName.ValueKind != JsonValueKind.Undefined)
    {
      patient.FirstName = GetRequiredString(
          request.FirstName, "First name");
    }

    if (request.LastName.ValueKind != JsonValueKind.Undefined)
    {
      patient.LastName = GetRequiredString(
          request.LastName, "Last name");
    }

    if (request.Address.ValueKind != JsonValueKind.Undefined)
    {
      patient.Address = GetRequiredString(
          request.Address, "Address");
    }

    await _context.SaveChangesAsync();

    return MapToResponseDto(patient);
  }

  private static string GetRequiredString(
      JsonElement value,
      string fieldName)
  {
    if (value.ValueKind != JsonValueKind.String)
    {
      throw new ArgumentException(
          $"{fieldName} must be a non-null string.");
    }

    var result = value.GetString()?.Trim();

    if (string.IsNullOrWhiteSpace(result))
    {
      throw new ArgumentException(
          $"{fieldName} cannot be empty or whitespace.");
    }

    return result;
  }


  public async Task<bool> DeletePatientAsync(int id)
  {
    var patient = await _context.Patients
        .FirstOrDefaultAsync(p => p.Id == id);

    if (patient is null)
    {
      return false;
    }

    _context.Patients.Remove(patient);

    await _context.SaveChangesAsync();

    return true;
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
