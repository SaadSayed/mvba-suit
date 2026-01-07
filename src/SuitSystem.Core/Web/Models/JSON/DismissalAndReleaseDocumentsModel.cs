using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DismissalAndReleaseDocumentsModel :
        IHaveInactiveDefendants,
        IHaveInactiveTracts,
        IHaveAbstractOfJudgmentRecordingInformation,
        IHaveFileDate,
        IHaveDismissDate,
        IHaveLisPendensRecordingInformation,
        IHaveNotaryCounty,
        IHaveOptionToIncludeSignature,
        IHaveSignDayMonthYear,
        IHaveSigningAttorney
    {
        public IList<DefendantAngularModel> ActiveDefendants { get; set; } = new List<DefendantAngularModel>();
        public IList<TractModel> ActiveTracts { get; set; } = new List<TractModel>();

        public string CaseDetails { get; set; }
        public IList<string> CaseDetailsForEachCase { get; set; } = new List<string>();
        public IList<DocumentGenerationStepResultModel> DocumentGenerationStepResults { get; set; } = new List<DocumentGenerationStepResultModel>();
        public DocumentSelectorModel DocumentSelectorModel { get; set; } = new DocumentSelectorModel();
        public string DocumentTypes { get; set; }
        public string DocumentsToGenerate { get; set; }
        public string Title { get; set; }
        public bool UseBlankForFileDate { get; set; }

        public string AbstractOfJudgmentRecordingInformation { get; set; }
        public DateTime? DismissDate { get; set; }
        public DateTime? FileDate { get; set; }
        public IList<int> InActiveDefendants { get; set; } = new List<int>();
        public IList<int> InActiveTracts { get; set; } = new List<int>();
        public string LisPendensRecordingInformation { get; set; }
        public string NotaryCounty { get; set; }
        public bool IncludeSignature { get; set; }
        public int? SignDay { get; set; }
        public string SignMonth { get; set; }
        public int? SignYear { get; set; }
        public int SigningAttorney { get; set; }
    }
}