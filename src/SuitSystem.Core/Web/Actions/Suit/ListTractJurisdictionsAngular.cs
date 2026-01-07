using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class ListTractJurisdictionsAngular : RequestHandler<ListTractJurisdictionsAngular.Request, PropertySearchRequestAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListTractJurisdictionsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private PropertySearchRequestAngularModel Get(Tract tract)
        {
            return _mediator.Send(new GetPropertySearchRequestModelForTract.Request(tract)).Result;
        }

        protected override PropertySearchRequestAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new PropertySearchRequestAngularModel
                {
                    Alert = alert
                };
            }

            var tract = _mediator.GetTract(request.TractId); // checked

            return Get(tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PropertySearchRequestAngularModel>
        {
            public Request(string tractId)
            {
                TractId = tractId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Tract))]
            public string TractId { get; }
        }
    }
}