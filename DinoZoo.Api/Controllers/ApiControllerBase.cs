using DinoZoo.Api.Common;
using Microsoft.AspNetCore.Mvc;

namespace DinoZoo.Api.Controllers
{
    public abstract class ApiControllerBase : ControllerBase
    {
        protected IActionResult TratarErro(TipoErro? tipo, string? msg)
        {
            return tipo switch
            {
                TipoErro.Validacao => BadRequest(msg),
                TipoErro.NaoEncontrado => NotFound(msg),
                TipoErro.Conflito => Conflict(msg),
                _ => StatusCode(500)
            };
        }
    }
}
