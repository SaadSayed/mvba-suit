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
    public sealed class GetSuitCaseDetailsAngular : RequestHandler<GetSuitCaseDetailsAngular.Request, SuitCaseDetailsModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitCaseDetailsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SuitCaseDetailsModel Details(Case @case)
        {
            if (_mediator.Send(new GetSystemSettings.Request()).Result.EFilingIsEnabled)
            {
                // _mediator.Send(new GetEfileTexasCase.Request(@case)).Wait();
                _mediator.EnqueueRequestToUpdateServiceContactInfo(@case);
            }

            return _mediator.Send(new ConvertToSuitCaseDetailsModel.Request(@case)).Result;
        }

        protected override SuitCaseDetailsModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SuitCaseDetailsModel
                {
                    Alert = alert
                };
            }

            var @case = _mediator.GetSuitCase(request.CaseIdOrKey); // checked

            return Details(@case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseDetailsModel>
        {
            public Request(string caseIdOrKey)
            {
                CaseIdOrKey = caseIdOrKey;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Case), FieldValidationType.DomainTypeIdOrKey)]
            public string CaseIdOrKey { get; }
        }
    }
}