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
    public sealed class GetTaxRecordFilterTypesDropDownList : RequestHandler<GetTaxRecordFilterTypesDropDownList.Request, SemanticDropDownListModel>
    {
        public static DropDownListItemModel GetItem(TaxYearFilterType x)
        {
            if (x is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.Key, x.DropDownDescription);
        }

        protected override SemanticDropDownListModel Handle(Request request)
        {
            return new SemanticDropDownListModel
            {
                SelectedValue = GetItem(request.Selected),
                Values = TaxYearFilterType.GetAll()
                    .OrderBy(x => x.DropDownDescription)
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(TaxYearFilterType selected = null)
            {
                Selected = selected;
            }

            public TaxYearFilterType Selected { get; }
        }
    }
}