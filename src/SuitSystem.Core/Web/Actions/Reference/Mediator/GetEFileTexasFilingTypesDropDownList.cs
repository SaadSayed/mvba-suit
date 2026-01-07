using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetEFileTexasFilingTypesDropDownList : RequestHandler<GetEFileTexasFilingTypesDropDownList.Request, SemanticDropDownListModel>
    {
        public static DropDownListItemModel GetItem(EFileTexasFilingType x)
        {
            if (x is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.Key, x.Description);
        }

        [CanBeNull]
        public static EFileTexasFilingType TryGetSelectedEFileTexasFiling(DropDownListModel dropDownList)
        {
            var selectedValue = dropDownList?.SelectedValue;
            if (selectedValue?.Key is null)
            {
                return null;
            }

            var item = EFileTexasFilingType.GetFor(selectedValue.Key);
            return item;
        }

        protected override SemanticDropDownListModel Handle(Request request)
        {
            var dropDownListModel = new SemanticDropDownListModel
            {
                SelectedValue = GetItem(request.Selected),
                Values = EFileTexasFilingType.GetAll()
                    .OrderBy(x => x.Description)
                    .Select(GetItem)
                    .ToList()
            };
            return dropDownListModel;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(EFileTexasFilingType selected = null)
            {
                Selected = selected;
            }

            public EFileTexasFilingType Selected { get; }
        }
    }
}