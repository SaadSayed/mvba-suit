using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetBankruptcyCaseSearchQueryModelOrAlertAngular : RequestHandler<TryGetBankruptcyCaseSearchQueryModelOrAlertAngular.Request, Tuple<BankruptcyCaseSearchQueryModel,Alert>>
    {
        private static Tuple<BankruptcyCaseSearchQueryModel, Alert> Get(IHaveBankruptcyCaseSearchFieldsAngular searchModel)
        {
            var model = new BankruptcyCaseSearchQueryModel();
            // -------------------------------------------------- alphabetical please
            {
                model.Activities = searchModel.ActivityTypes.SelectedValues.Select(x => x.Key).ToList();
            }

            if (!string.IsNullOrEmpty(searchModel.ActivityDateFrom))
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                var activityDateFrom = searchModel.ActivityDateFrom.GetDate();

                model.ActivityDateFrom = activityDateFrom;
            }

            if (!string.IsNullOrEmpty(searchModel.ActivityDateTo))
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                var activityDateTo = searchModel.ActivityDateTo.GetDate();
                model.ActivityDateTo = activityDateTo;

                if (!(model.ActivityDateFrom is null) && model.ActivityDateFrom > model.ActivityDateTo)
                {
                    return new Tuple<BankruptcyCaseSearchQueryModel, Alert>(null, Alert.Failure("Invalid activity date range - From-date cannot be after To-date."));
                }
            }

            {
                model.AssetTypes = searchModel.AssetTypes.Where(x => x.Selected).Select(x => x.Key).ToList();
            }

            {
                model.BankruptcyStatusTypes = searchModel.BankruptcyStatusTypes.SelectedValues.Select(x => x.Key).ToList();
            }

            {
                model.ChapterTypes = searchModel.ChapterTypes.SelectedValues.Select(x => x.Key).ToList();
            }

            {
                model.ClaimantType = searchModel.ClaimantType.SelectedKey;
            }

            {
                model.Claimants = searchModel.Claimants.SelectedValues.Select(x => x.Key).ToList();
            }

            {
                foreach (var courtId in searchModel.Courts.SelectedValues.Select(x => x.Id).ToList())
                {
                    model.Courts.Add(courtId); // checked
                }
            }

            if (!string.IsNullOrEmpty(searchModel.FilingDateFrom))
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                var filingDateFrom = searchModel.FilingDateFrom.GetDate();
                model.FilingDateFrom = filingDateFrom;
            }

            if (!string.IsNullOrEmpty(searchModel.FilingDateTo))
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                var filingDateTo = searchModel.FilingDateTo.GetDate();
                model.FilingDateTo = filingDateTo;

                if (!(model.FilingDateFrom is null) && model.FilingDateFrom > model.FilingDateTo)
                {
                    return new Tuple<BankruptcyCaseSearchQueryModel, Alert>(null, Alert.Failure("Invalid filing date range - From-date cannot be after To-date."));
                }
            }

            model.HasPropertyAccounts = searchModel.ExcludeCasesWithNoAccounts;
            model.PageNumber = searchModel.PageNumber;
            model.PageSize = searchModel.PageSize;
            model.SortBy = BankruptcySearchSortBy.GetFor(searchModel.SortBy.SelectedKey);

            if (!string.IsNullOrEmpty(searchModel.StatusDateFrom))
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                var statusDateFrom = searchModel.StatusDateFrom.GetDate();
                model.StatusDateFrom = statusDateFrom;
            }

            if (!string.IsNullOrEmpty(searchModel.StatusDateTo))
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                var statusDateTo = searchModel.StatusDateTo.GetDate();
                model.StatusDateTo = statusDateTo;

                if (!(model.StatusDateFrom is null) && model.StatusDateFrom > model.StatusDateTo)
                {
                    return new Tuple<BankruptcyCaseSearchQueryModel, Alert>(null, Alert.Failure("Invalid status date range - From-date cannot be after To-date."));
                }
            }
    
            // -------------------------------------------------- alphabetical please
            return new Tuple<BankruptcyCaseSearchQueryModel, Alert>(model, null);
        }

        protected override Tuple<BankruptcyCaseSearchQueryModel, Alert> Handle(Request request)
        {
            if (!request.Model.IsValidRequestComponent(out var alert))
            {
                return new Tuple<BankruptcyCaseSearchQueryModel, Alert>(null, alert);
            }
            return Get(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<BankruptcyCaseSearchQueryModel, Alert>>
        {
            public Request(IHaveBankruptcyCaseSearchFieldsAngular model)
            {
                Model = model;
            }

            public IHaveBankruptcyCaseSearchFieldsAngular Model { get; }
        }
    }
}