using System;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetEFileTexasCaseCategoryCode : RequestHandler<GetEFileTexasCaseCategoryCode.Request, Tuple<string, Notification>>
    {
        private static readonly ILog eFileActivityLogger = LogManager.GetLogger(ChatEFileActivityAppender.ConfigLabel);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasCaseCategoryCode(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<string, Notification> Get(Case @case)
        {
            var lookupResult = _mediator.LookupCaseInEFileTexas(@case);
            var configuredCaseCategoryCode = ConvertCaseToCivilCaseFiling.GetCaseCategoryCode(@case);
            if (lookupResult.Item2.IsValid && !(lookupResult.Item1 is null))
            {
                var remoteCaseCategoryCode = lookupResult.Item1.CaseCategoryCode;
                if (remoteCaseCategoryCode != configuredCaseCategoryCode)
                {
                    eFileActivityLogger.Warn("eFileTexas returned case category code " + remoteCaseCategoryCode + " instead of configured code " + configuredCaseCategoryCode + " for " + @case.GetCaseNumber() + " - using it");
                    return new Tuple<string, Notification>(remoteCaseCategoryCode, Notification.Empty);
                }
            }

            return new Tuple<string, Notification>(configuredCaseCategoryCode, Notification.Empty);
        }

        protected override Tuple<string, Notification> Handle(Request request)
        {
            return Get(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<string, Notification>>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}