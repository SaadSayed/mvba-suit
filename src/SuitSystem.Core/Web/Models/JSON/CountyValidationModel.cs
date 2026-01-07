using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CountyValidationModel : IHaveMessage, IHaveAlert
    {
        public string Value { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
    }
}