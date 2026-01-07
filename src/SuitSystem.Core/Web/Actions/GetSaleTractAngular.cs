using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetSaleTractAngular : RequestHandler<GetSaleTractAngular.Request, SaleTractModel2>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSaleTractAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SaleTractModel2 Edit(SaleTract saleTract)
        {
            return _mediator.Send(new ConvertToSaleTractModel.Request(saleTract)).Result;
        }

        protected override SaleTractModel2 Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SaleTractModel2
                {
                    Alert = alert
                };
            }

            var saleTract = _mediator.GetSaleTract(request.SaleTractId); // checked

            return Edit(saleTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SaleTractModel2>
        {
            public Request([NotNull] string saleTractId)
            {
                SaleTractId = saleTractId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(SaleTract))]
            public string SaleTractId { get; }
        }
    }
}