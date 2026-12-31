
using System.Text.Json;

namespace OrbitIMS.API.Modules.Patients.DTOs;

public class PatchPatientDto
{
  public JsonElement FirstName { get; set; }

  public JsonElement LastName { get; set; }

  public JsonElement Address { get; set; }
}
