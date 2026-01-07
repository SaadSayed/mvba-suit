using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class CommonCoPlaintiffModel : CommonCoPlaintiffListItemModel
    {
        public CommonCoPlaintiffModel()
        {
            Address = new ReactUsAddressModel();
            AmountTypes = new List<CoPlaintiffAmountTypeModel>();
            ContactPersonName = "";
            ContactPersonTitle = "";
            CountyIds = new List<string>();
            JudgmentLanguage = "";
            PetitionLanguage = "";
            ScheduleDisplay = new KeyAndDescriptionReactModel("", "");
        }

        [TsNotNull, NotNull]
        public IList<CoPlaintiffAmountTypeModel> AmountTypes { get; set; }
        [TsNotNull, NotNull]
        public string ContactPersonTitle { get; set; }
        public bool IncludeInJudgment { get; set; }
        public bool IncludeInLetters { get; set; }
        public bool IncludeInPetition { get; set; }
        [TsNotNull, NotNull]
        public string JudgmentLanguage { get; set; }
        [TsNotNull, NotNull]
        public string PetitionLanguage { get; set; }
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel ScheduleDisplay { get; set; }
        public bool CanDownloadLabel { get; set; }
    }
}