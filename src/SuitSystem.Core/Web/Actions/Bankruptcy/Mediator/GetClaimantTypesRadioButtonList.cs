using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GetClaimantTypesRadioButtonList : RequestHandler<GetClaimantTypesRadioButtonList.Request, SemanticRadioButtonListModel>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public static RadioButtonListItemModel GetItem(ClaimantType x)
        {
            if (x is null)
            {
                return new RadioButtonListItemModel();
            }

            return new RadioButtonListItemModel(x.Key, x.Description);
        }

        protected override SemanticRadioButtonListModel Handle(Request request)
        {
            return new SemanticRadioButtonListModel
            {
                SelectedKey = GetItem(request.Selected).Key,
                Values = ClaimantType.GetAll()
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticRadioButtonListModel>
        {
            public Request(ClaimantType selected = null)
            {
                Selected = selected;
            }

            public ClaimantType Selected { get; }
        }
    }
}