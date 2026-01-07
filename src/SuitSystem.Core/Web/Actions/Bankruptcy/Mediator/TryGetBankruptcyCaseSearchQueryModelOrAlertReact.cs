using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetBankruptcyCaseSearchQueryModelOrAlertReact : RequestHandler<TryGetBankruptcyCaseSearchQueryModelOrAlertReact.Request, Tuple<BankruptcyCaseSearchQueryModel, Alert>>
    {
        private static Tuple<BankruptcyCaseSearchQueryModel, Alert> Get(IHaveBankruptcyCaseSearchFieldsReact searchModel)
        {
            var model = new BankruptcyCaseSearchQueryModel();
            // -------------------------------------------------- alphabetical please
            {
                model.Activities = searchModel.ActivityTypes;
            }

            model.ActivityDateFrom = searchModel.ActivityDateFrom.TryGetDate();

            if (!string.IsNullOrEmpty(searchModel.ActivityDateTo))
            {
                model.ActivityDateTo = searchModel.ActivityDateTo.TryGetDate();
                if (!(model.ActivityDateFrom is null) && model.ActivityDateFrom > model.ActivityDateTo)
                {
                    return new Tuple<BankruptcyCaseSearchQueryModel, Alert>(null, Alert.Failure("Invalid activity date range - From-date cannot be after To-date."));
                }
            }

            {
                model.AssetTypes = searchModel.AssetTypes;
            }

            {
                model.BankruptcyStatusTypes = searchModel.BankruptcyStatusTypes;
            }

            {
                model.ChapterTypes = searchModel.ChapterTypes;
            }

            {
                model.ClaimantType = searchModel.ClaimantType;
            }

            {
                model.Claimants = searchModel.Claimants;
            }

            {
                model.Courts = searchModel.Courts.Select(x => x.ToInt32()).ToList(); // checked
            }

            model.FilingDateFrom = searchModel.FilingDateFrom.TryGetDate();

            if (!string.IsNullOrEmpty(searchModel.FilingDateTo))
            {
                model.FilingDateTo = searchModel.FilingDateTo.TryGetDate();

                if (!(model.FilingDateFrom is null) && model.FilingDateFrom > model.FilingDateTo)
                {
                    return new Tuple<BankruptcyCaseSearchQueryModel, Alert>(null, Alert.Failure("Invalid filing date range - From-date cannot be after To-date."));
                }
            }

            model.HasPropertyAccounts = searchModel.ExcludeCasesWithNoAccounts;
            model.PageNumber = Math.Max(1, searchModel.PageNumber);
            model.PageSize = searchModel.PageSize;
            model.SortBy = BankruptcySearchSortBy.GetFor(searchModel.SortBy);

            model.StatusDateFrom = searchModel.StatusDateFrom.TryGetDate();

            if (!string.IsNullOrEmpty(searchModel.StatusDateTo))
            {
                model.StatusDateTo = searchModel.StatusDateTo.TryGetDate();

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
            public Request(IHaveBankruptcyCaseSearchFieldsReact model)
            {
                Model = model;
            }

            public IHaveBankruptcyCaseSearchFieldsReact Model { get; }
        }
    }
}