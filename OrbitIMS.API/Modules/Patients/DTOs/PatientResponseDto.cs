


namespace OrbitIMS.API.Modules.Patients.DTOs
{
  public class PatientResponseDto
  {
    public int Id { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

  }
}