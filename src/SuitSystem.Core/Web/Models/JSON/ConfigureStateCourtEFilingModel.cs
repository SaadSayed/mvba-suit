using System.Collections.Generic;

using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class ConfigureStateCourtEFilingModel : IHaveMessage, IHaveAlert, IHaveValidation
    {
        public List<CountyListItemModel> Counties { get; set; } = new List<CountyListItemModel>();
        public int CountyId { get; set; }

        public string CountyName { get; set; }
        public string CourtDescription { get; set; }
        public EFilingConfigurationModel EFilingConfig { get; set; } = new EFilingConfigurationModel();
        public int Id { get; set; }

        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }

        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}