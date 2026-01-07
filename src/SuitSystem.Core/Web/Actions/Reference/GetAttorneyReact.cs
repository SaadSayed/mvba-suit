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
    public sealed class GetAttorneyReact : RequestHandler<GetAttorneyReact.Request, ReactResponseModel<AttorneyReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAttorneyReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<AttorneyReactModel> Edit(Attorney attorney)
        {
            var attorneyModel = _mediator.Send(new ConvertToAttorneyReactModel.Request(attorney)).Result;
            return new ReactResponseModel<AttorneyReactModel>(attorneyModel, Alert.Empty());
        }

        protected override ReactResponseModel<AttorneyReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<AttorneyReactModel>
                {
                    Alert = alert
                };
            }

            var attorney = _mediator.GetAttorney(request.AttorneyId); // checked

            return Edit(attorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<AttorneyReactModel>>
        {
            public Request([NotNull] string attorneyId)
            {
                AttorneyId = attorneyId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Attorney), FieldValidationType.DomainTypeId)]
            public string AttorneyId { get; }
        }
    }
}