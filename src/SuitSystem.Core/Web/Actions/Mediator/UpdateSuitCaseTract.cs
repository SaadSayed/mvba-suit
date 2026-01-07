using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class UpdateSuitCaseTract : RequestHandler<UpdateSuitCaseTract.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateSuitCaseTract(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Save(IHaveUpdateSuitTractFields request)
        {
            var tract = _mediator.GetTract(request.Id);

            if (tract.HasBeenDismissed)
            {
                return Alert.Failure("Cannot save a tract that has been dismissed.");
            }

            var defendantsBefore = tract.Defendants.ToHashSet();

            tract = _mediator.Send(new ConvertToSuitCaseTract.Request(request, tract)).Result;

            var defendantsAfter = tract.Defendants.ToHashSet();

            var @case = tract.Case;
            @case.Tracts.Add(tract);

            var notification = _mediator.SaveToSqlServer(tract);
            if (notification.IsSuccess())
            {
                var selectedTractTaxRecordIds = request.MobileHomeLien.TaxRecords.Where(x => x.Selected).Select(x => x.TaxRecordId).ToHashSet();
                var toUnlink = tract.TractPropertyAccounts.SelectMany(x => x.TractTaxRecords)
                    .Where(x => x.IsMobileHome)
                    .Where(x => !selectedTractTaxRecordIds.Contains(x.Id))
                    .ToList();
                foreach (var taxRecord in toUnlink)
                {
                    taxRecord.IsMobileHome = false;
                    _mediator.SaveToSqlServer(taxRecord);
                }

                var toLink = tract.TractPropertyAccounts.SelectMany(x => x.TractTaxRecords)
                    .Where(x => !x.IsMobileHome)
                    .Where(x => selectedTractTaxRecordIds.Contains(x.Id))
                    .ToList();

                foreach (var taxRecord in toLink)
                {
                    taxRecord.IsMobileHome = true;
                    _mediator.SaveToSqlServer(taxRecord);
                }

                foreach (var unlinkedDefendant in defendantsBefore.Where(x => !defendantsAfter.Contains(x)))
                {
                    _mediator.SaveToSqlServer(unlinkedDefendant);
                }

                foreach (var newlyLinkedDefendant in defendantsAfter.Where(x => !defendantsBefore.Contains(x)))
                {
                    _mediator.SaveToSqlServer(newlyLinkedDefendant);
                }
            }

            return notification.BuildAlert<Tract>(Operation.Save);
        }

        protected override Alert Handle(Request request)
        {
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveUpdateSuitTractFields
        {
            public Request(int id, [CanBeNull] string caseId, string accountNumber, string deedReference, string assessedName, string legalDescription, decimal? marketValue, DropDownListRequestModelHavingSelectedValueWithKey propertyType, IList<SelectedValueWithIdAndSelected> tractDefendants, MobileHomeLienRequestModel mobileHomeLien, NonMvbaClientTractAngularModel nonMvbaClient, string enterprisePropertyAccountId, AddressRequestModel situsAddress)
            {
                Id = id;
                CaseId = caseId;
                AccountNumber = accountNumber;
                DeedReference = deedReference;
                AssessedName = assessedName;
                LegalDescription = legalDescription;
                MarketValue = marketValue;
                PropertyType = propertyType;
                TractDefendants = tractDefendants;
                MobileHomeLien = mobileHomeLien;
                NonMvbaClient = nonMvbaClient;
                EnterprisePropertyAccountId = enterprisePropertyAccountId;
                SitusAddress = situsAddress;
            }

            public int Id { get; set; }
            [CanBeNull]
            public string CaseId { get; set; }
            public string AccountNumber { get; set; }
            public string DeedReference { get; set; }
            public string AssessedName { get; set; }
            public string LegalDescription { get; set; }
            public AddressRequestModel SitusAddress { get; set; }
            public decimal? MarketValue { get; set; }
            public DropDownListRequestModelHavingSelectedValueWithKey PropertyType { get; set; }
            public IList<SelectedValueWithIdAndSelected> TractDefendants { get; set; }
            public MobileHomeLienRequestModel MobileHomeLien { get; set; }
            public NonMvbaClientTractAngularModel NonMvbaClient { get; set; }
            public string EnterprisePropertyAccountId { get; set; }
        }
    }
}