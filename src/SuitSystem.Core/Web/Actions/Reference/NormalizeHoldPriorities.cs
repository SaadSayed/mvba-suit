using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class NormalizeHoldPriorities : RequestHandler<NormalizeHoldPriorities.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public NormalizeHoldPriorities(
            IMediator mediator,
            ISaveService saveService)
        {
            _mediator = mediator;
            _saveService = saveService;
        }

        private Alert Normalize(List<Hold> holdsInOrder)
        {
            var priority = 1;
            foreach (var letterTemplate in holdsInOrder)
            {
                letterTemplate.Priority = priority++;
            }

            foreach (var hold in holdsInOrder)
            {
                _saveService.Save(hold);
            }

            return Alert.Success("Holds Priorities were successfully updated.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var holds = _mediator
                .GetAllHolds()
                .ToList();
            var holdsInOrder = new List<Hold>();
            foreach (var id in request.SortOrder)
            {
                if (id is null)
                {
                    return Alert.Failure("Unexpectedly received null Hold id in request.");
                }

                var hold = holds.FirstOrDefault(x => x.Id == id.ToInt32());
                if (hold is null)
                {
                    return Alert.Failure("Could not find Hold with id '"+id+"'");
                }
                holdsInOrder.Add(hold);
            }

            // should we do this or complain that not all holds were provided?
            var missing = holds.Where(x => !holdsInOrder.Contains(x)).OrderBy(x => x.Priority).ToList();
            holdsInOrder.AddRange(missing);

            return Normalize(holdsInOrder);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request()
            {
                 // for json
            }

            public Request(IList<string> sortOrder)
            {
                SortOrder = sortOrder;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Hold), FieldValidationType.DomainTypeId), ValidationRequireNonEmpty, ValidationFieldLabel("Hold")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> SortOrder { get; set; } = new List<string>();
        }
    }
}