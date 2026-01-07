using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DeleteSettingByIdAngular : RequestHandler<DeleteSettingByIdAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSettingByIdAngular(
            IMediator mediator,
            ISaveService saveService,
            IRepository repository)
        {
            _mediator = mediator;
            _saveService = saveService;
            _repository = repository;
        }

        private Alert Delete(Setting setting)
        {
            if (setting.Cases.Any())
            {
                return Alert.Failure("Cannot delete a Setting that has cases.");
            }

            var alert = _saveService.Delete<Setting>(setting.Id);
            if (!alert.IsSuccess())
            {
                return alert.BuildAlert<Setting>(Operation.Delete);
            }

            var user = _mediator.CurrentUser();
            var workingSets = _repository.GetAll(new TryGetWorkingSetByWorkingSetTypeAndReferenceIdAndOwner.Request(WorkingSetType.Setting, setting.Id, user));
            _repository.DeleteAll(workingSets);
            return Alert.Success("Setting was successfully deleted");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var setting = _mediator.GetSetting(request.SettingId); // checked

            return Delete(setting);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] string settingId)
            {
                SettingId = settingId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Setting))]
            public string SettingId { get; }
        }
    }
}