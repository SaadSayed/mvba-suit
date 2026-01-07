using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class LoadSubjurisdictionsForJurisdictionOrderedByContractSortName : RequestHandler<LoadSubjurisdictionsForJurisdictionOrderedByContractSortName.Request, MultiSelectModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public LoadSubjurisdictionsForJurisdictionOrderedByContractSortName(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private MultiSelectModel Load(Request request)
        {
            var key = request.Jurisdiction?.SelectedValue?.Key;
            var id = request.Jurisdiction?.SelectedValue?.Id ?? 0;

            var jurisdictionIdOrKey = !string.IsNullOrEmpty(key) ? key : id.ToString();
            var multiSelectModel = _mediator.Send(new GetSubjurisdictionsForJurisdictionMultiSelectAngular.Request(jurisdictionIdOrKey, true)).Result;
            return multiSelectModel;
        }

        protected override MultiSelectModel Handle(Request request)
        {
            return Load(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<MultiSelectModel>
        {
            public DropDownListRequestModelHavingSelectedValueWithIdOrKey Jurisdiction { get; set; } = new DropDownListRequestModelHavingSelectedValueWithIdOrKey();
        }
    }
}