using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToLegalAssistantReactModel : RequestHandler<ConvertToLegalAssistantReactModel.Request, LegalAssistantReactModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToLegalAssistantReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private LegalAssistantReactModel Convert(LegalAssistant legalAssistant)
        {
            var model = new LegalAssistantReactModel
            {
                Key = legalAssistant.Key,
                Name = legalAssistant.Name,
                Phone = _mediator.Send(new ConvertToReactPhoneModel.Request(legalAssistant.Phone)).Result,
                Active = legalAssistant.Active,
                Office = new KeyAndDescriptionReactModel(legalAssistant.Office),
                Alias = legalAssistant.Alias ?? "",
                LoginName = legalAssistant.LoginName,
                Signature = legalAssistant.Signature ?? ""
            };

            return model;
        }

        protected override LegalAssistantReactModel Handle(Request request)
        {
            return Convert(request.LegalAssistant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<LegalAssistantReactModel>
        {
            public Request([NotNull] LegalAssistant legalAssistant)
            {
                LegalAssistant = legalAssistant;
            }

            [CanBeNull]
            public LegalAssistant LegalAssistant { get; }
        }
    }
}