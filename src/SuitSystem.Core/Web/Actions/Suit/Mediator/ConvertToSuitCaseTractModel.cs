using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSuitCaseTractModel : RequestHandler<ConvertToSuitCaseTractModel.Request, SuitCaseTractModel2>
    {
        private const string NoCoPlaintiffCanBeAddedMessage = "New Co-Plaintiff cannot be added because the Case has a Judgment Date.";
        private readonly IDropDownListValueService _dropDownListValueService;
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSuitCaseTractModel(
            IDropDownListValueService dropDownListValueService,
            IValidationService validationService,
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _dropDownListValueService = dropDownListValueService;
            _validationService = validationService;
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private SuitCaseTractModel2 Convert(Case @case, User user)
        {
            var model = GetTractModel(@case);

            var enterprisePropertyAccounts = _mediator.Send(new GetDistinctBatchPropertyAccountsNotAlreadyInCase.Request(user, @case)).Result.ToList();
            var jurisdictionCache = _mediator.GetJurisdictionCache();
            model.BatchJurisdiction = new DropDownListModel
            {
                Values = enterprisePropertyAccounts
                    .Select(x =>
                    {
                        var jurisdiction = jurisdictionCache.Get(x.JurisdictionKey);
                        return new KeyValue(x.EnterprisePropertyAccountId, $"{jurisdiction.ContractSortName} - {x.OwnerName} - {x.AccountNumber}");
                    })
                    .ToList()
            };
            model.HasBatchJurisdictions = model.BatchJurisdiction.Values.Any();
            return model;
        }

        private SuitCaseTractModel2 Convert(Case @case, User user, EnterprisePropertyAccount source)
        {
            var model = Convert(@case, user);
            model.EnterprisePropertyAccountId = source.EnterprisePropertyAccountId;
            model.AccountNumber = source.AccountNumber;
            model.LegalDescription = source.LegalDescription;
            model.AssessedName = source.OwnerName;
            model.MarketValue = 0;
            model.BatchJurisdiction.SelectedValue = model.BatchJurisdiction.Values.FirstOrDefault(x => x.Key == source.EnterprisePropertyAccountId) ?? new KeyValue();
            var propertyType = PropertyAccountType.GetFor(source.PropertyType).OrDefault();
            model.PropertyType.SelectedValue = GetPropertyAccountTypesDropDownList.GetItem(propertyType);
            model.PropertyAccount = _mediator.Send(new ConvertToPropertyAccountAngularModel.Request(@case, source)).Result;
            model.SitusAddress = model.PropertyAccount.SitusAddress ?? new AngularUsAddressModel(); // situs could be null
            model.TractDefendants = @case.ActiveDefendants
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x => new KeyValue(x.Id, $"Defendant {x.DisplayOrderNumber}: {x.Name}")
                {
                    Selected = true
                })
                .ToList();
            return model;
        }

        private List<TractPropertyAccountListItemAngularModel> GetPropertyAccounts(Case @case, IEnumerable<TractPropertyAccount> propertyAccounts)
        {
            return propertyAccounts.Select(x => GetTractPropertyAccountListItemModel(@case, x)).ToList();
        }

        private TractPropertyAccountListItemAngularModel GetTractPropertyAccountListItemModel(Case @case, TractPropertyAccount x)
        {
            _mediator.Send(new SetCurrentTotalDue.Request(x, @case.FileDate.HasValue)).Wait();
            var propertyAccountModel = new TractPropertyAccountListItemAngularModel
            {
                Id = x.Id,
                AccountNumber = x.AccountNumber,
                GeoNumber = x.GeoNumber,
                JurisdictionName = x.Jurisdiction.ContractSortName,
                TotalTax = x.TractTaxRecords.Sum(y => y.CalculatedAmounts.CurrentMonth.TotalDue).FormatAsDollarValue(),
                EnterprisePropertyAccountId = !(x.EnterprisePropertyAccountId is null) && _ravenDbRepository.Exists<EnterprisePropertyAccount>(x.EnterprisePropertyAccountId) ? x.EnterprisePropertyAccountId : null
            };
            return propertyAccountModel;
        }

        private SuitCaseTractModel2 Convert(Tract source)
        {
            var @case = source.Case;
            var model = GetTractModel(@case);

            model.Id = source.Id;
            model.IsDeactivated = source.HasBeenDismissed;
            model.CanAddTracts = !source.Case.JudgmentDate.HasValue;
            model.TractNumber = source.Inactive ? 0 : source.DisplayOrderNumber;
            model.DisplayOrderNumber = source.DisplayOrderNumber;
            model.MarketValue = source.MarketValue;
            model.AccountNumber = source.AccountNumber;
            model.LegalDescription = source.LegalDescription;
            model.DeedReference = source.DeedReference;
            model.AssessedName = source.AssessedName;
            if (!(source.AccountType is null))
            {
                model.PropertyType.SelectedValue = GetPropertyAccountTypesDropDownList.GetItem(source.AccountType);
            }

            model.SitusAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(source.SitusAddress)).Result;

            var activeTracts = @case.Tracts.ToArray();
            var previous = activeTracts.Previous(source, source);
            var next = activeTracts.Next(source, source);
            model.Previous = new PreviousNext(previous.Id, previous.AccountNumber, previous.DisplayOrderNumber < source.DisplayOrderNumber && previous.Inactive == source.Inactive);
            model.Next = new PreviousNext(next.Id, next.AccountNumber, next.DisplayOrderNumber > source.DisplayOrderNumber && next.Inactive == source.Inactive);

            model.PropertyAccounts = GetPropertyAccounts(@case, source.TractPropertyAccounts.Where(x => !x.Inactive));
            model.InactivePropertyAccounts = GetPropertyAccounts(@case, source.TractPropertyAccounts.Where(x => x.Inactive));

            model.CoPlaintiffs = source.TractCoPlaintiffs.Select(GetTractCoPlaintiffListItemModel).ToList();

            model.HasPotentialCoPlaintiffs = _mediator.Send(new GetCaseCoPlaintiffsWithoutAmounts.Request(source.Case, source)).Result.Any();

            model.TractDefendants = @case.ActiveDefendants.OrderBy(x => x.DisplayOrderNumber)
                .Select(x => new KeyValue(x.Id, $"Defendant {x.DisplayOrderNumber}: {x.Name}")
                {
                    Selected = DefendantIsLinkedToThisTract(source, x)
                })
                .ToList();

            model.PriorSale = _mediator.Send(new ConvertToPriorSaleModel.Request(source)).Result;

            model.MobileHomeLien = new MobileHomeLienAngularModel
            {
                TractId = source.Id,
                Number = source.MobileHomeNumber,
                TaxYears = _dropDownListValueService.GetMobileHomeTaxRecords(source).Select(y => y.TaxYear).Distinct().ToList().GroupNumbersAsText(),
                TotalBaseTax = _dropDownListValueService.GetMobileHomeTaxRecords(source).Sum(y => y.BaseTax).FormatAsDollarValue(),
                LienType = _mediator.Send(new GetMobileHomeLienTypesDropDownList.Request()).Result,
                TaxRecords = source.TractPropertyAccounts
                    .SelectMany(x => x.TractTaxRecords)
                    .Select(GetMobileHomeTaxRecordModel)
                    .ToList()
            };
            if (!(source.MobileHomeLienType is null))
            {
                model.MobileHomeLien.LienType.SelectedValue = GetMobileHomeLienTypesDropDownList.GetItem(source.MobileHomeLienType);
            }

            model.NonMvbaClient = _mediator.Send(new ConvertToNonMvbaClientTractModel2.Request(source)).Result;
            return model;
        }

        private static MobileHomeTaxRecordModel GetMobileHomeTaxRecordModel(TractTaxRecord x)
        {
            return new MobileHomeTaxRecordModel
            {
                TaxRecordId = x.Id,
                SubjurisdictionName = x.Subjurisdiction.ContractSortName,
                TaxYear = x.TaxYear,
                BaseTax = x.BaseTax,
                Selected = x.IsMobileHome
            };
        }

        private TractCoPlaintiffListItemModel GetTractCoPlaintiffListItemModel(TractCoPlaintiff x)
        {
            _mediator.Send(new UpdateCoPlaintiffAmounts.Request(x)).Wait();
            var coPlaintiffModel = new TractCoPlaintiffListItemModel
            {
                Id = x.Id,
                AccountNumber = x.AccountNumber,
                CoPlaintiffName = x.CommonCoPlaintiff.Name,
                TotalAmount = x.TractCoPlaintiffAmounts.Sum(y => y.CurrentTotalDue)
            };
            return coPlaintiffModel;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private static bool DefendantIsLinkedToThisTract(Tract tract, Defendant defendant)
        {
            var linkedTractIds = defendant.GetLinkedTracts().Select(y => y.Id).ToList();
            return linkedTractIds.Contains(tract.Id);
        }

        private SuitCaseTractModel2 GetTractModel(Case @case)
        {
            // ReSharper disable UseObjectOrCollectionInitializer
            var model = new SuitCaseTractModel2();
            model.PropertyType = _mediator.Send(new GetPropertyAccountTypesDropDownList.Request()).Result;
            model.CaseId = @case.Id;
            model.CaseControlNumber = @case.ControlNumber;
            model.CaseDetails = @case.GetCaseDetails();
            model.IsCaseDeactivated = @case.Inactive;
            model.IsDeactivated = @case.Inactive;
            model.SitusAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request((Address)null)).Result;
            model.CanBeDeleted = _mediator.Send(new GetSuitCaseCanBeDeleted.Request(@case)).Result;
            model.HasPotentialCoPlaintiffs = _mediator.Send(new GetCaseCoPlaintiffsWithoutAmounts.Request(@case)).Result.Any();
            model.HasJudgment = @case.HasJudgment;
            model.NoNewCoPlaintiffAlert = Alert.Warning(NoCoPlaintiffCanBeAddedMessage, 422);
            model.NoNewPropertyAccountAlert = Alert.Warning(ConvertToPropertyAccountAngularModel.NoPropertyAccountCanBeAddedMessage, 422);
            model.TractDefendants = @case.ActiveDefendants.OrderBy(x => x.DisplayOrderNumber)
                .Select(x => new KeyValue(x.Id, $"Defendant {x.DisplayOrderNumber}: {x.Name}")
                {
                    Selected = true
                })
                .ToList();
            // ReSharper restore UseObjectOrCollectionInitializer

            
            var validations = _validationService.For<Tract, SuitCaseTractModel2>().GetValidations(model);
            model.Validation = new ValidationModel(validations);
            return model;
        }

        protected override SuitCaseTractModel2 Handle(Request request)
        {
            if (!(request.Tract is null))
            {
                return Convert(request.Tract);
            }

            if (!(request.EnterprisePropertyAccount is null))
            {
                return Convert(request.Case, request.User, request.EnterprisePropertyAccount);
            }

            return Convert(request.Case, request.User);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseTractModel2>
        {
            public Request(Case @case, User user)
            {
                Case = @case;
                User = user;
            }

            public Request(Case @case, User user, EnterprisePropertyAccount source)
            {
                Case = @case;
                User = user;
                EnterprisePropertyAccount = source;
            }

            public Request(Tract tract)
            {
                Tract = tract;
            }

            public Tract Tract { get; }
            public Case Case { get; }
            public User User { get; }
            public EnterprisePropertyAccount EnterprisePropertyAccount { get; }
        }
    }
}