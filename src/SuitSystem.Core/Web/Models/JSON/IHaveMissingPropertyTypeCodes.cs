using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]

    public interface IHaveMissingPropertyTypeCodes
    {
        IList<CodeWithMappingOptionsModel> MissingPropertyTypeCodes { get; set; }
    }
}