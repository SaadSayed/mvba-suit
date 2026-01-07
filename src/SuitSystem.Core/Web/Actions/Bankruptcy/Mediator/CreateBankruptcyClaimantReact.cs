using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class CreateBankruptcyClaimantReact : RequestHandler<CreateBankruptcyClaimantReact.Request, ReactResponseModel<BankruptcyClaimantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyClaimantReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyClaimantReactModel> Create(BankruptcyCase bankruptcyCase, Jurisdiction jurisdiction)
        {
            // make sure the jurisdiction is not already a claimant on this case
            var existingClaimants = bankruptcyCase.Claimants
                .Where(x => x.Jurisdiction.Key == jurisdiction.Key)
                .ToList();
            if (existingClaimants.Any())
            {
                // already a claimant
                return new ReactResponseModel<BankruptcyClaimantReactModel>
                {
                    Alert = Alert.Failure(jurisdiction.ContractSortName + " is already a Claimant.")
                };
            }

            // if not, save as a new claimant
            var claimant = new Claimant
            {
                BankruptcyCase = bankruptcyCase,
                Jurisdiction = jurisdiction,
                ClientNoticeStatus = ClientNoticeStatusType.GetDefault()
            };
            bankruptcyCase.Claimants.Add(claimant);
            var alert = _mediator.SaveToSqlServer(claimant);
            if (!alert.IsSuccess())
            {
                return new ReactResponseModel<BankruptcyClaimantReactModel>
                {
                    Alert = Alert.Failure(alert.Text, 500)
                };
            }

            var model = _mediator.Send(new ConvertToBankruptcyClaimantReactModel.Request(claimant)).Result;
            return new ReactResponseModel<BankruptcyClaimantReactModel>(model, Alert.Success("Claimant "+ jurisdiction.ContractSortName + " was saved."));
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
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked

            var jurisdiction = _mediator.GetJurisdiction(request.JurisdictionKey); // checked
            return Create(bankruptcyCase, jurisdiction);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyClaimantReactModel>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string JurisdictionKey { get; set; } = null;

            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string BankruptcyCaseId { get; set; } = null;
        }
    }
}