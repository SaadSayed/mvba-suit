using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetSubjurisdictionsForJurisdictionAngular : RequestHandler<GetSubjurisdictionsForJurisdictionAngular.Request, MultiSelectModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSubjurisdictionsForJurisdictionAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private MultiSelectModel Get(string jurisdictionKey)
        {
            var multiSelectModel = _mediator.Send(new GetSubjurisdictionsForJurisdictionMultiSelectAngular.Request(jurisdictionKey, false, false, false)).Result;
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
            var jurisdictionKey = request.Jurisdiction.SelectedValues.First().Key; // checked

            return Get(jurisdictionKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<MultiSelectModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public MultiSelectRequestModelHavingSelectedValuesWithKey Jurisdiction { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
        }
    }
}