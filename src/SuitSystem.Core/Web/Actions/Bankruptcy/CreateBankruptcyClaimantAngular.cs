using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class CreateBankruptcyClaimantAngular : RequestHandler<CreateBankruptcyClaimantAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyClaimantAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Save(BankruptcyCase bankruptcyCase, IList<string> jurisdictionKeys)
        {
            var jurisdictionLookup = new Dictionary<string, Jurisdiction>();
            foreach (var jurisdictionKey in jurisdictionKeys.Distinct())
            {
                var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(jurisdictionKey); // checked
                jurisdictionLookup.Add(jurisdictionKey, jurisdiction);
            }

            var notification = Notification.Empty;
            foreach (var jurisdictionKey in jurisdictionKeys)
            {
                // make sure this jurisdiction is not already a claimant
                var existingClaimants = _mediator.GetAllClaimants()
                    .Where(x => x.Jurisdiction.Key == jurisdictionKey)
                    .Where(x => x.BankruptcyCase.Id == bankruptcyCase.Id)
                    .ToList();
                // if not, save as a claimant
                if (existingClaimants.Any())
                {
                    // already a claimant
                    notification.Add(Notification.ErrorFor("Jurisdiction "+jurisdictionKey+" is already a Claimant"));
                }

                var claimant = new Claimant
                {
                    BankruptcyCase = bankruptcyCase,
                    Jurisdiction = jurisdictionLookup[jurisdictionKey],
                    ClientNoticeStatus = ClientNoticeStatusType.GetDefault()
                };
                bankruptcyCase.Claimants.Add(claimant);
                notification.Add(_mediator.SaveToSqlServer(claimant).ToNotification());
            }

            return notification.BuildAlert<Claimant>(Operation.Save);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked

            var jurisdictionKeys = request.Jurisdictions
                .Where(x => x.Selected && !x.Disabled)
                .Select(x => x.Key)
                .ToList();
            if (!jurisdictionKeys.Any())
            {
                return Alert.Failure("Please pick at least one Jurisdiction to save the Claimant.");
            }

            return Save(bankruptcyCase, jurisdictionKeys);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey), ValidationFieldLabel("Jurisdiction")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<Trinary> Jurisdictions { get; set; } = new List<Trinary>();

            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; set; } = "";
        }
    }
}