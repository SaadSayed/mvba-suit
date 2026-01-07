using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateBankruptcyCourt : RequestHandler<UpdateBankruptcyCourt.Request, ReactResponseModel<BankruptcyCourtModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBankruptcyCourt(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyCourtModel> Update(BankruptcyCourt bankruptcyCourt, IHaveUpdateBankruptcyCourtFields request)
        {

            var populateAlert = _mediator.Send(new PopulateBankruptcyCourt.Request(request, bankruptcyCourt)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<BankruptcyCourtModel>(null, populateAlert);
            }

            bankruptcyCourt.Inactive = request.Inactive;
            var notification = _mediator.SaveToSqlServer(bankruptcyCourt);
            var alert = notification.BuildAlert<BankruptcyCourt>(Operation.Save);
            var model = _mediator.Send(new ConvertToBankruptcyCourtModel.Request(bankruptcyCourt)).Result;
            return new ReactResponseModel<BankruptcyCourtModel>(model, alert);
        }

        protected override ReactResponseModel<BankruptcyCourtModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyCourtModel>(null, alert);
            }

            var bankruptcyCourt = _mediator.GetBankruptcyCourt(request.Id); // checked

            return Update(bankruptcyCourt, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyCourtModel>>, IHaveUpdateBankruptcyCourtFields
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCourt))]
            public string Id { get; set; } = "";
            [TsNotNull]
            public string City { get; set; } = "";
            [TsNull]
            public string District { get; set; }
            [TsNull]
            public string Division { get; set; }
            [TsNotNull]
            public string StateKey { get; set; } = "";
            public bool Inactive { get; set; }
        }
    }
}