using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class CreateNormalWorkingSetAngular : RequestHandler<CreateNormalWorkingSetAngular.Request, WorkingSetSavedResult>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateNormalWorkingSetAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private WorkingSetSavedResult Save(Request request)
        {
            var workingSetModel = new WorkingSetModel2
            {
                Name = request.Name,
                WorkingSetType = WorkingSetType.Normal.Key
            };
            _mediator.Send(new CreateNewWorkingSet.Request(workingSetModel)).Wait();

            return new WorkingSetSavedResult
            {
                Alert = workingSetModel.Alert,
                Identifier = workingSetModel.Id.ToString(),
                DisplayText = workingSetModel.DisplayName
            };
        }

        protected override WorkingSetSavedResult Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new WorkingSetSavedResult
                {
                    Alert = alert
                };
            }
            return Save(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<WorkingSetSavedResult>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Name { get; set; } = "";
        }
    }
}