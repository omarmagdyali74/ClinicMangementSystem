using ClinicMangementSystem.DTOs.Appointments;
using ClinicMangementSystem.Entities;
using ClinicMangementSystem.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangementSystem.Controllers
{
    public class AppointmentsController(IAppointmentService _appointmentService,IValidator<CreateAppointmentDTo>validator):ApiBaseController
    {
        [HttpGet]
        
        public async Task<ActionResult<IEnumerable<Appointment>>>GetAll(int ?doctorid,DateOnly? date,CancellationToken ct = default)
        {
            var res=await _appointmentService.SearchAsync(doctorid, date, ct);
            return Ok(res);
        }
        [HttpGet(template:"{id:int}")]
        public async Task<ActionResult<Appointment>> GetById(int id,CancellationToken ct = default)
        {
            var res = await _appointmentService.GetByIdAsync(id, ct);
            return Ok(res);
        }
        [HttpPost]
        public async Task<ActionResult<AppointmentDTo>> Create(CreateAppointmentDTo appointmentDTo, CancellationToken ct = default)
        {
           var res=await validator.ValidateAsync(appointmentDTo,ct);
            if (!res.IsValid) return ValidationProblem(ToModelState(res));
            var appo = await _appointmentService.CreateAsync(appointmentDTo, ct);
            return CreatedAtAction("GetById", new { Id = appo.Id }, appo);
        }
        [HttpPost("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id,CancellationToken ct=default)
        {
          var res= await _appointmentService.CancelAsync(id, ct);
            return res?NoContent():NotFound();
        }

    }
}
