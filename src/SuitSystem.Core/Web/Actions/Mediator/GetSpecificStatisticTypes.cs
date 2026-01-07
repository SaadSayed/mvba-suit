using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.Converters.Common;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetSpecificStatisticTypes : RequestHandler<GetSpecificStatisticTypes.Request, SpecificStatisticTypes>
    {
        private readonly IDropDownListValueService _dropDropDownListValueService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSpecificStatisticTypes(
            IDropDownListValueService dropDropDownListValueService)
        {
            _dropDropDownListValueService = dropDropDownListValueService;
        }

        private SpecificStatisticTypes Get()
        {
            var suitDocumentTypesToIgnore = DefendantPerCaseEventTypeSuitStatisticWhereClause.NonLetterDocuments
                .Where(x => !(x.IncludeDocumentTypes is null || x.IncludeDocumentTypes.Count == 0))
                .SelectMany(x => x.IncludeDocumentTypes)
                .Distinct()
                .ToList();
            var specificStatisticTypes = new SpecificStatisticTypes();
            specificStatisticTypes.SuitStatusTypes = DefendantPerCaseEventTypeSuitStatisticWhereClause.CaseEvents.OrderBy(x => x.StatisticDisplayOrderNumber).Select(x => new KeyValue(x.Key, x.Description)).ToList();
            specificStatisticTypes.SuitDocumentTypes = DefendantPerCaseEventTypeSuitStatisticWhereClause.NonLetterDocuments
                .Where(x=>x.InterfaceTypesOfStepsToPerformInOrder.Contains(typeof(IStatisticForNonLetterRecordStep)) || 
                          x.InterfaceTypesOfStepsToPerformInOrder.Contains(typeof(IStatisticForLetterRecordStep)))
                .Except(suitDocumentTypesToIgnore)
                .OrderBy(x => x.Description)
                .Select(GetDocumentTypesDropDownList.GetItem)
                .ToKeyValue()
                .ToList();
            specificStatisticTypes.SuitLetterTypes = DefendantPerCaseEventTypeSuitStatisticWhereClause.LetterDocuments.Where(x => x.InterfaceTypesOfStepsToPerformInOrder.Contains(typeof(IStatisticForNonLetterRecordStep)) || x.InterfaceTypesOfStepsToPerformInOrder.Contains(typeof(IStatisticForLetterRecordStep))).OrderBy(x => x.StatisticDisplayOrderNumber).ThenBy(x => x.Description).Select(GetDocumentTypesDropDownList.GetItem).ToKeyValue().ToList();
            specificStatisticTypes.BankruptcyDocumentTypes = BankruptcyByReportTypeStatisticWhereClause.Documents.Where(x => x.InterfaceTypesOfStepsToPerformInOrder.Contains(typeof(IStatisticForBankruptcyRecordStep))).OrderBy(x => x.StatisticDisplayOrderNumber).Select(GetDocumentTypesDropDownList.GetItem).ToKeyValue().ToList();
            specificStatisticTypes.BankruptcyStatusTypes = GetBankruptcyStatisticStatusTypesOrderedByDisplayOrderNumber().Select(x => new KeyValue(x.Description, x.Description)).ToList();
            specificStatisticTypes.LetterTemplateTypes = _dropDropDownListValueService.GetLetterTemplatesOrderedByActiveThenByDisplayOrderNumber().ToKeyValuesMarkInactive().ToList();
            return specificStatisticTypes;
        }

        private static IOrderedEnumerable<BankruptcyStatisticStatusType> GetBankruptcyStatisticStatusTypesOrderedByDisplayOrderNumber()
        {
            return BankruptcyStatisticStatusType.GetAll()
                .OrderBy(x => x.DisplayOrderNumber);
        }

        protected override SpecificStatisticTypes Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SpecificStatisticTypes>
        {
        }
    }
}