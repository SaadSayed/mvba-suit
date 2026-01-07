using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetJurisdictionAngular : RequestHandler<GetJurisdictionAngular.Request, JurisdictionAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetJurisdictionAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private JurisdictionAngularModel Edit(Jurisdiction jurisdiction)
        {
            var model = _mediator.Send(new ConvertToJurisdictionAngularModel.Request(jurisdiction)).Result;
            return model;
        }

        protected override JurisdictionAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new JurisdictionAngularModel
                {
                    Alert = alert
                };
            }
            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.Id); // checked
            return Edit(jurisdiction);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<JurisdictionAngularModel>
        {
            public Request(string id)
            {
                Id = id;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeIdOrKey)]
            public string Id { get; }
        }
    }
}