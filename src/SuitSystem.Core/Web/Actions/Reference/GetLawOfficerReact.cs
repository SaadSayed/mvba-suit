using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetLawOfficerReact : RequestHandler<GetLawOfficerReact.Request, ReactResponseModel<LawOfficerReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetLawOfficerReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<LawOfficerReactModel> Edit(LawOfficer lawOfficer)
        {
            var model = _mediator.Send(new ConvertToLawOfficerReactModel.Request(lawOfficer)).Result;
            return new ReactResponseModel<LawOfficerReactModel>(model, Alert.Empty());
        }

        protected override ReactResponseModel<LawOfficerReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<LawOfficerReactModel>(null, alert);
            }

            var lawOfficer = _mediator.GetLawOfficer(request.LawOfficerId); // checked

            return Edit(lawOfficer);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<LawOfficerReactModel>>
        {
            public Request([NotNull] string lawOfficerId)
            {
                LawOfficerId = lawOfficerId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(LawOfficer))]
            public string LawOfficerId { get; }
        }
    }
}