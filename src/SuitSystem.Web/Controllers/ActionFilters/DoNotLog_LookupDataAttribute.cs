using System;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    /// <summary>
    ///     used when the controller inherits from AuditControllerBase contains an action that we don't want to log
    /// </summary>
    public class DoNotLog_LookupDataAttribute : Attribute
    {
    }
}