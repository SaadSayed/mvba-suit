using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IDataloadVerifyModel
    {
        string JurisdictionKey { get; set; }
        string ClientSoftwareType { get; set; }
        DropDownListModel Jurisdiction { set; }
        DropDownListModel MappingCode { set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IDataloadCodeUpdateModel
    {
        [CanBeNull, ValidationType(typeof(Common.Dataload.ClientSoftwareType))]
        string ClientSoftwareType { get; set; }
    }
}