using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.CaseIndexWindowsService.Converters;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetNormalWorkingSetAngular : RequestHandler<GetNormalWorkingSetAngular.Request, CaseSetEditModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetNormalWorkingSetAngular(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private CaseSetEditModel Edit(WorkingSet workingSet)
        {
            var caseSet = workingSet.WorkingSetType.GetWorkingSetContainer(_mediator, workingSet.ReferenceId);

            var currentUser = _mediator.CurrentUser();
            var shares = _mediator.GetWorkingSetsByReferenceId(workingSet.ReferenceId).ToList();
            var model = new CaseSetEditModel
            {
                Id = workingSet.ReferenceId,
                Name = workingSet.Name,
                IsCurrent = workingSet.IsCurrent,
                DisplayOrderNumber = workingSet.DisplayOrderNumber,
                SharedWorkingSet = shares.Count > 1,
                ShareWorkingSetsWithUser = new ShareWorkingSetsWithUserModel
                {
                    User = new DropDownListModel
                    {
                        Values = _mediator.Send(new GetActiveUsersThatHaveAnEmailAddressOrderedByDisplayName.Request()).Result.Select(x => new KeyValue(x.LoginName, x.DisplayName)).ToList()
                    }
                },
                WorkingSet = new WorkingSetDetailsModel
                {
                    Id = workingSet.Id,
                    WorkingSetName = workingSet.Name,
                    WorkingSetType = workingSet.WorkingSetType.Description,
                    IsInMyWorkingSet = true
                },
                CurrentlySharedWith = shares
                    .Where(x => x.Owner != currentUser)
                    .Select(x => x.Owner)
                    .Distinct()
                    .Select(x => x.DisplayName)
                    .OrderBy(x => x)
                    .ToList()
                    .CombineAsEnglishSentence()
            };

            if (!(caseSet is null))
            {
                var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
                var userCache = _mediator.CreateUserCache();
                var cases = caseSet.GetOrderedCases().ToList();
                model.CaseOrder = _mediator.Send(new GetEntitySortOrder.Request(nameof(Case))).Result;
                model.Cases = cases
                    .Select(x => _mediator.Send(new ConvertDomainCaseToRavenSuitCase.Request(x)).Result)
                    .Select((x, i) => new { @case = x, index = i })
                    .Select(x => _mediator.Send(new ConvertToSuitCaseListing.Request(x.@case, true, subjurisdictionCache, userCache, x.index + 1)).Result)
                    .ToList();
                model.CasesCount = model.Cases.Count;
                model.CanGenerateReleaseOfLisPendensOnly = cases.All(y => y.Inactive);
                model.EntityType = cases.Any(x => x.SuitType != SuitType.TaxWarrant) ? DocumentSelectionType.CaseSet.Key : DocumentSelectionType.TaxWarrantSet.Key;
            }

            var workingSets = _mediator.Send(new GetWorkingSetsForUserAngular.Request()).Result.Items;
            var otherWorkingSets = workingSets
                .Where(x => x.Id != workingSet.Id)
                .Select(x => new KeyValue(x.Id, x.Name, x.Current))
                .ToList();

            if (otherWorkingSets.Any())
            {
                model.HasSelectedWorkingSetToAdd = true;
                model.SelectedWorkingSetToAdd = otherWorkingSets.Any(x => x.Selected) ? otherWorkingSets.First(x => x.Selected) : otherWorkingSets.First();
                model.OtherWorkingSetsToAdd = otherWorkingSets.Where(x => x.Id != model.SelectedWorkingSetToAdd.Id).ToList();
            }

            var validations = _validationService.For<WorkingSet, WorkingSetModel>().GetValidations(model);
            model.Validation = new ValidationModel(validations);
            return model;
        }

        protected override CaseSetEditModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new CaseSetEditModel
                {
                    Alert = alert
                };
            }

            var workingSet = _mediator.GetWorkingSet(request.WorkingSetId); // checked

            return Edit(workingSet);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CaseSetEditModel>
        {
            public Request(string workingSetId)
            {
                WorkingSetId = workingSetId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(WorkingSet))]
            public string WorkingSetId { get; }
        }
    }
}