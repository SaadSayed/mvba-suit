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
    public sealed class GetCommonBankruptcyAttorneyAngular : RequestHandler<GetCommonBankruptcyAttorneyAngular.Request, BankruptcyAttorneyContactAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCommonBankruptcyAttorneyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyAttorneyContactAngularModel Get(CommonBankruptcyAttorney commonBankruptcyAttorney)
        {
            return _mediator.Send(new ConvertToBankruptcyAttorneyContactModel.Request(commonBankruptcyAttorney)).Result;
        }

        protected override BankruptcyAttorneyContactAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BankruptcyAttorneyContactAngularModel
                {
                    Alert = alert
                };
            }

            var commonBankruptcyAttorney = _mediator.GetCommonBankruptcyAttorney(request.BankruptcyAttorneyId); // checked
            
            return Get(commonBankruptcyAttorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyAttorneyContactAngularModel>
        {
            public Request(string bankruptcyAttorneyId)
            {
                BankruptcyAttorneyId = bankruptcyAttorneyId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(CommonBankruptcyAttorney))]
            public string BankruptcyAttorneyId { get; }
        }
    }
}