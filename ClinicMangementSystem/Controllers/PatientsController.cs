using ClinicMangementSystem.DTOs.Patients;
using ClinicMangementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController(IPatientService patientService): ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<PatientDTO>>> GetAll(CancellationToken ct = default)
        {
            var patients = await patientService.GetAllAsync(ct);
            if (patients == null || !patients.Any())
            {
                return NotFound();
            }
            return Ok(patients);
        }
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDTO>> GetById(int id, CancellationToken ct = default)
        {
            var patient = await patientService.GetByIdAsync(id, ct);
            if (patient == null)
            {
                return NotFound();
            }
            return Ok(patient);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PatientDTO>> Create(CreatePatientDTO patientDTo, CancellationToken ct = default)
        {
            var createdPatient = await patientService.CreateAsync(patientDTo, ct);
            return CreatedAtAction(nameof(GetById), new { id = createdPatient.Id }, createdPatient);
        }
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Update(int id, UpdatePatientDTO patientDTo, CancellationToken ct = default)
        {
            var updatedPatient = await patientService.UpdateAsync(id, patientDTo, ct);
            if (updatedPatient == false)
            {
                return NotFound();
            }
            return NoContent();
        }
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var deleted = await patientService.DeleteAsync(id, ct);
            if (deleted == false)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
