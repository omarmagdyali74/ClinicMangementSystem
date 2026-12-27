using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ClinicMangementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiBaseController:ControllerBase
    {
        [NonAction]
        public ModelStateDictionary ToModelState(ValidationResult result)
        {
            var modelstate = new ModelStateDictionary();
            foreach (var err in result.Errors)
            {
                modelstate.AddModelError(err.PropertyName, err.ErrorMessage);
            }
            return modelstate;
        }
       
    }
}
