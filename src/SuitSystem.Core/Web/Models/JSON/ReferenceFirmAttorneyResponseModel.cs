using System.Diagnostics.CodeAnalysis;

namespace SuitSystem.Core.Web.Models.JSON
{
    public interface IReferenceFirmAttorneyResponseModel
    {
        string Name { get; set; }
        string BarNumber { get; set; }
        string EmailAddress { get; set; }
        bool Inactive { get; set; }
        string SelectedFirm { get; set; }
        string SelectedFirmLocation { get; set; }
    }

    [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class ReferenceFirmAttorneyResponseModel : IReferenceFirmAttorneyResponseModel
    {
        public string Name { get; set; }
        public string BarNumber { get; set; }
        public string EmailAddress { get; set; }
        public bool Inactive { get; set; }
        public string SelectedFirm { get; set; }
        public string SelectedFirmLocation { get; set; }
    }
}