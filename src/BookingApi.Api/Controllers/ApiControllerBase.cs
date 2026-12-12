using Microsoft.AspNetCore.Mvc;
using BookingApi.Api.Models;

namespace BookingApi.Api.Controllers
{
    public abstract class ApiControllerBase : ControllerBase
    {
        protected IActionResult Respond<T>(int statusCode, string message, T? data = default)
        {
            return new ObjectResult(
                new ResponseModel<T>
                {
                    StatusCode = statusCode,
                    Message = message,
                    Data = data
                }
            )
            {
                StatusCode = statusCode
            };
        }
    }
}
