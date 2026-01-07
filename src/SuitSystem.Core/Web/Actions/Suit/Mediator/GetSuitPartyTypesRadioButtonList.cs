using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetSuitPartyTypesRadioButtonList : RequestHandler<GetSuitPartyTypesRadioButtonList.Request, SemanticRadioButtonListModel>
    {
        public static RadioButtonListItemModel GetItem(SuitCaseEntityType x)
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
                Values = new[] { SuitCaseEntityType.Plaintiff, SuitCaseEntityType.Intervenor }
                    .OrderBy(x => x.Description)
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticRadioButtonListModel>
        {
            public Request(SuitCaseEntityType selected = null)
            {
                Selected = selected;
            }

            public SuitCaseEntityType Selected { get; }
        }
    }
}