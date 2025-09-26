using Microsoft.AspNetCore.Diagnostics;

namespace CRUD_API_Ecommerce.Global_Exception
{
    public class ExceptionHandler 
    {
        public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {

            return ValueTask.FromResult(true);
        }
    }
}
