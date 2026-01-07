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
    public sealed class GetBankruptcyPacerNameCorrectionModel : RequestHandler<GetBankruptcyPacerNameCorrectionModel.Request, ReactResponseModel<BankruptcyPacerNameCorrectionModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyPacerNameCorrectionModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyPacerNameCorrectionModel> Edit(BankruptcyPacerNameCorrection pacerNameCorrection)
        {
            var model = _mediator.Send(new ConvertToBankruptcyPacerNameCorrectionModel.Request(pacerNameCorrection)).Result;
            return new ReactResponseModel<BankruptcyPacerNameCorrectionModel>(model, Alert.Success(""));
        }

        protected override ReactResponseModel<BankruptcyPacerNameCorrectionModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyPacerNameCorrectionModel>
                {
                    Alert = alert
                };
            }
            var pacerNameCorrection = _mediator.GetBankruptcyPacerNameCorrection(request.BankruptcyPacerNameCorrectionId); // checked

            return Edit(pacerNameCorrection);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyPacerNameCorrectionModel>>
        {
            public Request([NotNull] string bankruptcyPacerNameCorrectionId)
            {
                BankruptcyPacerNameCorrectionId = bankruptcyPacerNameCorrectionId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyPacerNameCorrection))]
            public string BankruptcyPacerNameCorrectionId { get; }
        }
    }
}