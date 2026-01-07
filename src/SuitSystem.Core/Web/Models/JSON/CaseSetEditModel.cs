using System.Collections.Generic;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CaseSetEditModel : IHaveValidation, IHaveAlert
    {
        [RequiresNonNullValueForPersistence]
        public int Id { get; set; }
        public string Name { get; set; }
        public int DisplayOrderNumber { get; set; }
        public bool IsCurrent { get; set; }
        public List<SuitCaseListing> Cases { get; set; } = new List<SuitCaseListing>();
        public int CasesCount { get; set; }
        public bool CanGenerateReleaseOfLisPendensOnly { get; set; }
        public List<KeyValue> OtherWorkingSetsToAdd { get; set; } = new List<KeyValue>();
        public KeyValue SelectedWorkingSetToAdd { get; set; } = new KeyValue();
        public bool HasSelectedWorkingSetToAdd { get; set; }
        public ShareWorkingSetsWithUserModel ShareWorkingSetsWithUser { get; set; } = new ShareWorkingSetsWithUserModel();
        public bool SharedWorkingSet { get; set; }
        public string EntityType { get; set; }
        public WorkingSetDetailsModel WorkingSet { get; set; } = new WorkingSetDetailsModel();
        public EntitySortModel CaseOrder { get; set; }
        public string CurrentlySharedWith { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; }
        public string ClassName { get; set; }
    }

    public class WorkingSetUpdateTaxModel : IHaveAlert
    {
        [RequiresNonNullValueForPersistence]
        public int Id { get; set; }
        public string Name { get; set; }
        public List<CasePropertyAccountTaxUpdateAngularModel> Cases { get; set; } = new List<CasePropertyAccountTaxUpdateAngularModel>();
        public int CaseCount { get; set; }
        public int WorkingSetId { get; set; }
        public bool CanUpdateTaxes { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}