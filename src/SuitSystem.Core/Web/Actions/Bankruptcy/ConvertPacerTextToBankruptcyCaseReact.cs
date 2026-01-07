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
    public sealed class ConvertPacerTextToBankruptcyCaseReact : RequestHandler<ConvertPacerTextToBankruptcyCaseReact.Request, ReactResponseModel<BankruptcyCaseReactModel>>
    {
        private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertPacerTextToBankruptcyCaseReact(
            IRepository repository,
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyCaseReactModel> Populate(string pacerSummary)
        {
            var bankruptcyCase = new BankruptcyCase();
            var notification = _mediator.Send(new TryPopulateBankruptcyCaseFromPacerText.Request(pacerSummary, bankruptcyCase, true)).Result;
            if (!notification.IsValid)
            {
                aeridyAndDeveloperLogger.Error(notification + pacerSummary);
                var alert = notification.ToAlert();
                alert.StatusCode = 200; // https://github.com/mvbalaw/mvba-suit/issues/827#issuecomment-3179689871
                return new ReactResponseModel<BankruptcyCaseReactModel>(null, alert);
            }
            bankruptcyCase.SigningAttorney = _mediator.Send(new TryGetBankruptcySigningAttorney.Request()).Result;
            var outputModel = _mediator.Send(new ConvertToBankruptcyCaseReactModel.Request(bankruptcyCase)).Result;
            return new ReactResponseModel<BankruptcyCaseReactModel>(outputModel, notification.ToAlert());
        }

        protected override ReactResponseModel<BankruptcyCaseReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyCaseReactModel>
                {
                    Alert = alert
                };
            }
            if (string.IsNullOrEmpty(request.PacerSummary.Trim()))
            {
                return new ReactResponseModel<BankruptcyCaseReactModel>(null, Alert.Warning("No Pacer Summary text to parse.", 400));
            }
            return Populate(request.PacerSummary);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyCaseReactModel>>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string PacerSummary { get; set; } = "";
        }
    }
}