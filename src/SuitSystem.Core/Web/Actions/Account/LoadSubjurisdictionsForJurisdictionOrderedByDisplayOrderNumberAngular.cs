using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class LoadSubjurisdictionsForJurisdictionOrderedByDisplayOrderNumberAngular : RequestHandler<LoadSubjurisdictionsForJurisdictionOrderedByDisplayOrderNumberAngular.Request, MultiSelectModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public LoadSubjurisdictionsForJurisdictionOrderedByDisplayOrderNumberAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private MultiSelectModel Load(Request request)
        {
            var key = request.Jurisdiction?.SelectedValue?.Key;
            var id = request.Jurisdiction?.SelectedValue?.Id ?? 0;

            var jurisdictionIdOrKey = !string.IsNullOrEmpty(key) ? key : id.ToString();
            var multiSelectModel = _mediator.Send(new GetSubjurisdictionsForJurisdictionMultiSelectAngular.Request(jurisdictionIdOrKey, false)).Result;
            return multiSelectModel;
        }

        protected override MultiSelectModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new MultiSelectModel
                {
                    Alert = alert
                };
            }
            return Load(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<MultiSelectModel>
        {
            [TsNull, CanBeNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeIdOrKey)]
            public DropDownListRequestModelHavingSelectedValueWithIdOrKey Jurisdiction { get; set; } = new DropDownListRequestModelHavingSelectedValueWithIdOrKey();
        }
    }
}