using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateEFileTexasConfiguration : RequestHandler<PopulateEFileTexasConfiguration.Request, EFilingConfigurationModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateEFileTexasConfiguration(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EFilingConfigurationModel Populate(SelectedEFilingCodes selectedEFilingCodes, bool isCountyConfiguration)
        {
            var eFileTexasConfig = new EFilingConfigurationModel
            {
                CourtCode = _mediator.Send(new GetEFileTexasCourtCodes.Request(selectedEFilingCodes)).Result,
                ConfigureCourts = selectedEFilingCodes.ConfigureCourts
            };

            selectedEFilingCodes.CourtCode = eFileTexasConfig.CourtCode.Code.Key;
            eFileTexasConfig.FilerType = _mediator.Send(new GetEFileTexasFilerTypeCodesAngular.Request(selectedEFilingCodes)).Result;
            eFileTexasConfig.CaseCategory = _mediator.Send(new GetEFileTexasCaseCategoriesAngular.Request(selectedEFilingCodes)).Result;

            selectedEFilingCodes.CaseCategoryCode = eFileTexasConfig.CaseCategory.Code.Key;
            eFileTexasConfig.CaseTypes = _mediator.Send(new GetEFileTexasCaseTypesAngular.Request(selectedEFilingCodes)).Result;
            eFileTexasConfig.FilingType = selectedEFilingCodes.FilingType;
            if (isCountyConfiguration)
            {
                var county = _mediator.GetCounty(selectedEFilingCodes.CountyId);
                eFileTexasConfig.EFilingEnabled = county.EFilingEnabled;
                // ReSharper disable once ConstantNullCoalescingCondition
                var countyEFilingApi = county.EFilingApi ?? _mediator.GetEFilingApi();
                eFileTexasConfig.EFilingApi = new DropDownListModel
                {
                    Values = EFilingApi.GetAll().Select(x => new KeyValue(x.Key, x.Description)).ToList(),
                    SelectedValue = new KeyValue(countyEFilingApi.Key, countyEFilingApi.Description)
                };
                eFileTexasConfig.EFilingLinkEnabled = county.EFilingLinkEnabled;
                eFileTexasConfig.RemovePunctuationForCauseNumberSearch = county.RemovePunctuationForCauseNumberSearch;
                eFileTexasConfig.CapitalizePartyNamesAndAddressesWhenFiling = county.CapitalizePartyNamesAndAddressesWhenFiling;
                eFileTexasConfig.RemovePunctuationFromPartyNamesAndAddressesWhenFiling = county.RemovePunctuationFromPartyNamesAndAddressesWhenFiling;
                eFileTexasConfig.RemedyType = _mediator.Send(new GetEFileTexasRemedyTypesAngular.Request(selectedEFilingCodes)).Result;
                eFileTexasConfig.DamageAmountType = _mediator.Send(new GetEFileTexasDamageAmountTypesAngular.Request
                {
                    CaseCategoryCode = selectedEFilingCodes.CaseCategoryCode,
                    CountyId = selectedEFilingCodes.CountyId.ToString(),
                    CourtCode = selectedEFilingCodes.CourtCode,
                    CompareNameOnly = selectedEFilingCodes.CompareNameOnly
                }).Result;
            }

            selectedEFilingCodes.EFileTexasConfigurationType = EFileTexasConfigurationType.SuitCaseType.Key;
            selectedEFilingCodes.CaseTypeCode = eFileTexasConfig.CaseTypes.SuitCode.Code.Key;
            eFileTexasConfig.SuitPartyType = _mediator.Send(new GetEFileTexasPartyTypesAngular.Request(selectedEFilingCodes)).Result;
            eFileTexasConfig.SuitFilingType = _mediator.Send(new GetEFileTexasFilingCodesAngular.Request(selectedEFilingCodes)).Result;
            eFileTexasConfig.PaymentAccount = _mediator.Send(new GetEFileTexasPaymentAccountsForCourtDropDownList.Request(selectedEFilingCodes.CourtCode)).Result;

            selectedEFilingCodes.EFileTexasConfigurationType = EFileTexasConfigurationType.TaxWarrantCaseType.Key;
            selectedEFilingCodes.CaseTypeCode = eFileTexasConfig.CaseTypes.TaxWarrantCode.Code.Key;
            eFileTexasConfig.TaxWarrantPartyType = _mediator.Send(new GetEFileTexasPartyTypesAngular.Request(selectedEFilingCodes)).Result;
            eFileTexasConfig.TaxWarrantFilingType = _mediator.Send(new GetEFileTexasFilingCodesAngular.Request(selectedEFilingCodes)).Result;

            foreach (var filingCode in eFileTexasConfig.SuitFilingType.Codes)
            {
                selectedEFilingCodes.FilingCode = filingCode.Code.Key;
                selectedEFilingCodes.CodeId = filingCode.CodeId;
                filingCode.DocumentType = _mediator.Send(new GetEFileTexasDocumentTypesAngular.Request(selectedEFilingCodes)).Result;
            }

            foreach (var filingCode in eFileTexasConfig.TaxWarrantFilingType.Codes)
            {
                selectedEFilingCodes.FilingCode = filingCode.Code.Key;
                selectedEFilingCodes.CodeId = filingCode.CodeId;
                filingCode.DocumentType = _mediator.Send(new GetEFileTexasDocumentTypesAngular.Request(selectedEFilingCodes)).Result;
            }

            eFileTexasConfig.Alert = BuildError(eFileTexasConfig);
            return eFileTexasConfig;
        }

        private static Alert BuildError(EFilingConfigurationModel eFilingConfigurationModel)
        {
            const string message = "Previously configured code doesn't match with the codes available.";
            if (eFilingConfigurationModel.CourtCode.Code.Alert.IsError())
            {
                return Alert.Failure($"{message} Please configure Court Code onwards.");
            }

            if (eFilingConfigurationModel.CaseCategory.Code.Alert.IsError())
            {
                return Alert.Failure($"{message} Please configure Case Category onwards.");
            }

            if (eFilingConfigurationModel.CaseTypes.SuitCode.Code.Alert.IsError() && eFilingConfigurationModel.CaseTypes.TaxWarrantCode.Code.Alert.IsError())
            {
                return Alert.Failure($"{message} Please configure Case Type codes and related party types and filing codes.");
            }

            if (eFilingConfigurationModel.CaseTypes.SuitCode.Code.Alert.IsError())
            {
                return Alert.Failure($"{message} Please configure Suit Case Type code and related party types and filing codes.");
            }

            if (eFilingConfigurationModel.CaseTypes.TaxWarrantCode.Code.Alert.IsError())
            {
                return Alert.Failure($"{message} Please configure Tax Warrant Case Type code and related party types and filing codes.");
            }

            if (eFilingConfigurationModel.SuitPartyType.Alert.IsError() && eFilingConfigurationModel.TaxWarrantPartyType.Alert.IsError())
            {
                return Alert.Failure($"{message} Please configure Party types.");
            }

            if (eFilingConfigurationModel.SuitPartyType.Alert.IsError())
            {
                return Alert.Failure($"{message} Please configure Suit Party types.");
            }

            if (eFilingConfigurationModel.TaxWarrantPartyType.Alert.IsError())
            {
                return Alert.Failure($"{message} Please configure Tax Warrant Party types.");
            }

            if (eFilingConfigurationModel.SuitFilingType.Alert.IsError() && eFilingConfigurationModel.TaxWarrantFilingType.Alert.IsError())
            {
                return Alert.Failure($"{message} Please configure Filing codes.");
            }

            if (eFilingConfigurationModel.SuitFilingType.Alert.IsError())
            {
                return Alert.Failure($"{message} Please configure Suit Filing codes.");
            }

            if (eFilingConfigurationModel.TaxWarrantFilingType.Alert.IsError())
            {
                return Alert.Failure($"{message} Please configure Tax Warrant Filing codes.");
            }

            return Alert.Empty();
        }

        protected override EFilingConfigurationModel Handle(Request request)
        {
            return Populate(request.SelectedEFilingCodes, request.IsCountyConfiguration);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFilingConfigurationModel>
        {
            public Request(SelectedEFilingCodes selectedEFilingCodes, bool isCountyConfiguration)
            {
                SelectedEFilingCodes = selectedEFilingCodes;
                IsCountyConfiguration = isCountyConfiguration;
            }

            public SelectedEFilingCodes SelectedEFilingCodes { get; }
            public bool IsCountyConfiguration { get; }
        }
    }
}