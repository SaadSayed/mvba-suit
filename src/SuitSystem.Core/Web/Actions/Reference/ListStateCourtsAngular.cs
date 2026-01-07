using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Comparers;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListStateCourtsAngular : RequestHandler<ListStateCourtsAngular.Request, ListModel<StateCourtListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListStateCourtsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IEnumerable<StateCourt> GetStateCourtsOrderedByCourtNumber()
        {
            var currentUserPermissions = _mediator.CurrentUserPermissions();
            var stateCourtsOrderedByCourtNumber = _mediator.GetAllStateCourts(currentUserPermissions.IsAdmin || currentUserPermissions.ToChangeLookupData);
            return stateCourtsOrderedByCourtNumber
                .OrderBy(x => x.CourtNumber, new OrdinalNumberComparer());
        }

        protected override ListModel<StateCourtListItemModel> Handle(Request request)
        {
            var stateCourtListItemModels = GetStateCourtsOrderedByCourtNumber()
                .Where(x => !x.Inactive)
                .OrderBy(x => int.Parse(new string(x.CourtNumber.TakeWhile(char.IsDigit).ToArray())))
                .Select(GetStateCourtListItemModel)
                .ToList();
            return new ListModel<StateCourtListItemModel>(stateCourtListItemModels);
        }

        private static StateCourtListItemModel GetStateCourtListItemModel(StateCourt x)
        {
            return new StateCourtListItemModel
            {
                Id = x.Id.ToString(),
                CourtDescription = x.GetCourtDescription(),
                CountyNames = x.GetCountyNames()
            };
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<StateCourtListItemModel>>
        {
        }
    }
}