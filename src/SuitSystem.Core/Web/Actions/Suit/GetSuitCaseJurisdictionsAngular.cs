using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class GetSuitCaseJurisdictionsAngular : RequestHandler<GetSuitCaseJurisdictionsAngular.Request, PropertySearchRequestAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitCaseJurisdictionsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private PropertySearchRequestAngularModel Get(int caseId)
        {
            var model = _mediator.Send(new GetPropertySearchRequestAngularModel.Request()).Result;
            {
                var jurisdictions = _mediator.Send(new GetJurisdictionsForCase.Request(caseId)).Result;
                model.Jurisdiction = new DropDownListModel
                {
                    Values = jurisdictions
                };
                model.CaseId = caseId;
            }

            return model;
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
            var @case = _mediator.GetSuitCase(request.CaseIdOrKey); // checked

            return Get(@case.Id);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PropertySearchRequestAngularModel>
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