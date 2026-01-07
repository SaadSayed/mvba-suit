using System.Web;

namespace SuitSystem.Core.Web.Actions.Wrappers
{
    public class MvbaHttpContextWrapper
    {
        private readonly HttpContextBase _httpContext;

        [System.Diagnostics.DebuggerStepThrough]
        public MvbaHttpContextWrapper(HttpContextBase httpContext)
        {
            _httpContext = httpContext;
        }

        public HttpResponseBase Response => _httpContext.Response;
    }
}