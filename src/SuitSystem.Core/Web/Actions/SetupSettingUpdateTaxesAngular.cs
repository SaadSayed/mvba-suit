using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SetupSettingUpdateTaxesAngular : RequestHandler<SetupSettingUpdateTaxesAngular.Request, WorkingSetUpdateTaxModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupSettingUpdateTaxesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private WorkingSetUpdateTaxModel Edit(Setting setting, WorkingSet workingSet = null)
        {

            var model = new WorkingSetUpdateTaxModel
            {
                Id = setting.Id,
                Name = setting.SearchName
            };
            if (!(workingSet is null))
            {
                model.Name = workingSet.DisplayName;
                model.WorkingSetId = workingSet.Id;
            }

            var cases = setting.GetOrderedCases().Where(x => !x.Inactive).ToList();
            model.CaseCount = cases.Count;

            foreach (var @case in cases)
            {
                model.Cases.Add(_mediator.Send(new GetSuitCaseCurrentTaxes.Request(@case)).Result);
            }

            model.CanUpdateTaxes = model.Cases.Any(x => x.CanUpdateTaxes);
            model.CaseCount = model.Cases.Count;

            return model;
        }

        protected override WorkingSetUpdateTaxModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new WorkingSetUpdateTaxModel
                {
                    Alert = alert
                };
            }

            var setting = _mediator.GetSetting(request.SettingId); // checked

            WorkingSet workingSet = null;
            if (!string.IsNullOrEmpty(request.WorkingSetId))
            {
                workingSet = _mediator.GetWorkingSet(request.WorkingSetId); // checked
            }

            return Edit(setting, workingSet);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<WorkingSetUpdateTaxModel>
        {
            public Request([NotNull] string settingId, [CanBeNull] string workingSetId)
            {
                SettingId = settingId;
                WorkingSetId = workingSetId;
            }

            [TsNull, CanBeNull, ValidationType(typeof(WorkingSet)), ValidationReplaceZeroValueWithNull]
            public string WorkingSetId { get; internal set; } // internal set so that FieldValidation can ValidationReplaceZeroValueWithNull
            [TsNotNull, NotNull, ValidationType(typeof(Setting))]
            public string SettingId { get; }
        }
    }
}