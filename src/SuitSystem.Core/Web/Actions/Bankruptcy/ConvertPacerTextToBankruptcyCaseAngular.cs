using System;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class ConvertPacerTextToBankruptcyCaseAngular : RequestHandler<ConvertPacerTextToBankruptcyCaseAngular.Request, BankruptcyCaseEditAngularModel>
    {
        private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertPacerTextToBankruptcyCaseAngular(
            IRepository repository,
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyCaseEditAngularModel Populate(string pacerSummary)
        {
            var bankruptcyCase = new BankruptcyCase();
            var notification = _mediator.Send(new TryPopulateBankruptcyCaseFromPacerText.Request(pacerSummary, bankruptcyCase, true)).Result;
            if (!notification.IsValid)
            {
                aeridyAndDeveloperLogger.Error(notification + pacerSummary);
            }

            var outputModel = _mediator.Send(new ConvertToBankruptcyCaseEditAngularModel.Request(bankruptcyCase)).Result;
            outputModel.PacerSummary = pacerSummary;
            outputModel.Alert = notification.ToAlert();
            return outputModel;
        }

        protected override BankruptcyCaseEditAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BankruptcyCaseEditAngularModel
                {
                    Alert = alert
                };
            }
            if (request.PacerSummary.IsNullOrEmpty(true))
            {
                var bankruptcyCaseModel = _mediator.Send(new SetupBankruptcyCaseAngular.Request()).Result;
                bankruptcyCaseModel.Alert = Alert.Warning("No Pacer Summary text to parse.", 400);
                return bankruptcyCaseModel;
            }
            return Populate(request.PacerSummary);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCaseEditAngularModel>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string PacerSummary { get; set; } = "";
        }
    }
}