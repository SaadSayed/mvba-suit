using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetCountiesDropDownList : RequestHandler<GetCountiesDropDownList.Request, DropDownListModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetCountiesDropDownList(IMediator mediator)
        {
            _mediator = mediator;
        }

        public static KeyValue GetItem([CanBeNull] RavenCounty x)
        {
            if (x is null)
            {
                return new KeyValue();
            }

            return new KeyValue(x.CountyId, x.Key, x.Name);
        }
        public static KeyValue GetItem([CanBeNull] County x)
        {
            if (x is null)
            {
                return new KeyValue();
            }

            return new KeyValue(x.Id, x.Key, x.Name);
        }

        [CanBeNull]
        public static County TryGetSelectedCounty([CanBeNull] string countyKey)
        {
            if (countyKey is null)
            {
                return null;
            }

            var item = IoCUtility.GetInstance<IMediator>().TryGetCounty(countyKey);
            return item;
        }

        [CanBeNull]
        public static County TryGetSelectedCounty(DropDownListModel dropDownList)
        {
            var selectedValue = dropDownList?.SelectedValue;
            if (selectedValue is null)
            {
                return null;
            }

            var item = IoCUtility.GetInstance<IMediator>().TryGetCounty(selectedValue.Id);
            return item;
        }

        [CanBeNull]
        public static County TryGetSelectedCounty(DropDownListRequestModelHavingSelectedValueWithId dropDownList)
        {
            var selectedValue = dropDownList?.SelectedValue;
            if (selectedValue is null)
            {
                return null;
            }

            var item = IoCUtility.GetInstance<IMediator>().TryGetCounty(dropDownList.SelectedValue?.Id??0);
            return item;
        }

        protected override DropDownListModel Handle(Request request)
        {
            var dropDownListModel = new DropDownListModel
            {
                SelectedValue = GetItem(request.Selected),
                Values = _mediator.GetAllCountiesForList().Select(GetItem).ToList(),
                UseId = request.UseId
            };
            return dropDownListModel;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<DropDownListModel>
        {
            public Request(County selected = null, bool useId = true)
            {
                Selected = selected;
                UseId = useId;
            }

            public County Selected { get; }
            public bool UseId { get; }
        }
    }
}