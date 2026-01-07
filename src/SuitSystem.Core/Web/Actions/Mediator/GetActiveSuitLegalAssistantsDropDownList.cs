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
    public sealed class GetActiveSuitLegalAssistantsDropDownList : RequestHandler<GetActiveSuitLegalAssistantsDropDownList.Request, SemanticDropDownListModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetActiveSuitLegalAssistantsDropDownList(IMediator mediator)
        {
            _mediator = mediator;
        }

        public static DropDownListItemModel GetItem(LegalAssistant x)
        {
            return new DropDownListItemModel(x.Key, x.Name);
        }

        protected override SemanticDropDownListModel Handle(Request request)
        {
            var list = _mediator.Send(new GetAllActiveSuitLegalAssistants.Request()).Result.OrderBy(x => x.Name).ToList();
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

            public Request([CanBeNull] LegalAssistant legalAssistant)
            {
                SelectedKey = legalAssistant?.Key;
            }

            public string SelectedKey { get; }
        }
    }
}