using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetUsersDropDownList : RequestHandler<GetUsersDropDownList.Request, DropDownListModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetUsersDropDownList(IMediator mediator)
        {
            _mediator = mediator;
        }

        public static KeyValue GetItem(User x)
        {
            if (x is null)
            {
                return new KeyValue();
            }

            return new KeyValue(x.Id, x.Key, x.DisplayName);
        }

        public static KeyValue GetItem(RavenUser x)
        {
            if (x is null)
            {
                return new KeyValue();
            }

            return new KeyValue(x.UserId, x.Key, x.DisplayName);
        }

        protected override DropDownListModel Handle(Request request)
        {
            var dropDownListModel = new DropDownListModel
            {
                SelectedValue = GetItem(request.Selected),
                Values = _mediator.Send(new GetAllActiveUsersForList.Request(x => x.DisplayName)).Result.Select(GetItem).ToList()
            };
            return dropDownListModel;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<DropDownListModel>
        {
            public Request(User selected = null)
            {
                Selected = selected;
            }

            public User Selected { get; }
        }
    }
}