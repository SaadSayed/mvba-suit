using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetUsersMultiSelect : RequestHandler<GetUsersMultiSelect.Request, MultiSelectModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetUsersMultiSelect(IMediator mediator)
        {
            _mediator = mediator;
        }

        [NotNull]
        public static IReadOnlyList<User> TryGetSelectedUsers(MultiSelectModel multiSelectModel)
        {
            var selectedValues = multiSelectModel?.SelectedValues;
            if (selectedValues is null)
            {
                return new List<User>();
            }

            var ids = selectedValues.Select(x => x.Id).ToList();
            return IoCUtility.GetInstance<IRepository>().GetAll(new GetMultipleDomainEntitiesById<User>(ids));
        }

        [NotNull]
        public static IReadOnlyList<User> TryGetSelectedUsers(MultiSelectRequestModelHavingSelectedValuesWithId multiSelectModel)
        {
            var selectedValues = multiSelectModel?.SelectedValues;
            if (selectedValues is null)
            {
                return new List<User>();
            }

            var ids = selectedValues.Select(x => x.Id).ToList();
            return IoCUtility.GetInstance<IRepository>().GetAll(new GetMultipleDomainEntitiesById<User>(ids));
        }

        protected override MultiSelectModel Handle(Request request)
        {
            var users = request.ActiveOnly
                ? _mediator.Send(new GetUsersDropDownList.Request()).Result.Values
                : _mediator.Send(new GetAllUsersResolveAliases.Request(x => x.FirstName + " " + x.LastName)).Result.Select(GetUsersDropDownList.GetItem).ToList();
            return new MultiSelectModel
            {
                Values = users,
                SelectedValues = request.SelectedUsers.Select(GetUsersDropDownList.GetItem).ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<MultiSelectModel>
        {
            public Request(IEnumerable<User> selectedUsers = null, bool activeOnly = false)
            {
                SelectedUsers = selectedUsers is null ? new List<User>() : selectedUsers.ToList();
                ActiveOnly = activeOnly;
            }

            public IList<User> SelectedUsers { get; }
            public bool ActiveOnly { get; }
        }
    }
}