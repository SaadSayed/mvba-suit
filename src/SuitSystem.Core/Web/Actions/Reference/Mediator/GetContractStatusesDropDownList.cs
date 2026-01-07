using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetContractStatusesDropDownList : RequestHandler<GetContractStatusesDropDownList.Request, SemanticDropDownListModel>
    {
        public static DropDownListItemModel GetItem(ContractStatus x)
        {
            if (x is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.Key, x.Description);
        }

        [CanBeNull]
        public static ContractStatus TryGetSelectedContractStatus(DropDownListRequestModelHavingSelectedValueWithKey dropDownList)
        {
            var selectedValue = dropDownList?.SelectedValue;
            if (selectedValue is null)
            {
                return null;
            }

            var item = ContractStatus.GetFor(dropDownList.SelectedValue?.Key);
            return item;
        }

        [CanBeNull]
        public static ContractStatus TryGetSelectedContractStatus(SemanticDropDownListModel dropDownList)
        {
            var selectedValue = dropDownList?.SelectedValue;
            if (selectedValue?.Key is null)
            {
                return null;
            }

            var item = ContractStatus.GetFor(selectedValue.Key);
            return item;
        }

        protected override SemanticDropDownListModel Handle(Request request)
        {
            return new SemanticDropDownListModel
            {
                SelectedValue = request.Selected is null ? null : GetItem(request.Selected),
                Values = ContractStatus.GetAll().OrderBy(x => x.Description).Select(GetItem).ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(ContractStatus selected = null)
            {
                Selected = selected;
            }

            public ContractStatus Selected { get; }
        }
    }
}