using System.Collections.Generic;
using System.Text;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class CreateMultipleBankruptcyClaimantsReact : RequestHandler<CreateMultipleBankruptcyClaimantsReact.Request, ReactResponseListModel<BankruptcyClaimantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateMultipleBankruptcyClaimantsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<BankruptcyClaimantReactModel> Create(string bankruptcyCaseId, IList<string> jurisdictionKeys)
        {
            var message = new StringBuilder();
            var items = new List<BankruptcyClaimantReactModel>();
            foreach (var jurisdictionKeyOrId in jurisdictionKeys)
            {
                var jurisdiction = _mediator.TryGetJurisdiction(new Identifier(jurisdictionKeyOrId));
                if (jurisdiction is null)
                {
                    return new ReactResponseListModel<BankruptcyClaimantReactModel>(null, Alert.Failure("'" + jurisdictionKeyOrId + "' is not a valid Jurisdiction Key or Id."));
                }
                var subResult = _mediator.Send(new CreateBankruptcyClaimantReact.Request
                {
                    BankruptcyCaseId = bankruptcyCaseId,
                    JurisdictionKey = jurisdiction.Key
                }).Result;
                if (message.Length > 0)
                {
                    message.Append(' ');
                }
                if (subResult.Alert.IsSuccess())
                {
                    message.Append(subResult.Alert.Text);
                    items.Add(subResult.Item);
                }
                else
                {
                    message.Append(subResult.Alert.Text);
                }
            }

            var alert = new Alert(Alert.SuccessAlertType, message.ToString());
            return new ReactResponseListModel<BankruptcyClaimantReactModel>(items, alert);
        }

        protected override ReactResponseListModel<BankruptcyClaimantReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<BankruptcyClaimantReactModel>
                {
                    Alert = alert
                };
            }
            
            return Create(request.BankruptcyCaseId, request.JurisdictionKeys);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<BankruptcyClaimantReactModel>>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeIdOrKey)] // todo change field name
            // ReSharper disable once AssignNullToNotNullAttribute
            public IList<string> JurisdictionKeys { get; set; } = new List<string>();

            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string BankruptcyCaseId { get; set; } = null;
        }
    }
}