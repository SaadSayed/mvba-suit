using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetSecretaryOfStateTypesDropDownList : RequestHandler<GetSecretaryOfStateTypesDropDownList.Request, SemanticDropDownListModel>
    {
        public static DropDownListItemModel GetItem(SecretaryOfStateType x)
        {
            if (x is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.Key, x.Description);
        }

        [CanBeNull]
        public static SecretaryOfStateType TryGetSelectedSecretaryOfState(SemanticDropDownListModel dropDownList)
        {
            var selectedValue = dropDownList?.SelectedValue;
            if (selectedValue?.Key is null)
            {
                return null;
            }

            var item = SecretaryOfStateType.GetFor(selectedValue.Key);
            return item;
        }

        protected override SemanticDropDownListModel Handle(Request request)
        {
            var dropDownListModel = new SemanticDropDownListModel
            {
                SelectedValue = GetItem(request.Selected),
                Values = SecretaryOfStateType.GetAll()
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(GetItem)
                    .ToList()
            };
            return dropDownListModel;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(SecretaryOfStateType selected = null)
            {
                Selected = selected;
            }

            public SecretaryOfStateType Selected { get; }
        }
    }
}