using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GetHoldFilters : RequestHandler<GetHoldFilters.Request, DropDownListModel>
    {
        private static DropDownListModel Get(SubstantialListRequestModel requestModel)
        {
            var filterBy = new DropDownListModel();
            if (requestModel.Holds.Any())
            {
                requestModel.Holds.Where(x => !x.Selected).ForEach(x => filterBy.Values.Add(new KeyValue(x.Key, x.Value)));
            }

            filterBy.SelectedValue = requestModel.FilterByHold.SelectedValue;
            return filterBy;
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