using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class CreateCaseFromSelectedPropertyAccountsAngular : RequestHandler<CreateCaseFromSelectedPropertyAccountsAngular.Request, SuitCaseEditModel>
    {
        private const string SelectAtLeastOnePropertyAccountToSave = "Select at least one PropertyAccount!";
        public const string Warning_SelectedAccountsHaveActiveCases = "There are already cases in the system that contain the selected property accounts. You can choose to use one of these cases or continue to create a new case.";
        public const string UserMessage = "usermessage";

        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateCaseFromSelectedPropertyAccountsAngular(
            IMediator mediator,
            IRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        private SuitCaseEditModel TryCreateCase(IList<string> enterprisePropertyAccountIds, [CanBeNull] string suitType, bool requestIgnoreExistingCases)
        {
            var enterprisePropertyAccounts = _mediator.GetEnterprisePropertyAccountsInOrder(enterprisePropertyAccountIds).ToList();
            var commonCounties = GetCommonPotentialFilingCounties(enterprisePropertyAccounts);
            if (!commonCounties.Any())
            {
                return new SuitCaseEditModel
                {
                    Alert = Alert.Failure("The accounts you selected do not have a potential filing county in common.")
                };
            }

            if (!requestIgnoreExistingCases)
            {
                var accountsInActiveSuitWithSelectedSuitType = GetCaseLinks(enterprisePropertyAccounts)
                    .Where(x => x.IsInActiveSuit)
                    .Where(x => null == suitType || x.SuitType == suitType)
                    .ToList();

                if (accountsInActiveSuitWithSelectedSuitType.Any())
                {
                    return new SuitCaseEditModel
                    {
                        Alert = Alert.Warning(Warning_SelectedAccountsHaveActiveCases, 422)
                    };
                }
            }

            return CreateCase(enterprisePropertyAccounts, suitType);
        }

        private SuitCaseEditModel CreateCase(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, [CanBeNull] string suitType)
        {
            var @case = _mediator.Send(new ConvertToSuitCase.Request(enterprisePropertyAccounts, suitType)).Result;
            var alert = _mediator.SaveToSqlServer(@case);
            if (!alert.IsSuccess())
            {
                return new SuitCaseEditModel
                {
                    Alert = alert
                };
            }

            var model = _mediator.Send(new ConvertToSuitCaseEditModel.Request(@case)).Result;
            alert = alert.ToAlert("Case was successfully created for the selected property accounts.");
            var savedModel = new SavedModelWithStringId
            {
                Id = @case.ControlNumber,
                Alert = alert
            };
            _mediator.Send(new AddEntryToSession.Request(UserMessage, savedModel)).Wait();
            model.Alert = alert;
            return model;
        }

        private IEnumerable<PropertyAccountCaseLinkModel> GetCaseLinks(IEnumerable<EnterprisePropertyAccount> propertyAccountsOrderedByDisplayOrderNumber)
        {
            var propertyAccountsWithAssociatedCases = propertyAccountsOrderedByDisplayOrderNumber
                .Select(batchPropertyAccount => _repository.GetAll(new GetMultipleDomainEntitiesByEnterprisePropertyAccountId<TractPropertyAccount>(batchPropertyAccount.EnterprisePropertyAccountId))
                    .Select(account => account.Tract)
                    .Select(x => x.Case)
                    .Distinct()
                    .Select(GetPropertyAccountCaseLinkModel)
                    .ToList())
                .SelectMany(x => x).ToList();
            return propertyAccountsWithAssociatedCases;
        }

        private static PropertyAccountCaseLinkModel GetPropertyAccountCaseLinkModel(Case @case)
        {
            return new PropertyAccountCaseLinkModel
            {
                SuitType = @case.SuitType.Key,
                IsInActiveSuit = !@case.Inactive && !@case.HasJudgment
            };
        }

        private IEnumerable<County> GetCommonPotentialFilingCounties(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts)
        {
            var jurisdictionCache = _mediator.GetJurisdictionCache();
            var jurisdictionKeys = enterprisePropertyAccounts.Select(x => x.JurisdictionKey).Distinct().ToList();
            var collectableCounties = jurisdictionKeys
                .Select(x => jurisdictionCache.Get(x).FilingCounties)
                .ToArray();
            if (!collectableCounties.Any())
            {
                return new List<County>();
            }

            IEnumerable<County> commonCounties = new List<County>(collectableCounties.First());
            // ReSharper disable once LoopCanBeConvertedToQuery
            foreach (var setOfCounties in collectableCounties.Skip(1))
            {
                commonCounties = commonCounties.Intersect(setOfCounties);
            }

            return commonCounties;
        }

        protected override SuitCaseEditModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SuitCaseEditModel
                {
                    Alert = alert
                };
            }
            if (request.EnterprisePropertyAccountIds.Count == 0)
            {
                return new SuitCaseEditModel
                {
                    Alert = Alert.Failure(SelectAtLeastOnePropertyAccountToSave)
                };
            }
            return TryCreateCase(request.EnterprisePropertyAccountIds, request.SuitType, request.IgnoreExistingCases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseEditModel>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public IList<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
            [TsNull, CanBeNull, ValidationType(typeof(SuitType))]
            public string SuitType { get; set; }
            public bool IgnoreExistingCases { get; set; }
        }
    }
}