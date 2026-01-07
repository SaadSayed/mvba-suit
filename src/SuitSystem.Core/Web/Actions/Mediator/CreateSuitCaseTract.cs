using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class CreateSuitCaseTract : RequestHandler<CreateSuitCaseTract.Request, Tuple<int, Notification>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateSuitCaseTract(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<int, Notification> Save(IHaveCreateSuitTractFields request)
        {
            var @case = request.Case;
            var accountNumberJurisdictionLookup = @case.Tracts
                .SelectMany(x => TractPropertyAccountFilter.All.GetFrom(x))
                .Select(x => x.EnterprisePropertyAccountId)
                .ToHashSet();

            EnterprisePropertyAccount enterprisePropertyAccount = null;
            Tract tract = null;
            if (!string.IsNullOrEmpty(request.EnterprisePropertyAccountId))
            {
                enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(request.EnterprisePropertyAccountId);
                if (!(enterprisePropertyAccount is null))
                {
                    tract = _mediator.Send(new ConvertToSuitCaseTract.Request(enterprisePropertyAccount)).Result;
                }

                tract = _mediator.Send(new ConvertToSuitCaseTract.Request(request, tract ?? new Tract())).Result;
            }

            if (tract is null)
            {
                tract = new Tract
                {
                    Case = @case
                };
                tract.Case.Tracts.Add(tract);
                tract = _mediator.Send(new ConvertToSuitCaseTract.Request(request, tract)).Result;
            }

            if (@case.Inactive)
            {
                return new Tuple<int, Notification>(0, Notification.ErrorFor("Cannot save a tract on a case that has been dismissed."));
            }

            Notification notification;
            var duplicates = TractPropertyAccountFilter.All.GetFrom(tract)
                .Where(x => accountNumberJurisdictionLookup.Contains(x.EnterprisePropertyAccountId))
                .ToList();
            if (duplicates.Any())
            {
                notification = Notification.ErrorFor("Cannot add duplicate Property Accounts to the same case (" + duplicates.Select(x => x.AccountNumber).Join(", ") + ").");
            }
            else
            {
                @case.Tracts.Add(tract);
                notification = _mediator.SaveToSqlServer(tract).ToNotification();

                foreach (var defendant in tract.Defendants)
                {
                    _mediator.SaveToSqlServer(defendant);
                }
            }

            var result = new Tuple<int, Notification>(tract.Id, notification);
            if (notification.IsValid)
            {
                var newPlaintiffCount = _mediator.Send(new AddTractParties.Request(tract, tract.Case, tract.Case.Parties.ToArray())).Result;
                if (newPlaintiffCount > 0)
                {
                    result.Item2.Add(Notification.WarningFor(new PlaintiffsAddedToLockedCaseWarningAlert(notification.BuildAlert<Tract>(Operation.Save), newPlaintiffCount).Text));
                }

                if (!(enterprisePropertyAccount is null))
                {
                    _mediator.Send(new LinkAccountToSuit.Request(@case, enterprisePropertyAccount)).Wait();
                }
            }

            return result;
        }

        protected override Tuple<int, Notification> Handle(Request request)
        {
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<int, Notification>>, IHaveCreateSuitTractFields
        {
            public Request(Case @case, string accountNumber, string deedReference, string assessedName, string legalDescription, decimal? marketValue, DropDownListRequestModelHavingSelectedValueWithKey propertyType, IList<SelectedValueWithIdAndSelected> tractDefendants, MobileHomeLienRequestModel mobileHomeLien, NonMvbaClientTractAngularModel nonMvbaClient, string enterprisePropertyAccountId, AddressRequestModel situsAddress)
            {
                Case = @case;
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

            public Case Case { get; set; }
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