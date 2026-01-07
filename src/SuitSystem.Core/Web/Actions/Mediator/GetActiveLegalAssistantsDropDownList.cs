using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetActiveLegalAssistantsDropDownList : RequestHandler<GetActiveLegalAssistantsDropDownList.Request, SemanticDropDownListModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetActiveLegalAssistantsDropDownList(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public static DropDownListItemModel GetItem(User x)
        {
            return new DropDownListItemModel(x.Key, x.DisplayName);
        }

        protected override SemanticDropDownListModel Handle(Request request)
        {
            var list = _mediator.Send(new GetAllActiveLegalAssistants.Request(x => x.DisplayName)).Result;
            var selected = list.FirstOrDefault(x => x.Key == request.SelectedKey);
            return new SemanticDropDownListModel
            {
                SelectedValue = selected is null ? null : GetItem(selected),
                Values = list.Select(GetItem).ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(string selectedKey = null)
            {
                SelectedKey = selectedKey;
            }

            public Request(LegalAssistant legalAssistant)
            {
                SelectedKey = legalAssistant?.Key;
            }

            public string SelectedKey { get; }
        }
    }
}