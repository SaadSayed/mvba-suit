using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBatchModel : RequestHandler<ConvertToBatchModel.Request, BatchModel>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBatchModel(
            IRepository repository,
            IValidationService validationService,
            IMediator mediator)
        {
            _repository = repository;
            _validationService = validationService;
            _mediator = mediator;
        }

        private BatchModel ConvertFrom(RavenBatch batch)
        {
            var userList = new DropDownListModel
            {
                Values = _mediator.Send(new GetActiveUsersThatHaveAnEmailAddressOrderedByDisplayName.Request()).Result
                    .Select(x => new KeyValue(x.LoginName, x.DisplayName))
                    .ToList()
            };

            var user = _mediator.CurrentUser();
            var createdBy = _repository.TryGet(new TryGetUserByLoginNameResolveAlias.Request(batch.CreatedByLoginName));
            var ownedBy = _repository.TryGet(new TryGetUserByLoginNameResolveAlias.Request(batch.OwnerLoginName));
            var batches = _mediator.Send(new ListBatchesForUserAngular.Request()).Result.Items;
            var otherBatches = batches
                .Where(x => !x.Id.Equals(batch.BatchId, StringComparison.OrdinalIgnoreCase))
                .Select(x => new KeyValue(x.Id, x.Name, x.IsDefault))
                .ToList();

            if (!_mediator.CurrentUserPermissions().IsAdmin && user.LoginName != ownedBy?.LoginName)
            {
                return new BatchModel
                {
                    Alert = Alert.Failure("You are not authorized to view this batch.", 400)
                };
            }

            var assignBatchesToUserModel = new AssignBatchesToUserModel
            {
                User = userList
            };
            var assignBatchesValidations = _validationService.For<AssignBatchesToUserModel>().GetValidations(assignBatchesToUserModel);
            assignBatchesToUserModel.Validation = new ValidationModel(assignBatchesValidations);

            var currentDate = _mediator.CurrentDate();
            var currentMonth = currentDate.Month;

            var batchModel = new BatchModel
            {
                Id = batch.BatchId,
                Name = batch.Name,
                ControlNumber = batch.ControlNumber,
                Description = batch.Description,
                IsDefault = batch.IsDefault,
                DateCreated = batch.DateCreated.DisplayAs_9_23_1976(),
                CreatedBy = createdBy?.DisplayName ?? "Unknown",
                OwnedBy = ownedBy?.DisplayName ?? "Unknown",
                AssignBatchesToUser = assignBatchesToUserModel,
                BatchHistory = batch.History
                    .OrderByDescending(x => x.EventDate)
                    .Select(x => GetBatchHistoryModel(x, userList))
                    .ToList(),
                SuitTypes = _mediator.Send(new GetSuitTypesDropDownList.Request()).Result.Values.ToKeyValue(isSelected:x => x.Key == SuitType.Suit.Key).ToList(),
                AddHold = new AddHoldModel
                {
                    HoldType = _mediator.Send(new GetHoldsDropDownList.Request()).Result
                },
                TaxCalculationMonth = _mediator.Send(new GetMonthsDropDownList.Request(currentMonth)).Result,
                TaxCalculationYear = currentDate.Year
            };

            batchModel.AddHold.RemoveHoldType = new SemanticDropDownListModel
            {
                Values = new List<DropDownListItemModel>
                    {
                        new DropDownListItemModel(GetPropertySearchRequestAngularModel.AllHoldKey, GetPropertySearchRequestAngularModel.AllHoldValue)
                    }
                    .Concat(batchModel.AddHold.HoldType.Values)
                    .ToList()
            };

            if (otherBatches.Any())
            {
                batchModel.HasSelectedBatchToAdd = true;
                batchModel.SelectedBatchToAdd = otherBatches.Any(x => x.Selected) ? otherBatches.First(x => x.Selected) : otherBatches.First();
                batchModel.OtherBatchesToAdd = otherBatches.Where(x => x.Key != batchModel.SelectedBatchToAdd.Key).ToList();
            }

            batchModel.HasPaging = true;
            batchModel.PropertyAccountsCount = batch.PropertyAccounts.Count;
            if (batch.PropertyAccounts.Count == 0)
            {
                batchModel.ReturnResultsMessage = "There are no property accounts in your batch";
            }
            else
            {
                batchModel.ReturnResultsMessage = batch.PropertyAccounts.Count > 1 ? $"{batch.PropertyAccounts.Count} property accounts in your batch" : $"{batch.PropertyAccounts.Count} property account in your batch";
            }

            if (batch.PropertyAccounts.Count <= GetMenuModel.PageSize)
            {
                var jurisdictionCache = _mediator.GetJurisdictionCache();

                batchModel.HasPaging = false;
                var userCache = _mediator.CreateUserCache();
                var propertyAccountIds = batch.PropertyAccounts.OrderBy(x => x.DisplayOrderNumber).Select(x => x.EnterprisePropertyAccountId).ToList();
                var accountsModel = _mediator.Send(new ProcessBatchAccounts.Request(propertyAccountIds, userCache)).Result;

                batchModel.PropertyAccounts = accountsModel.PropertyAccounts;

                if (accountsModel.MissingPropertyAccountIds.Any())
                {
                    foreach (var propertyAccountId in accountsModel.MissingPropertyAccountIds)
                    {
                        var propertyAccount = batch.PropertyAccounts.FirstOrDefault(x => x.EnterprisePropertyAccountId == propertyAccountId);
                        if (!(propertyAccount is null))
                        {
                            batch.PropertyAccounts.Remove(propertyAccount);
                        }
                    }

                    _mediator.Send(new SaveBatchInRavenDb.Request(batch)).Wait();
                    if (accountsModel.MissingPropertyAccountIds.Count > 0)
                    {
                        batchModel.Alert = Alert.Failure("One or more accounts are no longer in the system. So, they have been removed from your batch. Click on the missing accounts list link below to view the missing accounts.");
                        foreach (var missingPropertyAccountId in accountsModel.MissingPropertyAccountIds.Select(x => new EnterprisePropertyAccountId(x)))
                        {
                            var jurisdiction = jurisdictionCache.TryGet(missingPropertyAccountId.JurisdictionKey);
                            batchModel.MissingAccounts.Add(new KeyValue(jurisdiction?.ContractSortName, missingPropertyAccountId.AccountNumber));
                        }
                    }
                }
            }

            var validations = _validationService.For<RavenBatch, BatchModel>().GetValidations(batchModel);
            batchModel.Validation = new ValidationModel(validations);

            return batchModel;
        }

        private static BatchHistoryModel GetBatchHistoryModel(RavenBatchHistory x, DropDownListModel userList)
        {
            return new BatchHistoryModel
            {
                UpdateDate = $"{x.EventDate}",
                Descripion = x.HistoryType.Details(userList.Values.FirstOrDefault(y => y.Key == x.UserLoginName)?.Value,
                    userList.Values.FirstOrDefault(y => y.Key == x.OtherUser)?.Value),
                Comment = x.Comment
            };
        }

        protected override BatchModel Handle(Request request)
        {
            return ConvertFrom(request.Batch);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BatchModel>
        {
            public Request(RavenBatch batch)
            {
                Batch = batch;
            }

            public RavenBatch Batch { get; }
        }
    }
}