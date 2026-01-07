using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class SetupSubstantialListAngular : RequestHandler<SetupSubstantialListAngular.Request, SubstantialListRequestModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupSubstantialListAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SubstantialListRequestModel Get()
        {
            var user = _mediator.CurrentUser();
            var currentDate = _mediator.CurrentDate();
            var selectedValue = _mediator.Send(new GetMonth.Request(currentDate.Month)).Result;
            var request = new SubstantialListRequestModel
            {
                PropertyTypes = Extensions.IEnumerableExtensions.ToKeyValue(_mediator.Send(new GetPropertyAccountTypesDropDownList.Request()).Result.Values, true).ToList(),
                CaseActivity = GetCaseActivityOptions(),
                Holds = _mediator.Send(new GetHoldOptionsOrderedByNameDownRowsWith3Columns.Request()).Result,
                TaxRecords = GetTaxRecordsOptions(),
                TaxCalculationMonth = _mediator.Send(new GetMonthsDropDownList.Request(selectedValue)).Result,
                TaxCalculationYear = currentDate.Year,
                ExcludeAccountsNotSubjectToAttorneyFees = true,
                ExcludeNonDelinquentAccounts = true,
                SortByName = nameof(SubstantialListRequestModel.SortByName),
                SortByAccountNumber = nameof(SubstantialListRequestModel.SortByAccountNumber),
                SortByTotalDueDesc = nameof(SubstantialListRequestModel.SortByTotalDueDesc),
                SortBy = nameof(SubstantialListRequestModel.SortByTotalDueDesc),
                PropertyAccountCount = 200,
                PropertyOwnerCount = 200,
                OnlyWeston = user.LoginName == "wbinford",
                AddHold = new AddHoldModel
                {
                    HoldType = _mediator.Send(new GetHoldsDropDownList.Request()).Result
                },
                AddReturn = new MarkReturnedModel()
            };
            request.AddHold.RemoveHoldType = new SemanticDropDownListModel
            {
                Values = new List<DropDownListItemModel>
                    {
                        new DropDownListItemModel(GetPropertySearchRequestAngularModel.AllHoldKey, GetPropertySearchRequestAngularModel.AllHoldValue)
                    }
                    .Concat(request.AddHold.HoldType.Values)
                    .ToList()
            };
            _mediator.Send(new GetRequestModelListValues.Request(request)).Wait();
            return request;
        }

        private static List<KeyValue> GetCaseActivityOptions()
        {
            var keyValues = new List<KeyValue>
            {
                new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.SuitsKey, TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.SuitsKey)
                {
                    Selected = false
                },
                new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.JudgmentsKey, TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.JudgmentsKey)
                {
                    Selected = false
                },
                new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.BankruptciesKey, TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.BankruptciesKey)
                {
                    Selected = false
                },
            };
            return keyValues;
        }

        private static List<KeyValue> GetTaxRecordsOptions()
        {
            var keyValues = new List<KeyValue>
            {
                new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.HalfPaysKey, TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.HalfPaysKey)
                {
                    Selected = false
                },
                new KeyValue(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.QuarterPaysKey, TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.QuarterPaysKey)
                {
                    Selected = false
                },
            };
            return keyValues;
        }

        protected override SubstantialListRequestModel Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SubstantialListRequestModel>
        {
        }
    }
}