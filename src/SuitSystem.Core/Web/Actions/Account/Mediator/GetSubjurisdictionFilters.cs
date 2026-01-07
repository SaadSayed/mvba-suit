using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GetSubjurisdictionFilters : RequestHandler<GetSubjurisdictionFilters.Request, DropDownListModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSubjurisdictionFilters(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DropDownListModel Get(SubstantialListRequestModel requestModel)
        {
            if (requestModel.SelectSubjurisdictions)
            {
                return new DropDownListModel
                {
                    Values = requestModel.Subjurisdiction.SelectedValues,
                    SelectedValue = requestModel.FilterBySubjurisdiction.SelectedValue
                };
            }

            return new DropDownListModel
            {
                Values = _mediator.Send(new GetSubjurisdictions.Request(requestModel)).Result,
                SelectedValue = requestModel.FilterBySubjurisdiction.SelectedValue
            };
        }

        protected override DropDownListModel Handle(Request request)
        {
            return Get(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DropDownListModel>
        {
            public Request(SubstantialListRequestModel model)
            {
                Model = model;
            }

            public SubstantialListRequestModel Model { get; }
        }
    }
}