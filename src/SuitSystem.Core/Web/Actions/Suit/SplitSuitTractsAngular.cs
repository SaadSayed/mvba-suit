using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class SplitSuitTractsAngular : RequestHandler<SplitSuitTractsAngular.Request, SplitTractListAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SplitSuitTractsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SplitTractListAngularModel Split(Tract tract, ICollection<int> propertyAccountIds)
        {

            var notification = _mediator.Send(new SplitTract.Request(tract, propertyAccountIds)).Result;
            if (!notification.Item2.IsValid)
            {
                return new SplitTractListAngularModel
                {
                    Alert = Alert.Failure(notification.Item2.ToString())
                };
            }

            var response = notification.Item1;
            response.Alert = Alert.Success("Tract was successfully split");
            return response;

        }

        protected override SplitTractListAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SplitTractListAngularModel
                {
                    Alert = alert
                };
            }

            var tract = _mediator.GetTract(request.Id); // checked

            var propertyAccountIds = new HashSet<int>();
            foreach (var id in request.ItemIds)
            {
                var tractPropertyAccount = _mediator.GetTractPropertyAccount(id); // checked
                propertyAccountIds.Add(tractPropertyAccount.Id);
            }

            return Split(tract, propertyAccountIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SplitTractListAngularModel>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(TractPropertyAccount)), ValidationFieldLabel("Tract Property Account")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationType(typeof(Tract))]
            public string Id { get; set; } = "";
        }
    }
}