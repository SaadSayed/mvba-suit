using JetBrains.Annotations;

using MediatR;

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
    public sealed class UpdateBankruptcyClaimantAngular : RequestHandler<UpdateBankruptcyClaimantAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBankruptcyClaimantAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Update(Claimant claimant, bool requestIsFullClaimant, ClientNoticeStatusType newStatus, string requestComment)
        {
            claimant.IsFullClaimant = requestIsFullClaimant;

            if (claimant.ClientNoticeStatus != newStatus)
            {
                var user = _mediator.CurrentUser();
                var alert = _mediator.Send(new ChangeBankruptcyClaimantStatus.Request(claimant, newStatus, user, requestComment)).Result;
                if (!alert.IsSuccess())
                {
                    return alert;
                }
            }

            var saveAlert = _mediator.SaveToSqlServer(claimant);

            if (saveAlert.IsSuccess())
            {
                var bankruptcyCase = claimant.BankruptcyCase;
                bankruptcyCase.Claimants.NormalizeDisplayOrderNumbers();
                _mediator.SaveToSqlServer(bankruptcyCase);
            }

            return saveAlert.ToAlert("Claimant was successfully updated.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var claimant = _mediator.GetClaimant(request.Id); // checked

            var newStatus = ClientNoticeStatusType.GetDefault();
            if (!(request.ClientNoticeStatus?.SelectedValue?.Key is null))
            {
                newStatus = ClientNoticeStatusType.GetFor(request.ClientNoticeStatus.SelectedValue.Key); // checked
            }

            return Update(claimant, request.IsFullClaimant, newStatus, request.Comment);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public bool IsFullClaimant { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(ClientNoticeStatusType))]
            public DropDownListRequestModelHavingSelectedValueWithKey ClientNoticeStatus { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull, NotNull, ValidationType(typeof(Claimant))]
            public string Id { get; set; } = "";
            [TsNull, CanBeNull]
            public string Comment { get; set; }
        }
    }
}