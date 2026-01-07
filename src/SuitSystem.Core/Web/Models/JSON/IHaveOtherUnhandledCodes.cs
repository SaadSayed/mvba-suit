using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]

    public interface IHaveOtherUnhandledCodes
    {
        [CanBeNull, ValidationType(typeof(ClientSoftwareType))]
        string ClientSoftwareType { get; set; }
        IList<CodeWithMappingOptionsModel> OtherUnhandledCodes { get; set; }
    }
}