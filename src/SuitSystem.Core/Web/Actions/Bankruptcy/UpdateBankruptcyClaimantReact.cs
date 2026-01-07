using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class UpdateBankruptcyClaimantReact : RequestHandler<UpdateBankruptcyClaimantReact.Request, ReactResponseModel<BankruptcyClaimantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBankruptcyClaimantReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyClaimantReactModel> Update(Claimant claimant, bool requestIsFullClaimant, ClientNoticeStatusType newStatus, string requestComment)
        {
            claimant.IsFullClaimant = requestIsFullClaimant;

            if (claimant.ClientNoticeStatus != newStatus)
            {
                var user = _mediator.CurrentUser();
                var alert = _mediator.Send(new ChangeBankruptcyClaimantStatus.Request(claimant, newStatus, user, requestComment)).Result;
                if (!alert.IsSuccess())
                {
                    return new ReactResponseModel<BankruptcyClaimantReactModel>
                    {
                        Alert = alert
                    };
                }
            }

            var saveAlert = _mediator.SaveToSqlServer(claimant);
            if (saveAlert.IsSuccess())
            {
                var bankruptcyCase = claimant.BankruptcyCase;
                bankruptcyCase.Claimants.NormalizeDisplayOrderNumbers();
                _mediator.SaveToSqlServer(bankruptcyCase);
            }
            var model = _mediator.Send(new ConvertToBankruptcyClaimantReactModel.Request(claimant)).Result;
            var updateAlert = saveAlert.ToAlert("Claimant was successfully updated.");
            return new ReactResponseModel<BankruptcyClaimantReactModel>(model, updateAlert);
        }

        protected override ReactResponseModel<BankruptcyClaimantReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyClaimantReactModel>
                {
                    Alert = alert
                };
            }

            var claimant = _mediator.GetClaimant(request.Id); // checked

            var newStatus = ClientNoticeStatusType.GetFor(request.ClientNoticeStatusKey).OrDefault(); // checked

            return Update(claimant, request.IsFullClaimant, newStatus, request.Comment);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyClaimantReactModel>>
        {
            public bool IsFullClaimant { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(ClientNoticeStatusType))]
            public string ClientNoticeStatusKey { get; set; } = null;
            [TsNotNull, NotNull, ValidationType(typeof(Claimant))]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string Id { get; set; } = null;
            [TsNull, CanBeNull]
            public string Comment { get; set; }
        }
    }
}