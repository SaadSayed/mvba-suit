using System.Web;

namespace SuitSystem.Core.Web.Actions.Wrappers
{
    public interface IMvbaHttpContextWrapper
    {
        HttpResponseBase Response { get; }
    }
}