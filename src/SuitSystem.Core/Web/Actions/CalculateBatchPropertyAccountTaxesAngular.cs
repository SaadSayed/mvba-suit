using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class CalculateBatchPropertyAccountTaxesAngular : RequestHandler<CalculateBatchPropertyAccountTaxesAngular.Request, BatchModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public CalculateBatchPropertyAccountTaxesAngular(
            IRepository repository,
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _repository = repository;
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private BatchModel Calculate(RavenBatch batch, bool requestHasPaging, int requestPageNumber, int requestPageSize, int? taxCalculationMonth, int? taxCalculationYear)
        {

            var currentDate = _mediator.CurrentDate();
            var currentMonth = currentDate.Month;

            var batchModel = new BatchModel
            {
                Id = batch.BatchId,
                TaxCalculationMonth = _mediator.Send(new GetMonthsDropDownList.Request(currentMonth)).Result,
                TaxCalculationYear = currentDate.Year
            };

            var propertyAccountIds = batch.PropertyAccounts.OrderBy(x => x.DisplayOrderNumber).Select(x => x.EnterprisePropertyAccountId).ToList();
            if (requestHasPaging)
            {
                propertyAccountIds = propertyAccountIds.Skip(requestPageNumber * requestPageSize).Take(requestPageSize).ToList();
            }

            List<EnterprisePropertyAccount> propertyAccounts;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<EnterprisePropertyAccount, PropertyAccountIndex>(session)
                    .Where(x => x.EnterprisePropertyAccountId.In(propertyAccountIds))
                    .OfType<EnterprisePropertyAccount>();
                propertyAccounts = session.GetAllFrom(query, uint.MaxValue).ToList();
            }

            var userCache = _mediator.CreateUserCache();


            var queryModel = new SubstantialListQueryModel
            {
                TaxCalculationMonth = taxCalculationMonth,
                TaxCalculationYear = taxCalculationYear
            };
            var jurisdictionCache = _mediator.GetJurisdictionCache();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            foreach (var propertyAccountId in propertyAccountIds)
            {
                var propertyAccount = propertyAccounts.FirstOrDefault(x => x.EnterprisePropertyAccountId == propertyAccountId);
                if (propertyAccount is null)
                {
                    continue;
                }

                var jurisdiction = jurisdictionCache.Get(propertyAccount.JurisdictionKey);
                var resultModel = _mediator.Send(new ConvertEnterprisePropertyAccountToPropertyAccountSearchAngularModel.Request(propertyAccount, jurisdiction, new HashSet<string>(), queryModel, userCache, subjurisdictionCache)).Result;
                resultModel.ExistingCases = _repository.GetAll(new GetMultipleDomainEntitiesByEnterprisePropertyAccountId<TractPropertyAccount>(propertyAccountId))
                    .Select(account => account.Tract).Select(x => x.Case).Distinct()
                    .Select(x =>
                    {
                        var keyValue = new KeyValue
                        {
                            Id = x.Id,
                            Key = x.Inactive ? "inactive" : "active",
                            Value = $"{x.GetCaseNumber()} ({x.SuitType.Description})"
                        };
                        return keyValue;
                    })
                    .OrderBy(x => x.Key) // active suits first
                    .ToList();
                batchModel.PropertyAccounts.Add(resultModel);
            }

            batchModel.PropertyAccountsCount = batchModel.PropertyAccounts.Count;
            return batchModel;
        }

        protected override BatchModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BatchModel
                {
                    Alert = alert
                };
            }
            var batch = _mediator.Send(new TryGetBatchByKey.Request(request.Key)).Result;
            if (batch is null)
            {
                return new BatchModel
                {
                    Alert = Alert.Failure("Cannot find batch " + request.Key + " in RavenDB.")
                };
            }

            int? taxCalculationYear = null;
            if (!string.IsNullOrEmpty(request.TaxCalculationYear))
            {
                taxCalculationYear = request.TaxCalculationYear.GetYear();
            }

            int? taxCalculationMonth = null;
            if (!string.IsNullOrEmpty(request.TaxCalculationMonth))
            {
                taxCalculationMonth = request.TaxCalculationMonth.GetMonth();
            }
            return Calculate(batch, request.HasPaging, request.PageNumber, request.PageSize, taxCalculationMonth, taxCalculationYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BatchModel>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Key { get; set; } = "";
            public bool HasPaging { get; set; }
            [ValidationType(FieldValidationType.ZeroBasedIntegerRange)]
            public int PageNumber { get; set; }
            [ValidationType(FieldValidationType.ZeroBasedIntegerRange)] 
            public int PageSize { get; set; } = GetMenuModel.PageSize;
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
            public string TaxCalculationMonth { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string TaxCalculationYear { get; set; }
        }
    }
}