using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SetupSettingCasesAngular : RequestHandler<SetupSettingCasesAngular.Request, SettingCasesModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupSettingCasesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static SettingCaseModel2 GetSettingCaseModel2(SettingCase x)
        {
            return new SettingCaseModel2
            {
                Id = x.Case.Id,
                CaseId = x.Case.Id.ToString(),
                CaseControlNumber = x.Case.ControlNumber,
                DisplayOrderNumber = x.DisplayOrderNumber,
                SettingCaseId = x.Id,
                CaseDescription = x.Case.GetCaseDetails()
            };
        }

        private SettingCasesModel Get(Setting setting)
        {
            var model = new SettingCasesModel
            {
                Id = setting.Id,
                Cases = setting.Cases
                    .Where(x => !x.Withdrawn)
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(GetSettingCaseModel2)
                    .ToList()
            };
            model.CasesCount = model.Cases.Count;

            var user = _mediator.CurrentUser();
            var workingSet = _mediator.TryGetWorkingSetByWorkingSetTypeAndReferenceIdAndOwner(WorkingSetType.Setting, setting.Id, user);

            if (!(workingSet is null))
            {
                model.WorkingSet = new WorkingSetDetailsModel
                {
                    Id = workingSet.Id,
                    IsInMyWorkingSet = true,
                    WorkingSetName = workingSet.Name
                };
            }

            var workingSets = _mediator.Send(new GetWorkingSetsForUserAngular.Request()).Result.Items;
            var otherWorkingSets = workingSets
                .Where(x => x.Id != (workingSet?.Id ?? 0))
                .Select(x => new KeyValue(x.Id, x.Name, x.Current))
                .ToList();

            if (otherWorkingSets.Any())
            {
                model.HasSelectedWorkingSetToAdd = true;
                model.SelectedWorkingSetToAdd = otherWorkingSets.Any(x => x.Selected) ? otherWorkingSets.First(x => x.Selected) : otherWorkingSets.First();
                model.OtherWorkingSetsToAdd = otherWorkingSets.Where(x => x.Id != model.SelectedWorkingSetToAdd.Id).ToList();
            }

            return model;
        }

        protected override SettingCasesModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SettingCasesModel
                {
                    Alert = alert
                };
            }

            var setting = _mediator.GetSetting(request.SettingId); // checked

            return Get(setting);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SettingCasesModel>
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