using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class UpdateLegalAssistantReact : RequestHandler<UpdateLegalAssistantReact.Request, ReactResponseModel<LegalAssistantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateLegalAssistantReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<LegalAssistantReactModel> Update(Request request)
        {
            var legalAssistant = _mediator.TryGetLegalAssistant(request.UserKey);
            // ReSharper disable once ConvertIfStatementToNullCoalescingExpression
            if (legalAssistant is null)
            {
                return new ReactResponseModel<LegalAssistantReactModel>
                {
                    Alert = Alert.Failure("User is not a legal assistant - cannot update.")
                };
            }
            legalAssistant.Active = request.Active;

            Populate(request, legalAssistant);

            var alert = _mediator.SaveToSqlServer(legalAssistant);
            var model = _mediator.Send(new ConvertToLegalAssistantReactModel.Request(legalAssistant)).Result;
            return new ReactResponseModel<LegalAssistantReactModel>(model, alert);
        }

        private void Populate(IHavePopulateLegalAssistantFieldsReact request, LegalAssistant legalAssistant)
        {
            // alphabetical
            legalAssistant.Name = request.Name;
            legalAssistant.Office = _mediator.GetOffice(request.OfficeKey); // checked
            legalAssistant.Phone = _mediator.Send(new ConvertToPhone.Request(request.Phone)).Result;
            legalAssistant.Signature = request.SignatureName;
            // end alphabetical
        }

        protected override ReactResponseModel<LegalAssistantReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<LegalAssistantReactModel>(null, alert);
            }
            return Update(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<LegalAssistantReactModel>>, IHavePopulateLegalAssistantFieldsReact
        {
            public Request([NotNull] string userKey,
                [NotNull] string officeKey,
                [NotNull] string name,
                [CanBeNull] RequestPhoneModel phone,
                [CanBeNull] string signatureName,
                bool active)
            {
                UserKey = userKey;
                OfficeKey = officeKey;
                Name = name;
                SignatureName = signatureName;
                Active = active;
                Phone = phone;
            }

            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string UserKey { get; }

            [TsNotNull]
            public string OfficeKey { get; }
            [TsNotNull]
            public string Name { get; }
            [TsNull]
            public string SignatureName { get; }
            public bool Active { get; }
            [TsNull]
            public RequestPhoneModel Phone { get; }
        }

    }
}