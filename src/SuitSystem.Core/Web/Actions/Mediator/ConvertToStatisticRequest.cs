using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToStatisticRequest : RequestHandler<ConvertToStatisticRequest.Request, StatisticRequest>
    {
        private readonly IDropDownListValueService _dropDropDownListValueService;
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToStatisticRequest(
            IRepository repository,
            IDropDownListValueService dropDownListValueService,
            IMediator mediator)
        {
            _repository = repository;
            _dropDropDownListValueService = dropDownListValueService;
            _mediator = mediator;
        }

        private StatisticRequest Convert(StatisticRequestComponentModel model)
        {
            var request = model.MapTo<StatisticRequest>();
            request.EventDateFrom = model.EventDateFrom.TryGetDate(); // checked
            request.EventDateTo = model.EventDateTo.TryGetDate(); // checked
            request.CreateDateFrom = model.CreateDateFrom.TryGetDate(); // checked
            request.CreateDateTo = model.CreateDateTo.TryGetDate(); // checked

            var semanticKey = model.Jurisdiction.SelectedValues.FirstOrDefault();
            if (!(semanticKey is null))
            {
                request.Jurisdiction = _mediator.GetJurisdiction(semanticKey.Key);
            }

            request.StatisticReportGranularityType = model.ShowSubjurisdictions ? StatisticReportGranularityType.SubjurisdictionStatistics : StatisticReportGranularityType.JurisdictionStatistics;
            var systemType = model.StatisticReportSystemTypes.First(x => x.Selected).Key;
            request.StatisticReportSystemType = StatisticReportSystemType.GetFor(systemType);
            if (request.EventDateTo.HasValue)
            {
                request.EventDateTo = request.EventDateTo.Value.AddDays(1).AddSeconds(-1);
            }

            if (request.CreateDateTo.HasValue)
            {
                request.CreateDateTo = request.CreateDateTo.Value.AddDays(1).AddSeconds(-1);
            }

            if (request.StatisticReportGranularityType == StatisticReportGranularityType.SubjurisdictionStatistics)
            {
                var keys = model.Subjurisdiction.SelectedValues.Select(x => x.Key).ToList();
                if (keys.Any())
                {
                    foreach (var subjurisdiction in _repository.GetAll(new GetMultipleDomainEntitiesByKey<Subjurisdiction>(keys)))
                    {
                        request.Subjurisdictions.Add(subjurisdiction);
                    }
                }
            }

            var filingCountyKeys = model.SuitFilingCounty.SelectedValues.Select(x => x.Key);
            request.SuitFilingCounties = _mediator.GetAllCounties().Where(x => filingCountyKeys.Contains(x.Key)).ToHashSet();
            request.StatisticReportTypeGranularity = StatisticReportTypeGranularity.GetFor(model.StatisticReportTypeGranularity);
            PopulateSuitReportTypes(model, request);
            request.SuitTypes = request.StatisticReportSystemType == StatisticReportSystemType.Suit
                ? model.SuitTypes.Where(x => x.Selected).Select(x => SuitType.GetFor(x.Key)).ToList()
                : new List<SuitType>();

            return request;
        }

        private void PopulateSuitReportTypes(StatisticRequestComponentModel model, StatisticRequest request)
        {
            if (request.StatisticReportTypeGranularity.IsAllReportTypes)
            {
                var specificStatisticTypes = _mediator.Send(new GetSpecificStatisticTypes.Request()).Result;
                // model.SuitStatus.Selected = true;
                model.SuitStatusType.SelectedValues = specificStatisticTypes.SuitStatusTypes.Select(x=>(SelectedValueWithKey)x).ToList();

                // model.SuitLetters.Selected = true;
                model.SuitLetterType.SelectedValues = specificStatisticTypes.SuitLetterTypes.Select(x => (SelectedValueWithKey)x).ToList();

                // model.SuitDocuments.Selected = true;
                model.SuitDocumentType.SelectedValues = specificStatisticTypes.SuitDocumentTypes.Select(x => (SelectedValueWithKey)x).ToList();

                // model.SuitSales.Selected = true;

                // model.SuitResales.Selected = true;

                // model.BankruptcyDocuments.Selected = true;
                model.BankruptcyDocumentType.SelectedValues = specificStatisticTypes.BankruptcyDocumentTypes.Select(x => (SelectedValueWithKey)x).ToList();

                // model.BankruptcyStatus.Selected = true;
                model.BankruptcyStatusType.SelectedValues = specificStatisticTypes.BankruptcyStatusTypes.Select(x => (SelectedValueWithKey)x).ToList();

                model.LetterTemplate.SelectedValues = specificStatisticTypes.LetterTemplateTypes.Select(x => (SelectedValueWithKey)x).ToList();
            }

            var selectedStatisticReportTypes = new List<StatisticReportType>();
            if (!(model.SuitStatus is null) && (request.StatisticReportTypeGranularity.IsAllReportTypes || (model.SuitStatus?.Selected ?? false)))
            {
                selectedStatisticReportTypes.Add(StatisticReportType.GetFor(model.SuitStatus.Key));
                request.SuitStatusTypes = model.SuitStatusType.SelectedValues.Select(x => SuitCaseEventType.GetFor(x.Key)).ToList();
            }

            if (!(model.SuitLetters is null) && (request.StatisticReportTypeGranularity.IsAllReportTypes || (model.SuitLetters?.Selected ?? false)))
            {
                selectedStatisticReportTypes.Add(StatisticReportType.GetFor(model.SuitLetters.Key));
                request.SuitLetterTypes = model.SuitLetterType.SelectedValues.Select(x => DocumentType.GetFor(x.Key)).ToList();
            }

            if (!(model.SuitDocuments is null) && (request.StatisticReportTypeGranularity.IsAllReportTypes || (model.SuitDocuments?.Selected ?? false)))
            {
                selectedStatisticReportTypes.Add(StatisticReportType.GetFor(model.SuitDocuments.Key));
                request.SuitDocumentTypes = model.SuitDocumentType.SelectedValues.Select(x => DocumentType.GetFor(x.Key)).ToList();
            }

            if (!(model.SuitSales is null) && (request.StatisticReportTypeGranularity.IsAllReportTypes || (model.SuitSales?.Selected ?? false)))
            {
                selectedStatisticReportTypes.Add(StatisticReportType.GetFor(model.SuitSales.Key));
            }

            if (!(model.SuitResales is null) && (request.StatisticReportTypeGranularity.IsAllReportTypes || (model.SuitResales?.Selected ?? false)))
            {
                selectedStatisticReportTypes.Add(StatisticReportType.GetFor(model.SuitResales.Key));
            }

            if (!(model.BankruptcyDocuments is null) && (request.StatisticReportTypeGranularity.IsAllReportTypes || (model.BankruptcyDocuments?.Selected ?? false)))
            {
                selectedStatisticReportTypes.Add(StatisticReportType.GetFor(model.BankruptcyDocuments.Key));
                request.BankruptcyDocumentTypes = model.BankruptcyDocumentType.SelectedValues.Select(x => DocumentType.GetFor(x.Key)).ToList();
            }

            if (!(model.BankruptcyStatus is null) && (request.StatisticReportTypeGranularity.IsAllReportTypes || (model.BankruptcyStatus?.Selected ?? false)))
            {
                selectedStatisticReportTypes.Add(StatisticReportType.GetFor(model.BankruptcyStatus.Key));
                request.BankruptcyStatusDescriptions = model.BankruptcyStatusType.SelectedValues.Select(x => x.Key).ToList();
            }

            request.StatisticReportTypes = selectedStatisticReportTypes;
            if (request.StatisticReportSystemType == StatisticReportSystemType.MassMail)
            {
                var letterTemplateLookup = _dropDropDownListValueService.GetLetterTemplatesOrderedByActiveThenByDisplayOrderNumber().ToDictionary(x => x.ControlNumber, x => x);
                request.LetterTemplates = model.LetterTemplate.SelectedValues
                    .Select(x => x.Key)
#if DEBUG
                    .Where(x=>letterTemplateLookup.ContainsKey(x)) // should only be out of sync on real-data test
#endif
                    .Select(x => letterTemplateLookup[x])
                    .ToList();
            }
        }

        protected override StatisticRequest Handle(Request request)
        {
            return Convert(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<StatisticRequest>
        {
            public Request(StatisticRequestComponentModel model)
            {
                Model = model;
            }

            public StatisticRequestComponentModel Model { get; }
        }
    }
}