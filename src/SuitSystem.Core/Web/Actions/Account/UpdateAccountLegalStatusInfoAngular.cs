using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class UpdateAccountLegalStatusInfoAngular : RequestHandler<UpdateAccountLegalStatusInfoAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateAccountLegalStatusInfoAngular(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private static Address GetSitusAddress(Request source, IHaveLegalStatusData propertyAccount)
        {
            var previousSitusAddressToCompare = JsonReaderWriter.SerializeForWebRequest(propertyAccount.GetSitusAddress());
            var newSitusAddress = source.SitusAddress.MapTo<Address>();
            newSitusAddress.State = source.SitusAddress.State?.SelectedValue?.Key;
            newSitusAddress.AddressType = propertyAccount.GetSitusAddress()?.AddressType;
            var newSitusAddressToCompare = JsonReaderWriter.SerializeForWebRequest(newSitusAddress);
            if (previousSitusAddressToCompare != newSitusAddressToCompare)
            {
                if (!string.IsNullOrEmpty(newSitusAddress.Street) ||
                    !string.IsNullOrEmpty(newSitusAddress.City) ||
                    !string.IsNullOrEmpty(newSitusAddress.State) ||
                    !string.IsNullOrEmpty(newSitusAddress.ZipCode) ||
                    !string.IsNullOrEmpty(newSitusAddress.ZipPlus))
                {
                    newSitusAddress.AddressType = AddressType.MVBA.Key;
                }
                else
                {
                    newSitusAddress.AddressType = AddressType.TaxOffice.Key;
                }

                return newSitusAddress;
            }

            return propertyAccount.GetSitusAddress();
        }

        private static bool HasAddressChanged(Address currentAddress, AddressRequestModel address)
        {
            if (currentAddress is null || address.CareOf != currentAddress.CareOf ||
                address.Street != currentAddress.Street ||
                address.City != currentAddress.City ||
                address.State?.SelectedValue?.Key != currentAddress.State ||
                address.ZipCode != currentAddress.ZipCode ||
                address.ZipPlus != currentAddress.ZipPlus
               )
            {
                return true;
            }

            return false;
        }

        private void Map<T>(Request source, T enterprisePropertyAccount)
            where T : IHaveLegalStatusData, IHaveAccountHistory
        {
            var currentDate = _mediator.CurrentDateTime();
            if (source.SuitCauseNumber != enterprisePropertyAccount.GetSuitCauseNumber())
            {
                var valueBefore = enterprisePropertyAccount.GetSuitCauseNumber();
                var valueAfter = source.SuitCauseNumber;
                UpdateHistory("Suit", enterprisePropertyAccount, valueBefore, valueAfter, currentDate);
                enterprisePropertyAccount.SetSuitCauseNumber(source.SuitCauseNumber, InformationSource.MVBA.Key);
            }

            if (source.BankruptcyCaseNumber != enterprisePropertyAccount.GetBankruptcyCaseNumber())
            {
                var valueBefore = enterprisePropertyAccount.GetBankruptcyCaseNumber();
                var valueAfter = source.BankruptcyCaseNumber;
                UpdateHistory("Bankruptcy", enterprisePropertyAccount, valueBefore, valueAfter, currentDate);
                enterprisePropertyAccount.SetBankruptcyCaseNumber(source.BankruptcyCaseNumber, InformationSource.MVBA.DatabaseKey);
            }

            var judgmentDate = source.JudgmentDate.TryGetDate();
            if (judgmentDate != enterprisePropertyAccount.GetJudgmentDate())
            {
                var valueBefore = enterprisePropertyAccount.GetJudgmentDate().DisplayAs_09_23_1976();
                var valueAfter = judgmentDate.DisplayAs_09_23_1976();
                UpdateHistory("Judgment Date", enterprisePropertyAccount, valueBefore, valueAfter, currentDate);
                enterprisePropertyAccount.SetJudgmentDate(judgmentDate, InformationSource.MVBA.DatabaseKey);
            }

            var hasAddressChanged = HasAddressChanged(enterprisePropertyAccount.GetSitusAddress(), source.SitusAddress);
            if (hasAddressChanged)
            {
                var rawAddress = enterprisePropertyAccount.GetSitusAddress();
                var valueBefore = rawAddress is null ? "" : enterprisePropertyAccount.GetSitusAddress().FormatUsingSeparator(" ");
                var newSitusAddress = source.SitusAddress.MapTo<Address>();
                newSitusAddress.State = source.SitusAddress.State?.SelectedValue?.Key;
                var valueAfter = newSitusAddress.FormatUsingSeparator(" ");
                UpdateHistory("Situs Address", enterprisePropertyAccount, valueBefore, valueAfter, currentDate);

                var situsAddress = GetSitusAddress(source, enterprisePropertyAccount);
                enterprisePropertyAccount.SetSitusAddress(situsAddress, InformationSource.MVBA);
            }

            UpdateHoldDates(source, enterprisePropertyAccount, currentDate);

        }

        private void UpdateHoldDates<T>(Request source, T enterprisePropertyAccount, DateTime currentDate)
            where T : IHaveLegalStatusData, IHaveAccountHistory
        {
            var updatedHolds = source.AssignedHolds;
            var existingHolds = enterprisePropertyAccount.Holds.ToDictionary(x=>x.HoldKey);

            foreach(var updatedHold in updatedHolds)
            {
                if (!existingHolds.TryGetValue(updatedHold.HoldKey, out var existingHold))
                {
                    // this works b/c there should only be one hold of a given type
                    continue;
                }

                var valueBefore = existingHold.Date.DisplayAs_09_23_1976();
                var newHoldDate = updatedHold.HoldDate.GetDate();
                var valueAfter = newHoldDate.DisplayAs_09_23_1976();
                if (valueAfter == valueBefore)
                {
                    continue;
                }

                var hold = _mediator.GetHold(updatedHold.HoldKey);
                UpdateHistory(hold.Name+" hold", enterprisePropertyAccount, valueBefore, valueAfter, currentDate, PropertyAccountHistoryType.HoldHistory);
                // ReSharper disable once PossibleInvalidOperationException
                existingHold.Date = newHoldDate;
            }
        }

        private void UpdateHistory<T>(string fieldDescription, T enterprisePropertyAccount, string valueBefore, string valueAfter, DateTime currentDate, PropertyAccountHistoryType historyType = null)
            where T : IHaveLegalStatusData, IHaveAccountHistory
        {
            string description;
            if (valueBefore.IsNullOrEmpty(true) && !valueAfter.IsNullOrEmpty(true))
            {
                description = $"Added {fieldDescription}: " + valueAfter;
            }
            else if (!valueBefore.IsNullOrEmpty(true) && valueAfter.IsNullOrEmpty(true))
            {
                description = $"Removed {fieldDescription}: " + valueBefore;
            }
            else // changed
            {
                description = $"Updated {fieldDescription}: " + valueAfter;
            }

            enterprisePropertyAccount.History.Add(new PropertyAccountHistory
            {
                EventDate = currentDate,
                CreateDate = currentDate,
                Description = description,
                User = _mediator.CurrentUser().Key,
                TypeCode = (historyType ?? PropertyAccountHistoryType.LegalStatusInfo).Key
            });
        }

        private Alert Update(Request source, EnterprisePropertyAccount enterprisePropertyAccount)
        {
            if (source.AssignedHolds.Any(x => string.IsNullOrEmpty(x.HoldDate)))
            {
                return Alert.Failure("Hold date is required.");
            }

            if (!string.IsNullOrEmpty(source.JudgmentDate))
            {
                var (judgmentDate,judgmentDateAlert) = source.JudgmentDate.TryGetDateOrAlert("Judgment Date");
                if (judgmentDate is null)
                {
                    return judgmentDateAlert;
                }
            }
            Map(source, enterprisePropertyAccount);
            _ravenDbSaveService.Save(enterprisePropertyAccount);

            var oneOffEnterprisePropertyAccount = _mediator.Send(new GetOneOffEnterprisePropertyAccount.Request(enterprisePropertyAccount.EnterprisePropertyAccountId)).Result;
            if (!(oneOffEnterprisePropertyAccount is null))
            {
                Map(source, oneOffEnterprisePropertyAccount);
                _ravenDbSaveService.Save(oneOffEnterprisePropertyAccount);
            }

            return Alert.Success("Account " + enterprisePropertyAccount.EnterprisePropertyAccountId + " updated.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            foreach (var item in request.AssignedHolds)
            {
                if (!item.IsValidRequestComponent(out var componentAlert))
                {
                    return componentAlert;
                }
            }

            var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(request.EnterprisePropertyAccountId);
            var updateAlert = Update(request, enterprisePropertyAccount);
            return updateAlert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
            public string SuitCauseNumber { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
            public string JudgmentDate { get; set; }
            public string BankruptcyCaseNumber { get; set; }
            public AddressRequestModel SitusAddress { get; set; }
            [TsNotNull, NotNull]
            public IList<PropertyAccountHoldComponentModel> AssignedHolds { get; set; } = new List<PropertyAccountHoldComponentModel>();
        }
    }
}