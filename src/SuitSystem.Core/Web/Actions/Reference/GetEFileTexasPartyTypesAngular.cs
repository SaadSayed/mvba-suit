using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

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
    public sealed class GetEFileTexasPartyTypesAngular : RequestHandler<GetEFileTexasPartyTypesAngular.Request, EFileTexasModelWithType>
    {
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasPartyTypesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EFileTexasModelWithType Get(EFileTexasConfigurationType eFileTexasConfigurationType, string courtCode, string caseTypeCode, [CanBeNull] EFileTexasFilingType filingType, [CanBeNull] StateCourt stateCourt, County county, bool requestCompareNameOnly)
        {
            IList<EFileTexasPartyTypeConfiguration> eFileTexasPartyTypeConfigurations;

            if (stateCourt is null)
            {
                eFileTexasPartyTypeConfigurations = county.EFileTexasPartyTypeConfigurations
                    .Where(x => x.StateCourt is null)
                    .Where(x => null != x.PartyType)
                    .ToList();
            }
            else
            {
                eFileTexasPartyTypeConfigurations = stateCourt.EFileTexasPartyTypeConfigurations
                    .Where(x => x.County == county)
                    .Where(x => null != x.PartyType)
                    .ToList();
            }

            var eFileTexas = new EFileTexasModelWithType();

            Tuple<IList<SimpleEFileTexasCode>, Notification> eFileTexasConfigurations;
            try
            {
                eFileTexasConfigurations = _mediator.GetPartyTypes(courtCode, caseTypeCode);
            }
            catch (Exception ex)
            {
                efileErrorsLogger.Error("Exception while filtering efiletexas party types for court " + courtCode + " case type " + caseTypeCode + ":" + ex.Message);
                eFileTexasConfigurations = _mediator.GetPartyTypes(courtCode, caseTypeCode);
            }

            foreach (var partyType in SuitCaseEntityType.GetAll().Where(x => x.FilingTypes.Contains(filingType)).OrderBy(x => x.EFilingSortOrder))
            {
                var code = new CodeWithTypeModel
                {
                    Type = partyType.Key,
                    Description = partyType.Description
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

            eFileTexas.Values = eFileTexasConfigurations.Item1
                .OrderBy(x => x.IsRequired ? 0 : 1)
                .ThenBy(x => x.Name)
                .Select(x => GetCodeModel(x.Code, x.Name + (x.IsRequired ? " *" : ""), x.IsRequired)).ToList();

            foreach (var partyTypeCode in eFileTexas.Codes)
            {
                var eFileTexasPartyTypeConfiguration = eFileTexasPartyTypeConfigurations.Where(x => x.CaseType == eFileTexasConfigurationType).FirstOrDefault(x => x.PartyType.Key == partyTypeCode.Type);
                if (!(eFileTexasPartyTypeConfiguration is null))
                {
                    var code = requestCompareNameOnly
                        ? eFileTexas.Values.FirstOrDefault(x => StripRequired(x.Value, x.Required) == eFileTexasPartyTypeConfiguration.Name)
                        : eFileTexas.Values.FirstOrDefault(x => x.Key == eFileTexasPartyTypeConfiguration.Code && StripRequired(x.Value, x.Required) == eFileTexasPartyTypeConfiguration.Name);
                    if (!(code is null))
                    {
                        partyTypeCode.Code.Key = code.Key;
                        partyTypeCode.Code.Value = StripRequired(code.Value, code.Required);
                    }
                    else
                    {
                        partyTypeCode.Code.Alert = SetCodeNotFoundAlert(eFileTexasPartyTypeConfiguration.Name);
                    }
                }
            }

            return eFileTexas;
        }

        private static string StripRequired(string value, bool required)
        {
            if (required && value?.EndsWith(" *") == true)
            {
                value = value.Substring(0, value.LastIndexOf('*') - 1);
            }

            return value;
        }

        private static Alert SetCodeNotFoundAlert(string code)
        {
            return Alert.Failure(code);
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

            var filingType = EFileTexasFilingType.GetFor(request.FilingType); // checked
            var eFileTexasConfigurationType = EFileTexasConfigurationType.GetFor(request.EFileTexasConfigurationType);

            return Get(eFileTexasConfigurationType, request.CourtCode, request.CaseTypeCode, filingType, stateCourt, county, request.CompareNameOnly);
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
                CaseTypeCode = selectedEFilingCodes.CaseTypeCode;
                CourtCode = selectedEFilingCodes.CourtCode;
                CompareNameOnly = selectedEFilingCodes.CompareNameOnly;
                CountyId = selectedEFilingCodes.CountyId.ToString();
                EFileTexasConfigurationType = selectedEFilingCodes.EFileTexasConfigurationType;
                FilingType = selectedEFilingCodes.FilingType;
                StateCourtId = selectedEFilingCodes.StateCourtId?.ToString();
            }

            public Request([NotNull] string countyId, [CanBeNull] string stateCourtId, [CanBeNull] string filingType, [NotNull] string eFileTexasConfigurationType, [CanBeNull] string courtCode, [CanBeNull] string caseTypeCode, bool compareNameOnly)
            {
                EFileTexasConfigurationType = eFileTexasConfigurationType;
                FilingType = filingType;
                CourtCode = courtCode;
                CaseTypeCode = caseTypeCode;
                StateCourtId = stateCourtId;
                CountyId = countyId;
                CompareNameOnly = compareNameOnly;
            }

            [TsNotNull, NotNull, ValidationType(typeof(EFileTexasConfigurationType))]
            public string EFileTexasConfigurationType { get; set; }

            [TsNull, CanBeNull, ValidationType(typeof(EFileTexasFilingType))]
            public string FilingType { get; set; }

            [TsNull, CanBeNull]
            public string CourtCode { get; set; }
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