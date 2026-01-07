using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetConfigureCourtsForCountyAngular : RequestHandler<GetConfigureCourtsForCountyAngular.Request, ConfigureCourtsModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetConfigureCourtsForCountyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ConfigureCourtsModel ConfigureCourts(County county)
        {
            var configureCourts = new ConfigureCourtsModel
            {
                Id = county.Id,
                CountyName = county.Name,
                StateCourt = new MultiSelectModel()
            };

            StateCourt firstConfiguredCourt = null;
            if (county.Courts.Any(x => !string.IsNullOrEmpty(x.EFileTexasCourt(county)?.Code) || !string.IsNullOrEmpty(x.EFileTexasCaseCategory(county)?.Code)))
            {
                var selectedEFilingCodes = new SelectedEFilingCodes
                {
                    FilingType = EFileTexasFilingType.Subsequent.Key,
                    CountyId = county.Id
                };

                foreach (var court in county.Courts)
                {
                    selectedEFilingCodes.StateCourtId = court.Id;
                    var courtConfiguration = _mediator.Send(new GetEFileTexasCourtCodes.Request(selectedEFilingCodes)).Result;
                    var courtKeyValue = new KeyValue(court.Id, court.GetCourtDescription());
                    if (courtConfiguration.Code.Alert?.IsError() == true)
                    {
                        configureCourts.NonMatchingStateCourts.Add(courtKeyValue);
                        continue;
                    }

                    selectedEFilingCodes.CourtCode = courtConfiguration.Code.Key;
                    var caseCategoryConfiguration = _mediator.Send(new GetEFileTexasCaseCategoriesAngular.Request(selectedEFilingCodes)).Result;
                    if (caseCategoryConfiguration.Code.Alert?.IsError() == true)
                    {
                        configureCourts.NonMatchingStateCourts.Add(courtKeyValue);
                        continue;
                    }

                    if (!configureCourts.MatchingStateCourts.Any() && firstConfiguredCourt is null)
                    {
                        firstConfiguredCourt = court;
                    }

                    if (!(firstConfiguredCourt is null) && firstConfiguredCourt.EFileTexasCaseCategory(county)?.Name == court.EFileTexasCaseCategory(county)?.Name)
                    {
                        configureCourts.MatchingStateCourts.Add(courtKeyValue);
                    }
                    else
                    {
                        if (caseCategoryConfiguration.Code.Key is null)
                        {
                            courtKeyValue.Selected = true;
                        }

                        configureCourts.NonMatchingStateCourts.Add(courtKeyValue);
                    }
                }
            }

            if (configureCourts.MatchingStateCourts.Any())
            {
                configureCourts.StateCourt.SelectedValues = configureCourts.MatchingStateCourts.Select(x => new KeyValue(x.Id, x.Value)).ToList();
                configureCourts.StateCourt.Values = configureCourts.MatchingStateCourts.Select(x => new KeyValue(x.Id, x.Value)).ToList();
            }
            else
            {
                configureCourts.Alert = Alert.Failure("None of the Courts are configured. Please configure Court Code, Filer Type and Case Category for each of the courts.");
            }

            configureCourts.EFilingConfig.CountyId = county.Id;
            if (!(firstConfiguredCourt is null))
            {
                configureCourts.EFilingConfig = _mediator.Send(new GetStateCourtEFilingConfigurationModel.Request(firstConfiguredCourt.Id, county.Id)).Result;
                configureCourts.EFilingConfig.StateCourtId = firstConfiguredCourt.Id;
                if (configureCourts.EFilingConfig.Alert.IsError())
                {
                    configureCourts.Alert = configureCourts.EFilingConfig.Alert;
                }
            }

            configureCourts.EFilingConfig.StateCourtIds = configureCourts.StateCourt.SelectedValues.Select(x => x.Id).ToList();
            configureCourts.EFilingConfig.ConfigureCourts = true;
            return configureCourts;
        }

        protected override ConfigureCourtsModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ConfigureCourtsModel
                {
                    Alert = alert
                };
            }
            var county = _mediator.GetCounty(request.CountyId);  // checked
            return ConfigureCourts(county);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ConfigureCourtsModel>
        {
            public Request([NotNull] string countyId)
            {
                CountyId = countyId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
            public string CountyId { get; }
        }
    }
}