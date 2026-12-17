using ClinicMangementSystem.DTOs.Doctors;
using ClinicMangementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController(IDoctorsService doctorsService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct = default)
        {
          var doctors=  await doctorsService.GetAllAsync(ct);
            return Ok(doctors);
        }
        [HttpGet(template:"{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<ActionResult<DoctorDto>>GetByID(int Id,CancellationToken ct = default)
        {
            var doctor=await doctorsService.GetByIdAsync(Id, ct);
            if (doctor == null) return NotFound();
            return Ok(doctor);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DoctorDto>>Create(CreateDoctorDTo doctorDTo,CancellationToken ct = default)
        {
            var doctor=await doctorsService.CreateAsync(doctorDTo, ct);
            return CreatedAtAction("GetByID", new { id = doctor.Id }, doctor);
        }
        [HttpPut(template:"{id:int}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType (StatusCodes.Status404NotFound)]
        public async Task<IActionResult>Update(int id,UpdateDoctorsDTo doctorsDTo,CancellationToken ct = default)
        {
          var res=  await doctorsService.UpdateAsync(id, doctorsDTo, ct);
            if (res == false) return NotFound();
            return NoContent();
        }
        [HttpDelete(template:"{id:int}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task< IActionResult> Delete(int id)
        {
            var res=await doctorsService.DeleteAsync(id);
            if(res == false) return NotFound();
            return NoContent();
        }
    }
}
