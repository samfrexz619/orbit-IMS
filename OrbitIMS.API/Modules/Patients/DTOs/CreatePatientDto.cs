using System.ComponentModel.DataAnnotations;


namespace OrbitIMS.API.Modules.Patients.DTOs
{
  public class CreatePatientDto
  {
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;
  }
}