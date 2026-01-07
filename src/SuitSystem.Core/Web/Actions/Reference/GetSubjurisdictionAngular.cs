using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetSubjurisdictionAngular : RequestHandler<GetSubjurisdictionAngular.Request, SubjurisdictionModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSubjurisdictionAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SubjurisdictionModel Edit(Subjurisdiction subjurisdiction)
        {
            var model = _mediator.Send(new ConvertToSubjurisdictionModel.Request(subjurisdiction)).Result;
            return model;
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
            var (subjurisdiction, subjurisdictionAlert) = _mediator.TryGetSubjurisdictionOrAlert(request.SubjurisdictionId);
            if (subjurisdiction is null)
            {
                return new SubjurisdictionModel
                {
                    Alert = subjurisdictionAlert
                };
            }
            return Edit(subjurisdiction);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SubjurisdictionModel>
        {
            public Request(string subjurisdictionId)
            {
                SubjurisdictionId = subjurisdictionId;
            }

            [TsNotNull, NotNull]
            public string SubjurisdictionId { get; }
        }
    }
}