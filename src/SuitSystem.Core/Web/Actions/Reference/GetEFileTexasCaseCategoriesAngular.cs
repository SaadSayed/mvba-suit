using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetEFileTexasCaseCategoriesAngular : RequestHandler<GetEFileTexasCaseCategoriesAngular.Request, EFileTexasModel>
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasCaseCategoriesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EFileTexasModel Get(string courtCode, County county, [CanBeNull] StateCourt stateCourt, bool requestCompareNameOnly)
        {
            var eFileTexasConfigurations = GetEFileTexasConfigurationValues(new GetEFileTexasCaseCategories.Request(courtCode));
            var eFileTexas = new EFileTexasModel();
            if (!eFileTexasConfigurations.Item2.IsValid)
            {
                eFileTexas.Alert = Alert.Failure(eFileTexasConfigurations.ToString());
                return eFileTexas;
            }

            eFileTexas.Values = eFileTexasConfigurations.Item1.Select(x => GetCodeModel(x.Code, x.Name)).ToList();

            EFileTexasConfiguration eFileTexasCaseCategory;
            if (stateCourt is null)
            {
                eFileTexasCaseCategory = county.EFileTexasCaseCategory;
            }
            else
            {
                eFileTexasCaseCategory = stateCourt.EFileTexasCaseCategory(county);
            }

            if (!(eFileTexasCaseCategory?.Code is null))
            {
                var code = requestCompareNameOnly
                    ? eFileTexas.Values.FirstOrDefault(x => x.Value == eFileTexasCaseCategory.Name)
                    : eFileTexas.Values.FirstOrDefault(x => x.Key == eFileTexasCaseCategory.Code && x.Value == eFileTexasCaseCategory.Name);
                if (!(code is null))
                {
                    eFileTexas.Code.Key = code.Key;
                    eFileTexas.Code.Value = code.Value;
                }
                else
                {
                    eFileTexas.Code.Alert = SetCodeNotFoundAlert(eFileTexasCaseCategory.Name);
                }
            }

            return eFileTexas;
        }

        private Tuple<IList<T>, Notification> GetEFileTexasConfigurationValues<T>(IRequest<Tuple<IList<T>, Notification>> request)
            where T : IEFileTexasCode
        {
            Tuple<IList<T>, Notification> eFileTexasConfigurations;
            try
            {
                eFileTexasConfigurations = _mediator.Send(request).Result;
            }
            catch (Exception exception)
            {
                developerLogger.Error("Caught Exception in " + GetType().Name, exception);
                eFileTexasConfigurations = _mediator.Send(request).Result;
            }

            return eFileTexasConfigurations;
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

        protected override EFileTexasModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new EFileTexasModel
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

            return Get(request.CourtCode, county, stateCourt, request.CompareNameOnly);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFileTexasModel>
        {
            public Request()
            {
                // for json mapping
            }

            public Request(SelectedEFilingCodes selectedEFilingCodes)
            {
                StateCourtId = selectedEFilingCodes.StateCourtId?.ToString();
                CompareNameOnly = selectedEFilingCodes.CompareNameOnly;
                CountyId = selectedEFilingCodes.CountyId.ToString();
                CourtCode = selectedEFilingCodes.CourtCode;
            }

            public Request([CanBeNull] string stateCourtId, [NotNull] string countyId, [CanBeNull] string courtCode, bool compareNameOnly)
            {
                CourtCode = courtCode;
                CompareNameOnly = compareNameOnly;
                StateCourtId = stateCourtId;
                CountyId = countyId;
            }

            [TsNull, CanBeNull]
            public string CourtCode { get; set; }
            public bool CompareNameOnly { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(StateCourt))]
            public string StateCourtId { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
            public string CountyId { get; set; } = "";
        }
    }
}