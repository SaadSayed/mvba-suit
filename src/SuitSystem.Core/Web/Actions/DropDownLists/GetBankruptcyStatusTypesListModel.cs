using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetBankruptcyStatusTypesListModel : RequestHandler<GetBankruptcyStatusTypesListModel.Request, ListModel>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public static DropDownListItemModel GetItem(BankruptcyStatusType x)
        {
            if (x is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.Key, x.Description);
        }

        protected override ListModel Handle(Request request)
        {
            var values = BankruptcyStatusType.GetAll()
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(GetItem)
                .ToList();
            return new ListModel(values);
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel>
        {
        }
    }
}