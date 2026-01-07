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
    public sealed class GetBankruptcyCourtModel : RequestHandler<GetBankruptcyCourtModel.Request, ReactResponseModel<BankruptcyCourtModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyCourtModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyCourtModel> Edit(BankruptcyCourt bankruptcyCourt)
        {
            var model = _mediator.Send(new ConvertToBankruptcyCourtModel.Request(bankruptcyCourt)).Result;
            return new ReactResponseModel<BankruptcyCourtModel>(model, Alert.Success(""));
        }

        protected override ReactResponseModel<BankruptcyCourtModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyCourtModel>
                {
                    Alert = alert
                };
            }

            var bankruptcyCourt = _mediator.GetBankruptcyCourt(request.BankruptcyCourtId); // checked

            return Edit(bankruptcyCourt);
        }


        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyCourtModel>>
        {
            public Request([NotNull] string bankruptcyCourtId)
            {
                BankruptcyCourtId = bankruptcyCourtId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCourt))]
            public string BankruptcyCourtId { get; }
        }
    }
}