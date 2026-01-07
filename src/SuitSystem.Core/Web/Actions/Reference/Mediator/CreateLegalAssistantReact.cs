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
    public sealed class CreateLegalAssistantReact : RequestHandler<CreateLegalAssistantReact.Request, ReactResponseModel<LegalAssistantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateLegalAssistantReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<LegalAssistantReactModel> Create(Request request)
        {
            var legalAssistant = _mediator.TryGetLegalAssistant(request.ClonedUserKey ?? request.UserKey);
            // ReSharper disable once ConvertIfStatementToNullCoalescingExpression
            if (legalAssistant is null)
            {
                legalAssistant = _mediator.TryGetLegalAssistant(request.UserKey) ?? new LegalAssistant();
            }
            legalAssistant.LoginName = request.LoginName;

            legalAssistant.Key = User.CreateKey(request.ClonedUserKey ?? request.UserKey); // important when cloning user
            Populate(request, legalAssistant);

            var alert = _mediator.SaveToSqlServer(legalAssistant);
            var model = _mediator.Send(new ConvertToLegalAssistantReactModel.Request(legalAssistant)).Result;
            return new ReactResponseModel<LegalAssistantReactModel>(model, alert);
        }

        private void Populate(IHavePopulateLegalAssistantFieldsReact request, LegalAssistant legalAssistant)
        {
            // alphabetical
            legalAssistant.Active = true;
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
            return Create(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<LegalAssistantReactModel>>, IHavePopulateLegalAssistantFieldsReact
        {
            public Request([CanBeNull] string clonedUserKey,
                [NotNull] string userKey,
                [NotNull] string loginName,
                [NotNull] string officeKey,
                [NotNull] string name,
                [CanBeNull] RequestPhoneModel phone,
                [CanBeNull] string signatureName)
            {
                ClonedUserKey = clonedUserKey;
                UserKey = userKey;
                LoginName = loginName;
                OfficeKey = officeKey;
                Name = name;
                SignatureName = signatureName;
                Phone = phone;
            }

            [TsNull, CanBeNull]
            public string ClonedUserKey { get; }
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string UserKey { get; }

            [TsNotNull, ValidationRequireNonEmpty]
            public string LoginName { get; }
            [TsNotNull]
            public string OfficeKey { get; }
            [TsNotNull]
            public string Name { get; }
            [TsNull]
            public string SignatureName { get; }
            [TsNull]
            public RequestPhoneModel Phone { get; }
        }

    }
}