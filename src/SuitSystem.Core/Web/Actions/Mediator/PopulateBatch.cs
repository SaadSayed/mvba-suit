using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateBatch : RequestHandler<PopulateBatch.Request, Alert>
    {
        public const string DuplicateBatchErrorMessage = "There is already batch with name {0} excluding special characters. Please choose another name for your batch.";

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateBatch(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.Batch);
        }

        private Alert Populate(IHavePopulateBatchFields source, RavenBatch batch)
        {
            if (!source.IsValidRavenObject<RavenBatch>(out var alert))
            {
                return alert;
            }

            {
                var user = _mediator.CurrentUser();
                var batches = _mediator.Send(new ListBatchesForUserAngular.Request()).Result.Items.ToList();
                var batchName = _mediator.Send(new GetBatchName.Request(source.Name)).Result;
                if (batches.Any(x => x.CreatedByLoginName == user.LoginName && x.Name.ToIdFormattedString() == batchName.ToIdFormattedString() && x.OwnerLoginName == user.LoginName))
                {
                    var duplicateBatch = batches.First(x => x.CreatedByLoginName == user.LoginName && x.Name.ToIdFormattedString() == batchName.ToIdFormattedString() && x.OwnerLoginName == user.LoginName);
                    return Alert.Failure(string.Format(DuplicateBatchErrorMessage, duplicateBatch.Name));
                }
            }

            batch.Name = source.Name;
            batch.Description = source.Description;
            batch.IsDefault = source.IsDefault;

            return Alert.Empty();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateBatchFields source, RavenBatch batch)
            {
                Source = source;
                Batch = batch;
            }

            public IHavePopulateBatchFields Source { get; }
            public RavenBatch Batch { get; }
        }
    }
}