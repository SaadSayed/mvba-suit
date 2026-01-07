using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;
using MvbaCore.Extensions;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetEFileTexasFilingCodesAngular : RequestHandler<GetEFileTexasFilingCodesAngular.Request, EFileTexasModelWithType>
    {
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasFilingCodesAngular(
            IDropDownListValueService dropDownListValueService,
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EFileTexasModelWithType Get(EFileTexasConfigurationType eFileTexasConfigurationType, string courtCode, string caseCategoryCode, string caseTypeCode, EFileTexasFilingType filingType, [CanBeNull] StateCourt stateCourt, County county, bool requestCompareNameOnly)
        {
            var eFileTexas = new EFileTexasModelWithType();

            Tuple<IList<SimpleEFileTexasCode>, Notification> eFileTexasConfigurations;
            try
            {
                eFileTexasConfigurations = _mediator.GetFilingCodes(courtCode, caseCategoryCode, caseTypeCode, filingType);
            }
            catch (Exception ex)
            {
                efileErrorsLogger.Error("Exception while filtering efiletexas filing codes for court " + courtCode + " case type " + caseTypeCode + " filing type " + filingType + ":" + ex.Message);
                eFileTexasConfigurations = _mediator.GetFilingCodes(courtCode, caseCategoryCode, caseTypeCode, filingType);
            }

            IList<EFileTexasFilingCodeConfiguration> eFileTexasFilingCodeConfigurations;
            if (stateCourt is null)
            {
                eFileTexasFilingCodeConfigurations = county.EFileTexasFilingCodeConfigurations
                    .Where(x => x.StateCourt is null)
                    .Where(x => x.EFileTexasFilingComponents.Any()) // bugz 46728
                    .ToList();
            }
            else
            {
                eFileTexasFilingCodeConfigurations = stateCourt.EFileTexasFilingCodeConfigurations
                    // ReSharper disable once PossibleNullReferenceException
                    .Where(x => x.County.Id == county.Id)
                    .Where(x => x.EFileTexasFilingComponents.Any()) // bugz 46728
                    .ToList();
            }

            var caseType = EFileTexasCaseType.GetFor(eFileTexasConfigurationType?.Key).OrDefault();
            var legalDocuments = _mediator.GetAllLegalDocuments()
                .OrderBy(x => x.DisplayOrderNumber)
                .Where(x => !x.Inactive)
                .Where(x => x.FilingType == filingType || x.FilingType == EFileTexasFilingType.Both)
                .Where(x => (x.IsSuitCaseType && caseType.IsSuitCaseType) || (x.IsTaxWarrantCaseType && caseType.IsTaxWarrantCaseType))
                .ToList();

            foreach (var legalDocument in legalDocuments)
            {
                var code = new CodeWithTypeModel
                {
                    LegalDocumentId = legalDocument.Id,
                    Description = legalDocument.Name
                };
                if (!eFileTexasConfigurations.Item2.IsValid)
                {
                    code.Code.Alert = Alert.Failure(eFileTexasConfigurations.ToString());
                }

                eFileTexas.Codes.Add(code);
            }

            if (!eFileTexasConfigurations.Item2.IsValid)
            {
                return eFileTexas;
            }

            eFileTexas.Values = eFileTexasConfigurations.Item1.Select(x => GetCodeModel(x.Code, x.Name)).ToList();
            foreach (var filingCode in eFileTexas.Codes)
            {
                var eFileTexasFilingCodeConfiguration = eFileTexasFilingCodeConfigurations.Where(x => x.CaseType == eFileTexasConfigurationType).FirstOrDefault(x => x.LegalDocument.Id == filingCode.LegalDocumentId);
                if (!(eFileTexasFilingCodeConfiguration is null))
                {
                    var code = requestCompareNameOnly
                        ? eFileTexas.Values.FirstOrDefault(x => x.Value == eFileTexasFilingCodeConfiguration.Name)
                        : eFileTexas.Values.FirstOrDefault(x => x.Key == eFileTexasFilingCodeConfiguration.Code && x.Value == eFileTexasFilingCodeConfiguration.Name);
                    if (!(code is null))
                    {
                        filingCode.Code.Key = code.Key;
                        filingCode.Code.Value = code.Value;
                        filingCode.CodeId = eFileTexasFilingCodeConfiguration.Id;
                        filingCode.DocumentType = _mediator.Send(new GetEFileTexasDocumentTypesAngular.Request(county.Id.ToString(), stateCourt?.Id.ToString(), courtCode, filingCode.Code.Key, eFileTexasFilingCodeConfiguration.Id.ToString(), requestCompareNameOnly)).Result;
                    }
                }
            }

            return eFileTexas;
        }

        private static CodeModel GetCodeModel(string code, string name, bool required = false)
        {
            return new CodeModel
            {
                Key = code,
                Value = name,
                Required = required
            };
        }

        protected override EFileTexasModelWithType Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new EFileTexasModelWithType
                {
                    Alert = alert
                };
            }
            var county = _mediator.GetCounty(request.CountyId); // checked

            StateCourt stateCourt = null;
            if (!string.IsNullOrEmpty(request.StateCourtId))
            {
                stateCourt = _mediator.GetStateCourt(request.StateCourtId); // checked
            }

            var filingType = EFileTexasFilingType.GetFor(request.FilingType);
            if (filingType is null)
            {
                return new EFileTexasModelWithType
                {
                    Alert = Alert.Failure("No Filing Type specified!")
                };
            }
            var eFileTexasConfigurationType = EFileTexasConfigurationType.GetFor(request.EFileTexasConfigurationType);

            return Get(eFileTexasConfigurationType, request.CourtCode, request.CaseCategoryCode, request.CaseTypeCode, filingType, stateCourt, county, request.CompareNameOnly);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFileTexasModelWithType>
        {
            public Request()
            {
                // for json
            }

            public Request(SelectedEFilingCodes selectedEFilingCodes)
            {
                CaseCategoryCode = selectedEFilingCodes.CaseCategoryCode;
                CaseTypeCode = selectedEFilingCodes.CaseTypeCode;
                CourtCode = selectedEFilingCodes.CourtCode;
                CompareNameOnly = selectedEFilingCodes.CompareNameOnly;
                CountyId = selectedEFilingCodes.CountyId.ToString();
                EFileTexasConfigurationType = selectedEFilingCodes.EFileTexasConfigurationType;
                FilingType = selectedEFilingCodes.FilingType;
                StateCourtId = selectedEFilingCodes.StateCourtId?.ToString();
            }

            public Request([NotNull] string countyId, [CanBeNull] string stateCourtId, [NotNull] string filingType, [NotNull] string eFileTexasConfigurationType, [CanBeNull] string courtCode, [CanBeNull] string caseCategoryCode, [CanBeNull] string caseTypeCode, bool compareNameOnly)
            {
                EFileTexasConfigurationType = eFileTexasConfigurationType;
                FilingType = filingType;
                CourtCode = courtCode;
                CaseCategoryCode = caseCategoryCode;
                CaseTypeCode = caseTypeCode;
                StateCourtId = stateCourtId;
                CountyId = countyId;
                CompareNameOnly = compareNameOnly;
            }

            [TsNotNull, NotNull, ValidationType(typeof(EFileTexasConfigurationType))]
            public string EFileTexasConfigurationType { get; set; }

            [TsNotNull, NotNull, ValidationType(typeof(EFileTexasFilingType))]
            public string FilingType { get; set; }

            [TsNull, CanBeNull]
            public string CourtCode { get; set; }
            [TsNull, CanBeNull]
            public string CaseCategoryCode { get; set; }
            [TsNull, CanBeNull]
            public string CaseTypeCode { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(StateCourt))]
            public string StateCourtId { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
            public string CountyId { get; set; } = "";
            public bool CompareNameOnly { get; set; }
        }
    }
}