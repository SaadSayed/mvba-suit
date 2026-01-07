using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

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
    public sealed class SaveCountyEFilingConfiguration : RequestHandler<SaveCountyEFilingConfiguration.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveCountyEFilingConfiguration(
            IMediator mediator,
            IRepository repository,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _repository = repository;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private static bool CanClearSuitCaseTypeDependentConfigurations(EFilingConfigurationModel source, KeyValue courtCode, KeyValue caseCategory, KeyValue caseType)
        {
            return source.CourtCode.Code.Key != courtCode.Key ||
                   source.CaseCategory.Code.Key != caseCategory.Key ||
                   (!(source.CaseTypes.SuitCode.Code is null) && source.CaseTypes.SuitCode.Code.Key != caseType.Key);
        }

        private static bool CanClearTaxWarrantCaseTypeDependentConfigurations(EFilingConfigurationModel source, KeyValue courtCode, KeyValue caseCategory, KeyValue caseType)
        {
            return source.CourtCode.Code.Key != courtCode.Key ||
                   source.CaseCategory.Code.Key != caseCategory.Key ||
                   (!(source.CaseTypes.TaxWarrantCode.Code is null) && source.CaseTypes.TaxWarrantCode.Code.Key != caseType.Key);
        }

        private static KeyValue Convert(EFileTexasConfiguration eFileTexasConfiguration)
        {
            return new KeyValue(eFileTexasConfiguration.Code, eFileTexasConfiguration.Name);
        }

        private Alert Save(EFilingConfigurationModel source)
        {
            var county = _mediator.GetCounty(source.CountyId);
            var courtCode = Convert(county.EFileTexasCourt);
            var caseCategory = Convert(county.EFileTexasCaseCategory);
            var suitCaseType = Convert(county.EFileTexasSuitCaseType);
            var taxWarrantCaseType = Convert(county.EFileTexasTaxWarrantCaseType);

            ClearEFileTexasConfigurations(county);
            if (CanClearSuitCaseTypeDependentConfigurations(source, courtCode, caseCategory, suitCaseType))
            {
                _mediator.Send(new ClearCountyPartyConfigurations.Request(EFileTexasConfigurationType.SuitCaseType, county)).Wait();
                _mediator.Send(new ClearCountyFilingCodeConfigurations.Request(EFileTexasConfigurationType.SuitCaseType, county)).Wait();
            }

            if (CanClearTaxWarrantCaseTypeDependentConfigurations(source, courtCode, caseCategory, taxWarrantCaseType))
            {
                _mediator.Send(new ClearCountyPartyConfigurations.Request(EFileTexasConfigurationType.TaxWarrantCaseType, county)).Wait();
                _mediator.Send(new ClearCountyFilingCodeConfigurations.Request(EFileTexasConfigurationType.TaxWarrantCaseType, county)).Wait();
            }

            county.EFilingEnabled = source.EFilingEnabled;
            county.EFilingApi = EFilingApi.GetFor(source.EFilingApi.SelectedValue?.Key).OrDefault();
            county.EFilingLinkEnabled = source.EFilingLinkEnabled;
            county.RemovePunctuationForCauseNumberSearch = source.RemovePunctuationForCauseNumberSearch;
            var newEFileTexasConfigurations = _mediator.Send(new GetEFileTexasConfigurations.Request(source)).Result;
            if (newEFileTexasConfigurations.Any())
            {
                county.EFileTexasConfigurations.AddRange(newEFileTexasConfigurations);
            }

            county.CapitalizePartyNamesAndAddressesWhenFiling = source.CapitalizePartyNamesAndAddressesWhenFiling;
            county.RemovePunctuationFromPartyNamesAndAddressesWhenFiling = source.RemovePunctuationFromPartyNamesAndAddressesWhenFiling;

            var newEFileTexasDamageAmountTypeConfigurations = _mediator.Send(new GetEFileTexasDamageAmountTypeConfigurations.Request(source)).Result;
            if (newEFileTexasDamageAmountTypeConfigurations.Any())
            {
                county.EFileTexasDamageAmountTypeConfigurations.AddRange(newEFileTexasDamageAmountTypeConfigurations);
            }

            var result = _mediator.SaveToSqlServer(county);
            if (result.IsSuccess())
            {
                var eFileTexasCourtCode = source.CourtCode.Code.Key;
                var paymentAccount = _mediator.TryGetPaymentAccountForCourt(eFileTexasCourtCode) ?? new EFileTexasPaymentAccount { CourtCode = eFileTexasCourtCode };
                paymentAccount.Guid = source.PaymentAccount.SelectedValue?.Key;
                _ravenDbSaveService.Save(paymentAccount);
            }

            return result;
        }

        private void ClearEFileTexasConfigurations(County county)
        {
            var eFileTexasConfigurations = county.EFileTexasConfigurations.Where(x => x.StateCourt is null).ToList();
            foreach (var configuration in eFileTexasConfigurations)
            {
                county.EFileTexasConfigurations.Remove(configuration);
                _repository.Delete(configuration);
            }

            var eFileTexasDamageTypeConfigurations = county.EFileTexasDamageAmountTypeConfigurations.Where(x => x.StateCourt is null).ToList();
            foreach (var configuration in eFileTexasDamageTypeConfigurations)
            {
                county.EFileTexasDamageAmountTypeConfigurations.Remove(configuration);
                _repository.Delete(configuration);
            }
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