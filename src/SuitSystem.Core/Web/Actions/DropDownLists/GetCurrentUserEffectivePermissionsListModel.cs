using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetCurrentUserEffectivePermissionsListModel : RequestHandler<GetCurrentUserEffectivePermissionsListModel.Request, StringListModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCurrentUserEffectivePermissionsListModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override StringListModel Handle(Request request)
        {
            var user = _mediator.CurrentUser();
            var permissions = _mediator.Send(new GetUserPermissionsAngular.Request(user)).Result;
            var permissionList = new List<string>();
            foreach (var property in permissions.GetType().GetProperties())
            {
                if (property.PropertyType != typeof(bool))
                {
                    continue;
                }

                if ((bool)property.GetValue(permissions))
                {
                    permissionList.Add(property.Name);
                }
            }

            return new StringListModel(permissionList);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<StringListModel>
        {
        }
    }
}