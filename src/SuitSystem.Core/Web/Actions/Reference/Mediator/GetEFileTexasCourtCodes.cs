using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetEFileTexasCourtCodes : RequestHandler<GetEFileTexasCourtCodes.Request, EFileTexasModel>
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasCourtCodes(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EFileTexasModel Get(SelectedEFilingCodes selectedEFilingCodes)
        {
            var filingType = EFileTexasFilingType.GetFor(selectedEFilingCodes.FilingType);

            Tuple<IList<CourtInfo>, Notification> eFileTexasConfigurations;
            try
            {
                eFileTexasConfigurations = _mediator.Send(new GetEFileTexasCourtList.Request(filingType)).Result;
            }
            catch (Exception exception)
            {
                developerLogger.Error("Caught Exception in " + GetType().Name, exception);
                eFileTexasConfigurations = _mediator.Send(new GetEFileTexasCourtList.Request(filingType)).Result;
            }

            var eFileTexas = new EFileTexasModel();
            if (!eFileTexasConfigurations.Item2.IsValid)
            {
                eFileTexas.Code.Alert = eFileTexasConfigurations.Item2.ToAlert();
                return eFileTexas;
            }

            eFileTexas.Values = eFileTexasConfigurations.Item1.Select(x => GetCodeModel(x.Code, x.Name)).ToList();

            EFileTexasConfiguration eFileTexasCourt;
            if (selectedEFilingCodes.StateCourtId is null)
            {
                var county = _mediator.GetCounty(selectedEFilingCodes.CountyId);
                eFileTexasCourt = county.EFileTexasCourt;
            }
            else
            {
                var stateCourt = _mediator.GetStateCourt(selectedEFilingCodes.StateCourtId.Value);
                var county = _mediator.GetCounty(selectedEFilingCodes.CountyId);
                eFileTexasCourt = stateCourt.EFileTexasCourt(county);
            }

            if (!(eFileTexasCourt?.Code is null))
            {
                var code = selectedEFilingCodes.CompareNameOnly
                    ? eFileTexas.Values.FirstOrDefault(x => x.Value == eFileTexasCourt.Name)
                    : eFileTexas.Values.FirstOrDefault(x => x.Key == eFileTexasCourt.Code && x.Value == eFileTexasCourt.Name);
                if (!(code is null))
                {
                    eFileTexas.Code.Key = code.Key;
                    eFileTexas.Code.Value = code.Value;
                }
                else
                {
                    eFileTexas.Code.Alert = SetCodeNotFoundAlert(eFileTexasCourt.Name);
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

        protected override EFileTexasModel Handle(Request request)
        {
            return Get(request.SelectedEFilingCodes);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFileTexasModel>
        {
            public Request(SelectedEFilingCodes selectedEFilingCodes)
            {
                SelectedEFilingCodes = selectedEFilingCodes;
            }

            public SelectedEFilingCodes SelectedEFilingCodes { get; }
        }
    }
}