using ClinicMangementSystem.DTOs.Clinics;
using ClinicMangementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicsController(IClinicService clinicService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct = default)
        {
            var result = await clinicService.GetAllAsync(ct);
            return Ok(result);
        }
        [HttpGet (template:"{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<ActionResult<ClinicDto>> GetClinicByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic=await clinicService.GetByIdAsync(id,ct);
            if (clinic is null) return NotFound();
            return Ok(clinic);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public async Task<ActionResult<ClinicDto>>Create(CreateClinicDTo createClinic,CancellationToken ct = default)
        {
            var res=await clinicService.CreateAsync(createClinic, ct);
            return CreatedAtAction("GetClinicByIdAsync", new { id = res.Id },res);
        }
        [HttpPut(template:"{id:int}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<IActionResult> Update(int id,UpdateClinicDTo updateClinic,CancellationToken ct = default)
        {
            var res = await clinicService.UpdateAsync(id, updateClinic, ct);
            if (res == false) return NotFound();
            return NoContent();
        }
        [HttpDelete(template: "{id:int}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var res = await clinicService.DeleteAsync(id, ct);
            if (res == false) return NotFound();
            return NoContent();
        }
        [HttpPatch(template: "{id:int}/Status")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<IActionResult> updatestatus(int id,UpdateClinicStatusDTo updateClinicStatus, CancellationToken ct = default)
        {
            var res = await clinicService.ChangeStatusAsync(id,updateClinicStatus, ct);
            if (res == false) return NotFound();
            return NoContent();
        }
    }
}
