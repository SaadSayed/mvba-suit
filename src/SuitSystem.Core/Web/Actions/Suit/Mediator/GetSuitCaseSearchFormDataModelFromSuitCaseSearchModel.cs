using System;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetSuitCaseSearchFormDataModelFromSuitCaseSearchModel : RequestHandler<GetSuitCaseSearchFormDataModelFromSuitCaseSearchModel.Request, CaseSearchFormData>
    {
        private static CaseSearchFormData Get(SuitCaseSearchModel searchModel)
        {
            var formData = new CaseSearchFormData
            {
                SuitTypes = searchModel.SuitTypes.Where(x => x.Selected).Select(x => x.Value).ToList().CombineAsEnglishSentence(),
                Jurisdictions = searchModel.Jurisdictions.SelectedValues.Select(x => x.Value).ToList().CombineAsEnglishSentence(),
                Counties = searchModel.Counties.SelectedValues.Select(x => x.Value).ToList().CombineAsEnglishSentence(),
                Courts = searchModel.Courts.SelectedValues.Select(x => x.Value).ToList().CombineAsEnglishSentence(),
                CaseStatus = searchModel.CaseStatus.SelectedValues.Select(x => x.Key).ToList().CombineAsEnglishSentence(),
                JudgmentTypes = searchModel.JudgmentTypes.Where(x => x.Selected).Select(x => x.Key).ToList().CombineAsEnglishSentence(),
                IsCaseListReport = searchModel.ReportType == nameof(SuitCaseSearchModel.CaseList),
                ShouldBeDeleted = searchModel.ShouldBeDeleted,
                ServiceTypes = searchModel.ServiceTypes.SelectedValues.Select(x => x.Key).ToList().CombineAsEnglishSentence(),
                Outcomes = searchModel.OutcomeTypes.SelectedValues.Select(x => x.Key).ToList().CombineAsEnglishSentence(),
                SortBy = searchModel.SortBy1?.Value,
                IncludeAccountNumbers = searchModel.IncludeAccountNumbers,
                CitationDateRange = GetDateRange(searchModel.CitationDateRangeFrom, searchModel.CitationDateRangeTo),
                CreateDateRange = GetDateRange(searchModel.CreateDateRangeFrom, searchModel.CreateDateRangeTo),
                FilingDateRange = GetDateRange(searchModel.FilingDateRangeFrom, searchModel.FilingDateRangeTo),
                JudgmentDate = GetDateRange(searchModel.JudgmentDateRangeFrom, searchModel.JudgmentDateRangeTo)
            };
            formData.HasJudgmentDate = !string.IsNullOrEmpty(formData.JudgmentDate);
            return formData;
        }

        private static string GetDateRange(DateTime? from, DateTime? to)
        {
            string result = null;

            if (from.HasValue)
            {
                result = from.DisplayAs_9_23_1976();
            }

            if (from.HasValue)
            {
                result = $" to {to.DisplayAs_9_23_1976()}";
            }

            return result;
        }

        protected override CaseSearchFormData Handle(Request request)
        {
            return Get(request.Model);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<CaseSearchFormData>
        {
            public Request(SuitCaseSearchModel model)
            {
                Model = model;
            }

            public SuitCaseSearchModel Model { get; }
        }
    }
}