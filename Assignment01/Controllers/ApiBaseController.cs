using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Assignment04.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ApiBaseController: ControllerBase
    {
        [NonAction]
        public ModelStateDictionary ToModelState(ValidationResult result)
        {
            var modelState = new ModelStateDictionary();
            foreach (var err in result.Errors) 
            {
                modelState.AddModelError(err.PropertyName, err.ErrorMessage);
            }
            return modelState;
        }
    }
}
