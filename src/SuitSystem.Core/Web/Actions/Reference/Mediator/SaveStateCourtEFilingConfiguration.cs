using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class SaveStateCourtEFilingConfiguration : RequestHandler<SaveStateCourtEFilingConfiguration.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveStateCourtEFilingConfiguration(
            IMediator mediator,
            IRepository repository,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _repository = repository;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert Save(EFilingConfigurationModel source)
        {
            var county = _mediator.GetCounty(source.CountyId);
            if (!source.StateCourtId.HasValue)
            {
                return Alert.Failure("Unable to find the state court. Please refresh and try again.");
            }

            var stateCourt = _mediator.GetStateCourt(source.StateCourtId.Value);
            var alert = SaveStateCourtEFileConfigurations(source, county, stateCourt);
            var otherStateCourts = source.StateCourtIds
                .Except(new List<int>
                {
                    source.StateCourtId.Value
                })
                .ToList();
            if (otherStateCourts.Any())
            {
                var selectedEFilingCodes = new SelectedEFilingCodes
                {
                    CountyId = county.Id,
                    StateCourtId = stateCourt.Id,
                    FilingType = source.FilingType,
                    ConfigureCourts = source.ConfigureCourts
                };

                var defaultEFilingConfig = _mediator.Send(new PopulateEFileTexasConfiguration.Request(selectedEFilingCodes, selectedEFilingCodes.FilingType == EFileTexasFilingType.Initial.Key)).Result;

                foreach (var otherStateCourtId in otherStateCourts)
                {
                    selectedEFilingCodes.StateCourtId = otherStateCourtId;
                    var otherStateCourt = _mediator.GetStateCourt(otherStateCourtId);
                    if (otherStateCourt.EFileTexasCaseCategory(county)?.Name != stateCourt.EFileTexasCaseCategory(county)?.Name)
                    {
                        continue;
                    }

                    var eFilingConfig = _mediator.Send(new PopulateEFileTexasConfiguration.Request(selectedEFilingCodes, selectedEFilingCodes.FilingType == EFileTexasFilingType.Initial.Key)).Result;
                    _mediator.Send(new PopulateDefaultEFileTexasCaseTypeCodes.Request(eFilingConfig, defaultEFilingConfig)).Wait();

                    var result = SaveStateCourtEFileConfigurations(eFilingConfig, county, otherStateCourt);
                    if (!result.IsSuccess())
                    {
                        alert = result;
                    }
                }
            }

            return alert;
        }

        private Alert SaveStateCourtEFileConfigurations(EFilingConfigurationModel source, County county, StateCourt stateCourt)
        {
            var newEFileTexasConfigurations = source.ConfigureCourts
                ? _mediator.Send(new GetEFileTexasCaseTypeConfigurations.Request(source)).Result
                : _mediator.Send(new GetEFileTexasConfigurations.Request(source)).Result;

            if (newEFileTexasConfigurations.Any())
            {
                foreach (var newConfiguration in newEFileTexasConfigurations)
                {
                    var configuration = stateCourt.EFileTexasConfigurations.FirstOrDefault(x => x.County == county && x.FilingType == newConfiguration.FilingType && x.ConfigurationType == newConfiguration.ConfigurationType);
                    if (configuration is null)
                    {
                        configuration = newConfiguration;
                        configuration.County = county;
                        stateCourt.EFileTexasConfigurations.Add(configuration);
                    }
                    else
                    {
                        configuration.Code = newConfiguration.Code;
                        configuration.Name = newConfiguration.Name;
                    }
                }
            }

            var newConfigurationTypes = newEFileTexasConfigurations.Select(x => x.ConfigurationType);
            var filingType = EFileTexasFilingType.GetFor(source.FilingType);
            var deletedEFileTexasConfigurations = (source.ConfigureCourts ? stateCourt.EFileTexasCaseTypes(county) : stateCourt.EFileTexasConfigurations)
                .Where(x => x.County == county && x.FilingType == filingType)
                .Where(x => !x.ConfigurationType.In(newConfigurationTypes)).ToList();
            foreach (var eFileTexasConfiguration in deletedEFileTexasConfigurations)
            {
                _repository.Delete(eFileTexasConfiguration);
                stateCourt.EFileTexasConfigurations.Remove(eFileTexasConfiguration);
                county.EFileTexasConfigurations.Remove(eFileTexasConfiguration);
            }

            ClearCaseTypeDependentConfigurations(source, stateCourt, county);
            var result = _mediator.SaveToSqlServer(stateCourt);
            if (result.IsSuccess())
            {
                var eFileTexasCourtCode = source.CourtCode.Code.Key;
                var paymentAccount = _mediator.TryGetPaymentAccountForCourt(eFileTexasCourtCode) ?? new EFileTexasPaymentAccount { CourtCode = eFileTexasCourtCode };
                paymentAccount.Guid = source.PaymentAccount.SelectedValue?.Key;
                _ravenDbSaveService.Save(paymentAccount);
            }

            return result.IsSuccess() ? Alert.Empty() : result;
        }

        private void ClearCaseTypeDependentConfigurations(EFilingConfigurationModel source, StateCourt stateCourt, County county)
        {
            var courtCode = Convert(stateCourt.EFileTexasCourt(county));
            var caseCategory = Convert(stateCourt.EFileTexasCaseCategory(county));
            var suitCaseType = Convert(stateCourt.EFileTexasSuitCaseType(county));
            var taxWarrantCaseType = Convert(stateCourt.EFileTexasTaxWarrantCaseType(county));

            if (CanClearSuitCaseTypeDependentConfigurations(source, courtCode, caseCategory, suitCaseType))
            {
                _mediator.Send(new ClearStateCourtPartyConfigurations.Request(EFileTexasConfigurationType.SuitCaseType, stateCourt, county)).Wait();
                _mediator.Send(new ClearStateCourtFilingCodeConfigurations.Request(EFileTexasConfigurationType.SuitCaseType, stateCourt, county)).Wait();
            }

            if (CanClearTaxWarrantCaseTypeDependentConfigurations(source, courtCode, caseCategory, taxWarrantCaseType))
            {
                _mediator.Send(new ClearStateCourtPartyConfigurations.Request(EFileTexasConfigurationType.TaxWarrantCaseType, stateCourt, county)).Wait();
                _mediator.Send(new ClearStateCourtFilingCodeConfigurations.Request(EFileTexasConfigurationType.TaxWarrantCaseType, stateCourt, county)).Wait();
            }
        }

        private static bool CanClearSuitCaseTypeDependentConfigurations(EFilingConfigurationModel source, KeyValue courtCode, KeyValue caseCategory, KeyValue caseType)
        {
            return source.CourtCode.Code.Key != courtCode.Key ||
                   source.CaseCategory.Code.Key != caseCategory.Key ||
                   (!(source.CaseTypes.SuitCode.Code is null) && source.CaseTypes.SuitCode.Code.Key != caseType.Key);
        }

        private static KeyValue Convert(EFileTexasConfiguration eFileTexasConfiguration)
        {
            return new KeyValue(eFileTexasConfiguration.Code, eFileTexasConfiguration.Name);
        }

        private static bool CanClearTaxWarrantCaseTypeDependentConfigurations(EFilingConfigurationModel source, KeyValue courtCode, KeyValue caseCategory, KeyValue caseType)
        {
            return source.CourtCode.Code.Key != courtCode.Key ||
                   source.CaseCategory.Code.Key != caseCategory.Key ||
                   (!(source.CaseTypes.TaxWarrantCode.Code is null) && source.CaseTypes.TaxWarrantCode.Code.Key != caseType.Key);
        }

        protected override Alert Handle(Request request)
        {
            return Save(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] EFilingConfigurationModel source)
            {
                Source = source;
            }

            [NotNull]
            public EFilingConfigurationModel Source { get; }
        }
    }
}