using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetSuitTypesRadioButtonList : RequestHandler<GetSuitTypesRadioButtonList.Request, SemanticRadioButtonListModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetSuitTypesRadioButtonList(IMediator mediator)
        {
            _mediator = mediator;
        }

        public static RadioButtonListItemModel GetItem(SuitType x)
        {
            if (x is null)
            {
                return new RadioButtonListItemModel();
            }

            return new RadioButtonListItemModel(x.Key, x.Description);
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public static RadioButtonListItemModel GetItem(ListItem x)
        {
            if (x is null)
            {
                return new RadioButtonListItemModel();
            }

            return new RadioButtonListItemModel(x.Identifier, x.DisplayText);
        }

        protected override SemanticRadioButtonListModel Handle(Request request)
        {
            return new SemanticRadioButtonListModel
            {
                SelectedKey = GetItem(request.Selected).Key,
                Values = _mediator.Send(new GetSuitTypesListModel.Request()).Result.Values
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticRadioButtonListModel>
        {
            public Request(SuitType selected = null)
            {
                Selected = selected;
            }

            public SuitType Selected { get; }
        }
    }
}