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
    public sealed class GetClerk : RequestHandler<GetClerk.Request, ReactResponseModel<ClerkModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetClerk(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<ClerkModel> Edit(Clerk clerk)
        {
            var clerkModel = _mediator.Send(new ConvertToClerkModel.Request(clerk)).Result;
            return new ReactResponseModel<ClerkModel>(clerkModel, Alert.Success(""));
        }

        protected override ReactResponseModel<ClerkModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<ClerkModel>(null, alert);
            }

            var clerk = _mediator.GetClerk(request.Id); // checked

            return Edit(clerk);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<ClerkModel>>, IHaveId
        {
            public Request([NotNull] string id)
            {
                Id = id;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Clerk))]
            public string Id { get; }
        }
    }
}