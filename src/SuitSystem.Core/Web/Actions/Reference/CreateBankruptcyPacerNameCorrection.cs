using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateBankruptcyPacerNameCorrection : RequestHandler<CreateBankruptcyPacerNameCorrection.Request, ReactResponseModel<BankruptcyPacerNameCorrectionModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyPacerNameCorrection(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyPacerNameCorrectionModel> Save(IHavePopulateBankruptcyPacerNameCorrectionFields request)
        {
            var bankruptcyPacerNameCorrection = new BankruptcyPacerNameCorrection();
            var populateAlert = _mediator.Send(new PopulateBankruptcyPacerNameCorrection.Request(request, bankruptcyPacerNameCorrection)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<BankruptcyPacerNameCorrectionModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(bankruptcyPacerNameCorrection);
            var alert = notification.BuildAlert<BankruptcyPacerNameCorrection>(Operation.Save);

            var model = _mediator.Send(new ConvertToBankruptcyPacerNameCorrectionModel.Request(bankruptcyPacerNameCorrection)).Result;
            return new ReactResponseModel<BankruptcyPacerNameCorrectionModel>(model, alert);
        }

        protected override ReactResponseModel<BankruptcyPacerNameCorrectionModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyPacerNameCorrectionModel>(null, alert);
            }
            return Save(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyPacerNameCorrectionModel>>, IHavePopulateBankruptcyPacerNameCorrectionFields
        {
            [TsNotNull]
            public string PacerName { get; set; } = "";
            [TsNotNull]
            public string CorrectedName { get; set; } = "";
        }
    }
}