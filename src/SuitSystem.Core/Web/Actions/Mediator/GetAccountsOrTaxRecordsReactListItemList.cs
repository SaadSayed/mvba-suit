using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetAccountsOrTaxRecordsReactListItemList : RequestHandler<GetAccountsOrTaxRecordsReactListItemList.Request, ReactListItem[]>
    {
        [NotNull]
        public static IEnumerable<AccountsOrTaxRecords> TryGetSelectedAccountsOrTaxRecords(ReactListItem[] items)
        {
            if (items is null)
            {
                return new List<AccountsOrTaxRecords>();
            }
            var selectedValues = items.Where(x=>x.IsSelected).ToList();
            if (!selectedValues.Any())
            {
                return new List<AccountsOrTaxRecords>();
            }

            var keys = selectedValues.Select(x => x.Id).ToList();
            return keys.Select(AccountsOrTaxRecords.GetFor).ToList();
        }

        public static ReactListItem GetItem(AccountsOrTaxRecords accountsOrTaxRecords)
        {
            return new ReactListItem
            {
                Id = accountsOrTaxRecords.Key,
                Label = accountsOrTaxRecords.Description,
                IsSelected = true
            };
        }

        private static ReactListItem GetItem(AccountsOrTaxRecords accountsOrTaxRecords, IReadOnlyDictionary<string, AccountsOrTaxRecords> selectedItems)
        {
            return new ReactListItem
            {
                Id = accountsOrTaxRecords.Key,
                Label = accountsOrTaxRecords.Description,
                IsSelected = selectedItems.ContainsKey(accountsOrTaxRecords.Key)
            };
        }

        protected override ReactListItem[] Handle(Request request)
        {
            var selectedItems = request.SelectedItems.ToDictionary(x => x.Key);
            var items = AccountsOrTaxRecords.GetAll()
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x=>GetItem(x, selectedItems))
                .ToArray();
            return items;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<ReactListItem[]>
        {
            public Request(IEnumerable<AccountsOrTaxRecords> selectedItems = null)
            {
                SelectedItems = selectedItems is null ? new List<AccountsOrTaxRecords>() : selectedItems.ToList();
            }

            public IList<AccountsOrTaxRecords> SelectedItems { get; }
        }
    }
}