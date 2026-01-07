using System.Collections.Generic;
using System.Diagnostics;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DocumentGenerationDetailsReactModel : BaseJsonEditModel
    {
        [DebuggerStepThrough]
        public DocumentGenerationDetailsReactModel()
        {
            Documents = new List<string>();
        }

        public bool HasSigningAttorney { get; set; }
        [RequiresNonNullValueForPersistence]
        public SemanticDropDownListModel SigningAttorney { get; set; }
        public string SelectedSigningAttorney { get; set; }

        public bool HasSignDayMonthYear { get; set; }
        public SelectDate SignDate { get; set; }
        public string ControlNumber { get; set; }
        public List<string> Documents { get; set; }
    }
}