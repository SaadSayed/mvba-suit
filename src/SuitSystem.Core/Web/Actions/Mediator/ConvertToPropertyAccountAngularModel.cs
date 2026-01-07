using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

using User = SuitSystem.Core.Domain.User;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToPropertyAccountAngularModel : RequestHandler<ConvertToPropertyAccountAngularModel.Request, BankruptcyPropertyAccountAngularModel>
    {
        public const string NoPropertyAccountCanBeAddedMessage = "New Property Account cannot be added because the Case has a Judgment Date.";

        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToPropertyAccountAngularModel(
            IMediator mediator,
            IValidationService validationService,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _validationService = validationService;
            _ravenDbRepository = ravenDbRepository;
        }

        private BankruptcyPropertyAccountAngularModel Convert(Tract source, User user)
        {
            var @case = source.Case;
            var model = Convert(@case);
            model.TractId = source.Id;
            model.IsTractDeactivated = source.Inactive;
            model.IsDeactivated = model.IsCaseDeactivated || model.IsTractDeactivated;
            var jurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName().ToList();
            model.Jurisdiction = new DropDownListModel
            {
                Values = jurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName
                    .Where(x => source.Case.FilingCounty?.CollectableJurisdictions.Contains(x) != false)
                    .Select(x => GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(x, false))
                    .ToList()
            };

            var enterprisePropertyAccounts = _mediator.Send(new GetDistinctBatchPropertyAccountsNotAlreadyInCase.Request(user, @case)).Result.ToList();
            var jurisdictionLookUp = jurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName.ToDictionary(x => x.Key, x => x.ContractSortName);

            model.BatchJurisdiction = new DropDownListModel
            {
                Values = enterprisePropertyAccounts
                    .Where(x => jurisdictionLookUp.ContainsKey(x.JurisdictionKey))
                    .Select(x => new KeyValue(x.EnterprisePropertyAccountId, $"{jurisdictionLookUp[x.JurisdictionKey]} - {x.OwnerName} - {x.AccountNumber}"))
                    .ToList()
            };
            model.HasBatchJurisdictions = model.BatchJurisdiction.Values.Any();
            return model;
        }

        private BankruptcyPropertyAccountAngularModel Convert(CalculationDate calculationDate, TractPropertyAccount source)
        {
            var tract = source.Tract;
            var model = Convert(tract.Case);
            model.Id = source.Id.ToString();
            model.TractId = tract.Id;
            model.IsTractDeactivated = tract.Inactive;
            model.AccountNumber = source.AccountNumber;
            model.GeoNumber = source.GeoNumber;
            model.EnterprisePropertyAccountId = !(source.EnterprisePropertyAccountId is null) && _ravenDbRepository.Exists<EnterprisePropertyAccount>(source.EnterprisePropertyAccountId) ? source.EnterprisePropertyAccountId : null;
            model.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(source.Jurisdiction, false);
            model.PropertyType.SelectedValue = GetPropertyAccountTypesDropDownList.GetItem(source.AccountType);
            model.ShowMOIS = source.Jurisdiction.BaseTaxType == BaseTaxType.Mois;
            model.IsDeactivated = source.HasBeenDismissed;
            model.HasJudgmentTaxRecords = model.HasJudgment && source.JudgmentTaxRecords.Any();

            if (model.HasJudgmentTaxRecords)
            {
                model.JudgmentTaxRecords = GetJudgmentTaxRecords(source.JudgmentTaxRecords);
            }

            model.TaxRecords = GetTaxRecords(calculationDate, source.TractTaxRecords.Select(x => _mediator.Send(new CalculateTaxes.Request(x, tract.Case.FileDate.HasValue, calculationDate, tract.Case.JudgmentDate)).Result));
            model.TaxCalculationMonth = _mediator.Send(new GetMonthsDropDownList.Request(calculationDate.Month)).Result;
            model.TaxCalculationYear = calculationDate.Year;
            model.Request.PropertyAccountId = source.Id;
            model.HasTaxRecords = source.TractTaxRecords.Any();

            return model;
        }

        private BankruptcyPropertyAccountAngularModel Convert(Case @case)
        {
            var model = new BankruptcyPropertyAccountAngularModel
            {
                Jurisdiction = _mediator.Send(new GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.Request(includeOfflineStatus:false)).Result,
                PropertyType = _mediator.Send(new GetPropertyAccountTypesDropDownList.Request()).Result,
                CaseDetails = @case.GetCaseDetails(),
                IsCaseDeactivated = @case.Inactive,
                CanBeDeleted = _mediator.Send(new GetSuitCaseCanBeDeleted.Request(@case)).Result,
                HasJudgment = @case.HasJudgment,
                NoNewPropertyAccountAlert = Alert.Warning(NoPropertyAccountCanBeAddedMessage, 422)
            };
            var validations = _validationService.For<TractPropertyAccount, BankruptcyPropertyAccountAngularModel>().GetValidations(model);
            model.Validation = new ValidationModel(validations);
            return model;
        }

        private static List<TaxRecordAngularModel> GetTaxRecords(CalculationDate calculationDate, IEnumerable<CalculatedTaxRecordModel> calculatedTaxRecordModels)
        {
            var taxRecords = calculatedTaxRecordModels.OrderBy(x => x.TaxYear)
                .Select(GetTaxRecordModel2)
                .ToList();

            var yearTotals = new List<TaxRecordAngularModel>();
            yearTotals.AddRange(taxRecords.GroupBy(x => x.TaxYear).Select(GetTaxRecordModel2WithPenaltyAndInterestSubtotal));

            taxRecords.AddRange(yearTotals);
            taxRecords = taxRecords
                .OrderBy(x => x.TaxYear)
                .ThenBy(x => x.IsSubTotal).ToList();

            if (taxRecords.Count > 0)
            {
                taxRecords.Add(new TaxRecordAngularModel
                {
                    BaseTax = yearTotals.Sum(y => y.BaseTax),
                    MaintenanceOperationsTax = yearTotals.Sum(y => y.MaintenanceOperationsTax),
                    InterestSinkingTax = yearTotals.Sum(y => y.InterestSinkingTax),
                    PenaltyDue = yearTotals.Sum(y => y.PenaltyDue),
                    InterestDue = yearTotals.Sum(y => y.InterestDue),
                    FeeDue = yearTotals.Sum(y => y.FeeDue),
                    TotalDue = yearTotals.Sum(y => y.TotalDue),
                    IsTotal = true,
                    TotalDescription = "Total Due " + calculationDate.DisplayString
                });
            }

            return taxRecords;
        }

        private BankruptcyPropertyAccountAngularModel Populate(BankruptcyPropertyAccountAngularModel model, EnterprisePropertyAccount source)
        {
            model.EnterprisePropertyAccountId = !(source.EnterprisePropertyAccountId is null) && _ravenDbRepository.Exists<EnterprisePropertyAccount>(source.EnterprisePropertyAccountId) ? source.EnterprisePropertyAccountId : null;
            model.AccountNumber = source.AccountNumber;
            model.GeoNumber = source.GeoNumber;
            var situsAddress = source.GetSitusAddress();
            model.SitusAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(situsAddress)).Result;
            var jurisdiction = _mediator.GetJurisdiction(source.JurisdictionKey);
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

            model.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false);
            model.BatchJurisdiction.SelectedValue = model.BatchJurisdiction.Values.FirstOrDefault(x => x.Key == source.EnterprisePropertyAccountId) ?? new KeyValue();
            var propertyType = PropertyAccountType.GetFor(source.PropertyType).OrDefault();
            model.PropertyType.SelectedValue = GetPropertyAccountTypesDropDownList.GetItem(propertyType);

            model.TaxRecords = source.TaxRecords
                .Where(x => !(x.BaseTax == 0 && x.MaintenanceOperationsTax == 0 && x.InterestSinkingTax == 0) || PaidIndicatorType.GetFor(x.PaidIndicator) != PaidIndicatorType.Yes)
                .Select(x => GetTaxRecordModel2(subjurisdictionCache, x))
                .ToList();

            var yearTotals = new List<TaxRecordAngularModel>();
            yearTotals.AddRange(model.TaxRecords.GroupBy(x => x.TaxYear).Select(GetTaxRecordModel2Subtotal));

            model.TaxRecords.AddRange(yearTotals);
            model.TaxRecords = model.TaxRecords.OrderBy(x => x.TaxYear).ThenBy(x => x.IsSubTotal).ToList();

            if (model.TaxRecords.Count > 0)
            {
                model.TaxRecords.Add(new TaxRecordAngularModel
                {
                    BaseTax = yearTotals.Sum(y => y.BaseTax),
                    MaintenanceOperationsTax = yearTotals.Sum(y => y.MaintenanceOperationsTax),
                    InterestSinkingTax = yearTotals.Sum(y => y.InterestSinkingTax),
                    IsTotal = true,
                });
            }

            return model;
        }

        private BankruptcyPropertyAccountAngularModel Convert(BankruptcyTract source, User user)
        {
            var @case = source.BankruptcyCase;
            var model = Convert(@case);
            model.TractId = source.Id;
            model.IsTractDeactivated = source.Inactive;
            var jurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName().ToList();
            model.Jurisdiction = new DropDownListModel
            {
                Values = jurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName.Select(x => GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(x, false)).ToList()
            };

            var enterprisePropertyAccounts = _mediator.Send(new GetDistinctBatchPropertyAccountsNotAlreadyInCase.Request(user, @case)).Result.ToList();
            var jurisdictionLookUp = jurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName.ToDictionary(x => x.Key, x => x.ContractSortName);

            model.BatchJurisdiction = new DropDownListModel
            {
                Values = enterprisePropertyAccounts.Select(x => new KeyValue(x.EnterprisePropertyAccountId, $"{jurisdictionLookUp[x.JurisdictionKey]} - {x.OwnerName} - {x.AccountNumber}")).ToList()
            };
            model.HasBatchJurisdictions = model.BatchJurisdiction.Values.Any();
            return model;
        }

        private BankruptcyPropertyAccountAngularModel Convert(BankruptcyCase bankruptcyCase)
        {
            var model = new BankruptcyPropertyAccountAngularModel
            {
                Jurisdiction = _mediator.Send(new GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.Request(includeOfflineStatus:false)).Result,
                PropertyType = _mediator.Send(new GetPropertyAccountTypesDropDownList.Request()).Result,
                CaseDetails = bankruptcyCase.GetCaseDetails()
            };
            var validations = _validationService.For<BankruptcyPropertyAccount, BankruptcyPropertyAccountAngularModel>().GetValidations(model);
            model.Validation = new ValidationModel(validations);

            var requestValidations = _validationService.For<TaxRecordRequestModel, TaxRecordRequestModel>().GetValidations(model.Request);
            model.Request.Validation = new ValidationModel(requestValidations);

            return model;
        }

        private BankruptcyPropertyAccountAngularModel Convert(CalculationDate calculationDate, BankruptcyPropertyAccount source)
        {
            var tract = source.BankruptcyTract;
            var model = Convert(tract.BankruptcyCase);
            model.Id = source.Id.ToString();
            model.TractId = tract.Id;
            model.IsTractDeactivated = tract.Inactive;
            model.AccountNumber = source.AccountNumber;
            model.GeoNumber = source.GeoNumber;
            model.EnterprisePropertyAccountId = !(source.EnterprisePropertyAccountId is null) && _ravenDbRepository.Exists<EnterprisePropertyAccount>(source.EnterprisePropertyAccountId) ? source.EnterprisePropertyAccountId : null;
            model.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(source.Jurisdiction, false);
            model.PropertyType.SelectedValue = GetPropertyAccountTypesDropDownList.GetItem(source.AccountType);
            model.ShowMOIS = source.Jurisdiction.BaseTaxType == BaseTaxType.Mois;
            model.IsDeactivated = source.HasBeenDismissed;
            var calculatedTaxRecordModels = source.BankruptcyTaxRecords
                .Select(x => _mediator.Send(new ConvertBankruptcyTaxRecordToCalculatedTaxRecordModel.Request(x, calculationDate)).Result)
                .ToList();
            model.TaxRecords = CalculateTaxRecordTotalDueForAngular.GetTaxRecordsForAngular(calculationDate, calculatedTaxRecordModels).ToList();
            model.TaxCalculationMonth = _mediator.Send(new GetMonthsDropDownList.Request(calculationDate.Month)).Result;
            model.TaxCalculationYear = calculationDate.Year;
            model.Request.PropertyAccountId = source.Id;
            model.HasTaxRecords = source.BankruptcyTaxRecords.Any();

            return model;
        }

        private static List<TaxRecordAngularModel> GetJudgmentTaxRecords(IEnumerable<JudgmentTaxRecord> judgmentTaxRecords)
        {
            var taxRecords = judgmentTaxRecords.OrderBy(x => x.TaxYear)
                .Select(GetTaxRecordModel2)
                .ToList();

            var yearTotals = new List<TaxRecordAngularModel>();
            yearTotals.AddRange(taxRecords.GroupBy(x => x.TaxYear).Select(GetTaxRecordModel2WithPenaltyAndInterestSubtotal));

            taxRecords.AddRange(yearTotals);
            taxRecords = taxRecords
                .OrderBy(x => x.TaxYear)
                .ThenBy(x => x.IsSubTotal).ToList();

            if (taxRecords.Count > 0)
            {
                taxRecords.Add(new TaxRecordAngularModel
                {
                    BaseTax = yearTotals.Sum(y => y.BaseTax),
                    MaintenanceOperationsTax = yearTotals.Sum(y => y.MaintenanceOperationsTax),
                    InterestSinkingTax = yearTotals.Sum(y => y.InterestSinkingTax),
                    PenaltyDue = yearTotals.Sum(y => y.PenaltyDue),
                    InterestDue = yearTotals.Sum(y => y.InterestDue),
                    FeeDue = yearTotals.Sum(y => y.FeeDue),
                    TotalDue = yearTotals.Sum(y => y.TotalDue),
                    IsTotal = true,
                    TotalDescription = "Total Due "
                });
            }

            return taxRecords;
        }

        private static TaxRecordAngularModel GetTaxRecordModel2WithPenaltyAndInterestSubtotal(IGrouping<int, TaxRecordAngularModel> x)
        {
            var result = GetTaxRecordModel2Subtotal(x);

            result.PenaltyDue = x.Sum(y => y.PenaltyDue);
            result.InterestDue = x.Sum(y => y.InterestDue);
            result.FeeDue = x.Sum(y => y.FeeDue);
            result.TotalDue = x.Sum(y => y.TotalDue);
            return result;
        }

        private static TaxRecordAngularModel GetTaxRecordModel2Subtotal(IGrouping<int, TaxRecordAngularModel> x)
        {
            return new TaxRecordAngularModel
            {
                BaseTax = x.Sum(y => y.BaseTax),
                MaintenanceOperationsTax = x.Sum(y => y.MaintenanceOperationsTax),
                InterestSinkingTax = x.Sum(y => y.InterestSinkingTax),
                TaxYear = x.Key,
                IsSubTotal = true
            };
        }

        private static TaxRecordAngularModel GetTaxRecordModel2(CalculatedTaxRecordModel x)
        {
            return new TaxRecordAngularModel
            {
                Id = x.Id,
                Key = x.Key,
                SubjurisdictionId = x.SubjurisdictionId,
                SubjurisdictionName = x.SubjurisdictionName,
                DelinquencyDate = x.DelinquencyDate,
                TaxYear = x.TaxYear,
                BaseTax = x.BaseTax,
                MaintenanceOperationsTax = x.MaintenanceOperationsTax,
                InterestSinkingTax = x.InterestSinkingTax,
                FeeDue = x.FeeDue,
                PenaltyDue = x.PenaltyDue,
                InterestDue = x.InterestDue,
                TotalDue = x.TotalDue
            };
        }

        private static TaxRecordAngularModel GetTaxRecordModel2(JudgmentTaxRecord x)
        {
            return new TaxRecordAngularModel
            {
                Id = x.Id,
                Key = x.Key,
                SubjurisdictionId = x.Subjurisdiction.Id,
                SubjurisdictionName = x.Subjurisdiction.ContractSortName,
                TaxYear = x.TaxYear,
                BaseTax = x.BaseTax,
                MaintenanceOperationsTax = x.MaintenanceOperationsTax,
                InterestSinkingTax = x.InterestSinkingTax,
                FeeDue = x.FeeDue,
                PenaltyDue = x.PenaltyDue,
                InterestDue = x.InterestDue,
                TotalDue = x.TotalDue
            };
        }

        private static TaxRecordAngularModel GetTaxRecordModel2(SubjurisdictionCache subjurisdictionCache, TaxRecord x)
        {
            var subjurisdiction = subjurisdictionCache.TryGet(x.SubjurisdictionKey);
            var taxRecord = new TaxRecordAngularModel
            {
                BaseTax = x.BaseTax,
                InterestSinkingTax = x.InterestSinkingTax,
                MaintenanceOperationsTax = x.MaintenanceOperationsTax,
                TaxYear = x.TaxYear,
                DelinquencyDate = x.DelinquencyDate.TryConvertToLocalDateTimeIfTimeZoneIsUTC(),
                SubjurisdictionName = subjurisdiction?.ContractSortName,
                SubjurisdictionId = subjurisdiction?.Id ?? 0
            };
            return taxRecord;
        }

        protected override BankruptcyPropertyAccountAngularModel Handle(Request request)
        {
            // ---- suit
            if (!(request.Case is null))
            {
                var model = Convert(request.Case);
                if (!(request.EnterprisePropertyAccount is null))
                {
                    return Populate(model, request.EnterprisePropertyAccount);
                }

                return model;
            }

            if (!(request.Tract is null) && !(request.User is null))
            {
                var model = Convert(request.Tract, request.User);
                if (!(request.EnterprisePropertyAccount is null))
                {
                    return Populate(model, request.EnterprisePropertyAccount);
                }

                return model;
            }

            if (!(request.TractPropertyAccount is null))
            {
                return Convert(request.CalculationDate, request.TractPropertyAccount);
            }

            // ---- bankruptcy
            if (!(request.BankruptcyCase is null))
            {
                var model = Convert(request.BankruptcyCase);
                if (!(request.EnterprisePropertyAccount is null))
                {
                    return Populate(model, request.EnterprisePropertyAccount);
                }

                return model;
            }

            if (!(request.BankruptcyTract is null) && !(request.User is null))
            {
                var model = Convert(request.BankruptcyTract, request.User);
                if (!(request.EnterprisePropertyAccount is null))
                {
                    return Populate(model, request.EnterprisePropertyAccount);
                }

                return model;
            }

            return Convert(request.CalculationDate, request.BankruptcyPropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyPropertyAccountAngularModel>
        {
            public Request([NotNull] BankruptcyCase bankruptcyCase, EnterprisePropertyAccount source = null)
            {
                BankruptcyCase = bankruptcyCase;
                EnterprisePropertyAccount = source;
            }

            public Request([NotNull] BankruptcyTract bankruptcyTract, User user, EnterprisePropertyAccount source = null)
            {
                BankruptcyTract = bankruptcyTract;
                User = user;
                EnterprisePropertyAccount = source;
            }

            public Request([NotNull] CalculationDate calculationDate, [NotNull] BankruptcyPropertyAccount source)
            {
                CalculationDate = calculationDate;
                BankruptcyPropertyAccount = source;
            }

            public Request([NotNull] Case @case, EnterprisePropertyAccount source = null)
            {
                Case = @case;
                EnterprisePropertyAccount = source;
            }

            public Request([NotNull] Tract tract, [NotNull] User user, EnterprisePropertyAccount source = null)
            {
                Tract = tract;
                User = user;
                EnterprisePropertyAccount = source;
            }

            public Request([NotNull] CalculationDate calculationDate, [NotNull] TractPropertyAccount tractPropertyAccount)
            {
                CalculationDate = calculationDate;
                TractPropertyAccount = tractPropertyAccount;
            }

            [CanBeNull]
            public Case Case { get; }
            [CanBeNull]
            public BankruptcyCase BankruptcyCase { get; }
            [CanBeNull]
            public CalculationDate CalculationDate { get; }
            [CanBeNull]
            public TractPropertyAccount TractPropertyAccount { get; }
            [CanBeNull]
            public BankruptcyPropertyAccount BankruptcyPropertyAccount { get; }
            [CanBeNull]
            public BankruptcyTract BankruptcyTract { get; }
            [CanBeNull]
            public Tract Tract { get; }
            [CanBeNull]
            public User User { get; }
            [CanBeNull]
            public EnterprisePropertyAccount EnterprisePropertyAccount { get; }
        }
    }
}