using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetEFileTexasCaseTypesAngular : RequestHandler<GetEFileTexasCaseTypesAngular.Request, EFileTexasModels>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasCaseTypesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EFileTexasModels Get(string courtCode, string caseCategoryCode, bool isSubsequentCourtConfigurationPage, [CanBeNull] StateCourt stateCourt, County county, bool requestCompareNameOnly)
        {
            var eFileTexasConfigurations = _mediator.Send(new SuitSystem.Core.Service.eFileTexas.GetEFileTexasCaseTypes.Request(courtCode, caseCategoryCode, isSubsequentCourtConfigurationPage)).Result;
            var eFileTexas = new EFileTexasModels();
            if (!eFileTexasConfigurations.Item2.IsValid)
            {
                var alert = Alert.Failure(eFileTexasConfigurations.ToString());
                eFileTexas.SuitCode.Code.Alert = alert;
                eFileTexas.TaxWarrantCode.Code.Alert = alert;
                return eFileTexas;
            }

            eFileTexas.Values = eFileTexasConfigurations.Item1.Select(x => GetCodeModel(x.Code, x.Name)).ToList();

            EFileTexasConfiguration eFileTexasSuitCaseType;
            EFileTexasConfiguration eFileTexasTaxWarrantCaseType;
            if (stateCourt is null)
            {
                eFileTexasSuitCaseType = county.EFileTexasSuitCaseType;
                eFileTexasTaxWarrantCaseType = county.EFileTexasTaxWarrantCaseType;
            }
            else
            {
                eFileTexasSuitCaseType = stateCourt.EFileTexasSuitCaseType(county);
                eFileTexasTaxWarrantCaseType = stateCourt.EFileTexasTaxWarrantCaseType(county);
            }

            if (!(eFileTexasSuitCaseType?.Code is null))
            {
                var code = requestCompareNameOnly
                    ? eFileTexas.Values.FirstOrDefault(x => x.Value == eFileTexasSuitCaseType.Name)
                    : eFileTexas.Values.FirstOrDefault(x => x.Key == eFileTexasSuitCaseType.Code && x.Value == eFileTexasSuitCaseType.Name);
                if (!(code is null))
                {
                    eFileTexas.SuitCode.Code.Key = code.Key;
                    eFileTexas.SuitCode.Code.Value = code.Value;
                }
                else
                {
                    eFileTexas.SuitCode.Code.Alert = SetCodeNotFoundAlert(eFileTexasSuitCaseType.Name);
                }
            }

            if (!(eFileTexasTaxWarrantCaseType?.Code is null))
            {
                var code = requestCompareNameOnly
                    ? eFileTexas.Values.FirstOrDefault(x => x.Value == eFileTexasTaxWarrantCaseType.Name)
                    : eFileTexas.Values.FirstOrDefault(x => x.Key == eFileTexasTaxWarrantCaseType.Code && x.Value == eFileTexasTaxWarrantCaseType.Name);
                if (!(code is null))
                {
                    eFileTexas.TaxWarrantCode.Code.Key = code.Key;
                    eFileTexas.TaxWarrantCode.Code.Value = code.Value;
                }
                else
                {
                    eFileTexas.TaxWarrantCode.Code.Alert = SetCodeNotFoundAlert(eFileTexasTaxWarrantCaseType.Name);
                }
            }

            return eFileTexas;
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

        protected override EFileTexasModels Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new EFileTexasModels
                {
                    Alert = alert
                };
            }

            StateCourt stateCourt = null;
            if (!string.IsNullOrEmpty(request.StateCourtId))
            {
                stateCourt = _mediator.GetStateCourt(request.StateCourtId); // checked
            }

            var county = _mediator.GetCounty(request.CountyId); // checked
            return Get(request.CourtCode, request.CaseCategoryCode, request.IsSubsequentCourtConfigurationPage, stateCourt, county, request.CompareNameOnly);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFileTexasModels>
        {
            public Request()
            {
                // for json
            }

            public Request(SelectedEFilingCodes selectedEFilingCodes)
            {
                CourtCode = selectedEFilingCodes.CourtCode;
                CaseCategoryCode = selectedEFilingCodes.CaseCategoryCode;
                IsSubsequentCourtConfigurationPage = selectedEFilingCodes.IsSubsequentCourtConfigurationPage;
                StateCourtId = selectedEFilingCodes.StateCourtId?.ToString();
                CountyId = selectedEFilingCodes.CountyId.ToString();
                CompareNameOnly = selectedEFilingCodes.CompareNameOnly;
            }

            public Request([CanBeNull] string stateCourtId, [NotNull]string countyId, [CanBeNull] string courtCode, [CanBeNull] string caseCategoryCode, bool isSubsequentCourtConfigurationPage, bool compareNameOnly)
            {
                CourtCode = courtCode;
                CaseCategoryCode = caseCategoryCode;
                IsSubsequentCourtConfigurationPage = isSubsequentCourtConfigurationPage;
                StateCourtId = stateCourtId;
                CountyId = countyId;
                CompareNameOnly = compareNameOnly;
            }

            [TsNull, CanBeNull]
            public string CourtCode { get; set; }
            [TsNull, CanBeNull]
            public string CaseCategoryCode { get; set; }
            public bool IsSubsequentCourtConfigurationPage { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(StateCourt))]
            public string StateCourtId { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
            public string CountyId { get; set; } = "";
            public bool CompareNameOnly { get; set; }
        }
    }
}