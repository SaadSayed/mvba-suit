using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetLawOfficerAngular : RequestHandler<GetLawOfficerAngular.Request, AngularResponseModel<LawOfficerAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetLawOfficerAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<LawOfficerAngularModel> Edit(LawOfficer lawOfficer)
        {
            var model = _mediator.Send(new ConvertToLawOfficerAngularModel.Request(lawOfficer)).Result;
            return new AngularResponseModel<LawOfficerAngularModel>(model, Alert.Empty());
        }

        protected override AngularResponseModel<LawOfficerAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<LawOfficerAngularModel>(null, alert);
            }

            var lawOfficer = _mediator.GetLawOfficer(request.LawOfficerId); // checked

            return Edit(lawOfficer);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<LawOfficerAngularModel>>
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