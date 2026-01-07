using System;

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
    public sealed class SetupSubjurisdictionAngular : RequestHandler<SetupSubjurisdictionAngular.Request, SubjurisdictionModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupSubjurisdictionAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SubjurisdictionModel New(Jurisdiction jurisdiction)
        {
            var subjurisdiction = new Subjurisdiction
            {
                Jurisdiction = jurisdiction
            };
            var subjurisdictionModel = _mediator.Send(new ConvertToSubjurisdictionModel.Request(subjurisdiction)).Result;
            return subjurisdictionModel;
        }

        protected override SubjurisdictionModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SubjurisdictionModel
                {
                    Alert = alert
                };
            }
            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.JurisdictionId); // checked
            return New(jurisdiction);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SubjurisdictionModel>
        {
            public Request(string jurisdictionId)
            {
                JurisdictionId = jurisdictionId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeId)]
            public string JurisdictionId { get; }
        }
    }
}