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
    public sealed class GetAttorneyAngular : RequestHandler<GetAttorneyAngular.Request, AttorneyAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAttorneyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AttorneyAngularModel Edit(Attorney attorney)
        {
            var attorneyModel = _mediator.Send(new ConvertToAttorneyAngularModel.Request(attorney)).Result;
            return attorneyModel;
        }

        protected override AttorneyAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AttorneyAngularModel
                {
                    Alert = alert
                };
            }

            var attorney = _mediator.GetAttorney(request.AttorneyId); // checked

            return Edit(attorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AttorneyAngularModel>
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