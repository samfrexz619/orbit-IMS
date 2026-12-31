using OrbitIMS.API.Modules.Patients.DTOs;
using OrbitIMS.API.Common.DTOs;


namespace OrbitIMS.API.Modules.Patients.Interfaces
{
  public interface IPatientService
  {
    Task<PatientResponseDto> CreatePatientAsync(
      CreatePatientDto request
    );

    Task<PatientResponseDto?> GetPatientByIdAsync(int id);

    // Task<IEnumerable<PatientResponseDto>> GetAllPatientsAsync();
    Task<PagedResponseDto<PatientResponseDto>> GetAllPatientsAsync(
    int pageNumber,
    int pageSize);

    Task<PatientResponseDto?> UpdatePatientAsync(
    int id,
    UpdatePatientDto request);

    Task<PatientResponseDto?> PatchPatientAsync(
    int id,
    PatchPatientDto request);

    Task<bool> DeletePatientAsync(int id);
  }
}

/*
cmd to ls the packages: dotnet list OrbitIMS.API package
*/