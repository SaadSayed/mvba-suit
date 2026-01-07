using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetDeputyAngular : RequestHandler<GetDeputyAngular.Request, DeputyModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDeputyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DeputyModel Get(LawOfficer lawOfficer)
        {
            return new DeputyModel
            {
                Name = lawOfficer.DeputyName,
                Alert = Alert.Success("Updated Deputy Officer")
            };
        }

        protected override DeputyModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DeputyModel
                {
                    Alert = alert
                };
            }

            var lawOfficer = _mediator.GetLawOfficer(request.SaleOfficerId); // checked

            return Get(lawOfficer);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DeputyModel>
        {
            public Request([NotNull] string saleOfficerId)
            {
                SaleOfficerId = saleOfficerId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(LawOfficer))]
            public string SaleOfficerId { get; }
        }
    }
}