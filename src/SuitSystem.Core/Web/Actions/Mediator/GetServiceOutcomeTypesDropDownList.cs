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
    public sealed class GetServiceOutcomeTypesDropDownList : RequestHandler<GetServiceOutcomeTypesDropDownList.Request, SemanticDropDownListModel>
    {
        public static DropDownListItemModel GetItem(ServiceOutcomeType x)
        {
            if (x is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.Key, x.Description);
        }

        protected override SemanticDropDownListModel Handle(Request request)
        {
            return new SemanticDropDownListModel
            {
                SelectedValue = GetItem(request.Selected),
                Values = ServiceOutcomeType.GetAll()
                    .Where(x => x != ServiceOutcomeType.NoOutcome)
                    .OrderBy(x => x.DisplayOrder)
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(ServiceOutcomeType selected = null)
            {
                Selected = selected;
            }

            public ServiceOutcomeType Selected { get; }
        }
    }
}