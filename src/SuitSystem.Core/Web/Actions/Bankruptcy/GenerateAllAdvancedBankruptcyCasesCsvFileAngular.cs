using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GenerateAllAdvancedBankruptcyCasesCsvFileAngular : RequestHandler<GenerateAllAdvancedBankruptcyCasesCsvFileAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateAllAdvancedBankruptcyCasesCsvFileAngular(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private Alert Generate(IHaveBankruptcyCaseSearchFieldsAngular searchModel)
        {
            var (searchQueryModel, searchQueryModelAlert) = _mediator.Send(new TryGetBankruptcyCaseSearchQueryModelOrAlertAngular.Request(searchModel)).Result;
            if (searchQueryModel is null)
            {
                return searchQueryModelAlert;
            }

            IEnumerable<RavenBankruptcyCase> cases;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<RavenBankruptcyCase, BankruptcyCaseSearchIndex>(session);
                query = _mediator.Send(new BuildBankruptcyCaseQuery.Request(searchQueryModel, query)).Result;
                cases = session.GetAllFrom(query).ToList();
            }

            if (!cases.Any())
            {
                return Alert.Failure("Error generating export - no matching Cases");
            }

            return _mediator.Send(new GenerateBankruptcyCasesCsv.Request(cases)).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Generate(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveBankruptcyCaseSearchFieldsAngular
        {
            [TsNotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithKey ChapterTypes { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
            [TsNotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithKey BankruptcyStatusTypes { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
            [TsNotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithKey ActivityTypes { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
            [TsNotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithKey Claimants { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
            [TsNotNull]
            public RadioButtonListRequestModelHavingSelectedKey ClaimantType { get; set; } = new RadioButtonListRequestModelHavingSelectedKey();
            [TsNull]
            public string FilingDateFrom { get; set; }
            [TsNull]
            public string FilingDateTo { get; set; }
            [TsNull]
            public string StatusDateFrom { get; set; }
            [TsNull]
            public string StatusDateTo { get; set; }
            [TsNull]
            public string ActivityDateFrom { get; set; }
            [TsNull]
            public string ActivityDateTo { get; set; }
            public bool ExcludeCasesWithNoAccounts { get; set; }
            [ValidationType(FieldValidationType.ZeroBasedIntegerRange)] // zero because we're getting them all
            public int PageSize { get; set; } = GetMenuModel.PageSize;
            [ValidationType(FieldValidationType.ZeroBasedIntegerRange)]
            public int PageNumber { get; set; }
            [TsNotNull]
            public IList<SelectedValueWithKeyAndSelected> AssetTypes { get; set; } = new List<SelectedValueWithKeyAndSelected>();
            [TsNotNull]
            public RadioButtonListRequestModelHavingSelectedKey SortBy { get; set; } = new RadioButtonListRequestModelHavingSelectedKey();
            [TsNotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithId Courts { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithId();
        }
    }
}