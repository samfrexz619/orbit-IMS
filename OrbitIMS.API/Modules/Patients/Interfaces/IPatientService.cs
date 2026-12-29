using OrbitIMS.API.Modules.Patients.DTOs;


namespace OrbitIMS.API.Modules.Patients.Interfaces
{
  public interface IPatientService
  {
    Task<PatientResponseDto> CreatePatientAsync(
      CreatePatientDto request
    );

    Task<PatientResponseDto?> GetPatientByIdAsync(int id);

    Task<IEnumerable<PatientResponseDto>> GetAllPatientsAsync();
  }
}

/*
cmd to ls the packages: dotnet list OrbitIMS.API package
*/