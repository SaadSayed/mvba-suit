using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetOfficesDropDownList : RequestHandler<GetOfficesDropDownList.Request, DropDownListModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetOfficesDropDownList(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public static KeyValue GetItem(Office x)
        {
            if (x is null)
            {
                return new KeyValue();
            }

            return new KeyValue(x.Id, x.Key, x.Name);
        }

        protected override DropDownListModel Handle(Request request)
        {
            var dropDownListModel = new DropDownListModel
            {
                SelectedValue = GetItem(request.Selected),
                Values = _mediator.Send(new GetAllOffices.Request()).Result.Select(GetItem).ToList()
            };
            return dropDownListModel;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<DropDownListModel>
        {
            public Request(Office selected = null)
            {
                Selected = selected;
            }

            public Office Selected { get; }
        }
    }
}