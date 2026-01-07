using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GetPropertyTypeFilters : RequestHandler<GetPropertyTypeFilters.Request, DropDownListModel>
    {
        private static DropDownListModel Get(SubstantialListRequestModel requestModel)
        {
            return requestModel.PropertyTypes.Any()
                ? new DropDownListModel
                {
                    Values = requestModel.PropertyTypes.Where(x => x.Selected).ToList(),
                    SelectedValue = requestModel.FilterByPropertyType.SelectedValue
                }
                : new DropDownListModel();
        }

        protected override DropDownListModel Handle(Request request)
        {
            return Get(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DropDownListModel>
        {
            public Request(SubstantialListRequestModel model)
            {
                Model = model;
            }

            public SubstantialListRequestModel Model { get; }
        }
    }
}