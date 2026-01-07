using JetBrains.Annotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class ErrorReport
    {
        public string Url { get; set; }
        public string Data { get; set; }
        [CanBeNull]
        public string ErrorMessage { get; set; }
    }
}