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
    public sealed class GetEFileTexasRemedyTypesAngular : RequestHandler<GetEFileTexasRemedyTypesAngular.Request, EFileTexasModel>
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasRemedyTypesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EFileTexasModel Get(string courtCode, string caseCategoryCode, County county, bool requestCompareNameOnly)
        {
            var eFileTexasConfigurations = GetEFileTexasConfigurationValues(new GetEFileTexasRemedyCodes.Request(courtCode, caseCategoryCode));
            var eFileTexas = new EFileTexasModel();
            if (!eFileTexasConfigurations.Item2.IsValid)
            {
                eFileTexas.Code.Alert = Alert.Failure(eFileTexasConfigurations.Item2.ToString());
                return eFileTexas;
            }

            eFileTexas.Values = eFileTexasConfigurations.Item1.Select(x => GetCodeModel(x.Code, x.Name)).ToList();
            if (!(county.EFileTexasRemedyType.Code is null))
            {
                var code = requestCompareNameOnly
                    ? eFileTexas.Values.FirstOrDefault(x => x.Value == county.EFileTexasRemedyType.Name)
                    : eFileTexas.Values.FirstOrDefault(x => x.Key == county.EFileTexasRemedyType.Code && x.Value == county.EFileTexasRemedyType.Name);
                if (!(code is null))
                {
                    eFileTexas.Code.Key = code.Key;
                    eFileTexas.Code.Value = code.Value;
                }
                else
                {
                    eFileTexas.Code.Alert = SetCodeNotFoundAlert(county.EFileTexasRemedyType.Name);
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

            return Get(request.CourtCode, request.CaseCategoryCode, county, request.CompareNameOnly);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFileTexasModel>
        {
            public Request()
            {
                // for json
            }

            public Request(SelectedEFilingCodes selectedEFilingCodes)
            {
                CaseCategoryCode = selectedEFilingCodes.CaseCategoryCode;
                CourtCode = selectedEFilingCodes.CourtCode;
                CompareNameOnly = selectedEFilingCodes.CompareNameOnly;
                CountyId = selectedEFilingCodes.CountyId.ToString();
            }

            public Request([NotNull] string countyId, [CanBeNull] string courtCode, [CanBeNull] string caseCategoryCode, bool compareNameOnly)
            {
                CourtCode = courtCode;
                CaseCategoryCode = caseCategoryCode;
                CountyId = countyId;
                CompareNameOnly = compareNameOnly;
            }

            [TsNull, CanBeNull]
            public string CourtCode { get; set; }
            [TsNull, CanBeNull]
            public string CaseCategoryCode { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
            public string CountyId { get; set; } = "";
            public bool CompareNameOnly { get; set; }
        }
    }
}