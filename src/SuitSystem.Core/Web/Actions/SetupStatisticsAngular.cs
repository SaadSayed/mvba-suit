using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SetupStatisticsAngular : RequestHandler<SetupStatisticsAngular.Request, StatisticRequestModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupStatisticsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private StatisticRequestModel GetStatisticsRequestModel()
        {
            var counties = _mediator.Send(new GetCountiesDropDownList.Request()).Result.Values;
            var specificStatisticTypes = _mediator.Send(new GetSpecificStatisticTypes.Request()).Result;

            var jurisdictions = _mediator.CurrentUserPermissions().IsAdmin
                ? _mediator.GetAllJurisdictions()
                    .OrderBy(x => x.Inactive || !x.IsTaxCollectionJurisdiction ? 1 : 0) // put the active and tax ones before all the inactive and non-tax ones bugz: 63148, 165763
                    .ThenBy(x => x.ContractSortName)
                : _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName();

            var model = new StatisticRequestModel
            {
                SuitTypes = _mediator.Send(new GetSuitTypesDropDownList.Request()).Result.Values.ToKeyValue().ToList(),
                StatisticReportSystemTypes = StatisticReportSystemType.GetAll()
                    .Select(x =>
                    {
                        var keyValue = new KeyValue(x.Key, x.Description)
                        {
                            Selected = x == StatisticReportSystemType.Suit
                        };
                        return keyValue;
                    })
                    .ToList(),
                AllReportTypes = new KeyValue(StatisticReportTypeGranularity.AllReportTypes.Key, StatisticReportTypeGranularity.AllReportTypes.Description),
                SpecificReportTypes = new KeyValue(StatisticReportTypeGranularity.SpecificReportTypes.Key, StatisticReportTypeGranularity.SpecificReportTypes.Description),
                StatisticReportTypeGranularity = StatisticReportTypeGranularity.AllReportTypes.Key,
                Jurisdiction = new MultiSelectModel
                {
                    Values = jurisdictions.Select(x => GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(x, false)).ToList()
                },
                StatisticReportTypeGranularities = StatisticReportTypeGranularity.GetAll()
                    .OrderBy(x => x.Description)
                    .Select(x =>
                    {
                        var keyValue = new KeyValue(x.Key, x.Description)
                        {
                            Selected = x == StatisticReportTypeGranularity.AllReportTypes
                        };
                        return keyValue;
                    })
                    .ToList(),
                SuitStatus = StatisticReportTypesDropDownList.GetItem(StatisticReportType.SuitStatus).ToKeyValue(true, kv => kv.Description = StatisticReportType.SuitStatus.SystemType.Key),
                SuitSales = StatisticReportTypesDropDownList.GetItem(StatisticReportType.SuitSales).ToKeyValue(true, kv => kv.Description = StatisticReportType.SuitSales.SystemType.Key),
                SuitResales = StatisticReportTypesDropDownList.GetItem(StatisticReportType.SuitResales).ToKeyValue(true, kv => kv.Description = StatisticReportType.SuitResales.SystemType.Key),
                SuitLetters = StatisticReportTypesDropDownList.GetItem(StatisticReportType.SuitLetters).ToKeyValue(true, kv => kv.Description = StatisticReportType.SuitLetters.SystemType.Key),
                SuitDocuments = StatisticReportTypesDropDownList.GetItem(StatisticReportType.SuitDocuments).ToKeyValue(true, kv => kv.Description = StatisticReportType.SuitDocuments.SystemType.Key),
                BankruptcyStatus = StatisticReportTypesDropDownList.GetItem(StatisticReportType.BankruptcyStatus).ToKeyValue(true, kv => kv.Description = StatisticReportType.BankruptcyStatus.SystemType.Key),
                BankruptcyDocuments = StatisticReportTypesDropDownList.GetItem(StatisticReportType.BankruptcyDocuments).ToKeyValue(true, kv => kv.Description = StatisticReportType.BankruptcyDocuments.SystemType.Key),
                SuitFilingCounty = new MultiSelectModel
                {
                    SelectedValues = counties,
                    Values = counties
                },
                SuitStatusType = new MultiSelectModel
                {
                    Values = specificStatisticTypes.SuitStatusTypes,
                    SelectedValues = specificStatisticTypes.SuitStatusTypes
                },
                SuitDocumentType = new MultiSelectModel
                {
                    Values = specificStatisticTypes.SuitDocumentTypes,
                    SelectedValues = specificStatisticTypes.SuitDocumentTypes
                },
                SuitLetterType = new MultiSelectModel
                {
                    Values = specificStatisticTypes.SuitLetterTypes,
                    SelectedValues = specificStatisticTypes.SuitLetterTypes
                },
                BankruptcyDocumentType = new MultiSelectModel
                {
                    Values = specificStatisticTypes.BankruptcyDocumentTypes,
                    SelectedValues = specificStatisticTypes.BankruptcyDocumentTypes
                },
                BankruptcyStatusType = new MultiSelectModel
                {
                    Values = specificStatisticTypes.BankruptcyStatusTypes,
                    SelectedValues = specificStatisticTypes.BankruptcyStatusTypes
                },
                LetterTemplate = new MultiSelectModel
                {
                    Values = specificStatisticTypes.LetterTemplateTypes,
                    SelectedValues = specificStatisticTypes.LetterTemplateTypes
                }
            };

            model.SuitTypes.ForEach(x => x.Selected = x.Key != SuitType.Intervention.Key);
            return model;
        }

        protected override StatisticRequestModel Handle(Request request)
        {
            var requestModel = GetStatisticsRequestModel();
            return requestModel;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<StatisticRequestModel>
        {
        }
    }
}