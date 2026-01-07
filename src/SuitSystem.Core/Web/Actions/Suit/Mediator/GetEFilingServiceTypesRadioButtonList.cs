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
    public sealed class GetEFilingServiceTypesRadioButtonList : RequestHandler<GetEFilingServiceTypesRadioButtonList.Request, SemanticRadioButtonListModel>
    {
        public static RadioButtonListItemModel GetItem(EFileTexasEnvelopeServiceType x)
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
                Values = new[] { EFileTexasEnvelopeServiceType.FileAndServe, EFileTexasEnvelopeServiceType.ServiceOnly }
                    .OrderBy(x => x.Description)
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticRadioButtonListModel>
        {
            public Request(EFileTexasEnvelopeServiceType selected = null)
            {
                Selected = selected;
            }

            public EFileTexasEnvelopeServiceType Selected { get; }
        }
    }
}