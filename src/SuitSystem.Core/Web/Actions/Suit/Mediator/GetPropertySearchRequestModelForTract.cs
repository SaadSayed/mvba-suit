using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetPropertySearchRequestModelForTract : RequestHandler<GetPropertySearchRequestModelForTract.Request, PropertySearchRequestAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetPropertySearchRequestModelForTract(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private PropertySearchRequestAngularModel Get(Tract tract)
        {
            var model = _mediator.Send(new GetPropertySearchRequestAngularModel.Request()).Result;
            var jurisdictions = _mediator.Send(new GetJurisdictionsForTract.Request(tract)).Result;
            model.TractId = tract.Id;
            model.Jurisdiction = new DropDownListModel
            {
                Values = jurisdictions
            };
            return model;
        }

        protected override PropertySearchRequestAngularModel Handle(Request request)
        {
            return Get(request.Tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PropertySearchRequestAngularModel>
        {
            public Request([NotNull] Tract tract)
            {
                Tract = tract;
            }

            public Tract Tract { get; }
        }
    }
}