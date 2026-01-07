using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSuitCaseListing : RequestHandler<ConvertToSuitCaseListing.Request, SuitCaseListing>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSuitCaseListing(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SuitCaseListing Get(RavenSuitCase @case, bool includeAccountNumbers, SubjurisdictionCache subjurisdictionCache, UserCache userCache)
        {
            var suitType = SuitType.GetFor(@case.SuitType);
            // ReSharper disable UseObjectOrCollectionInitializer
#pragma warning disable IDE0017
            var caseListing = new SuitCaseListing();
            caseListing.Id = @case.CaseId;
            caseListing.SuitType = suitType.DisplayDescription;
            caseListing.CauseNumber = @case.CauseNumber;
            caseListing.CauseListControlNumber = @case.CauseListControlNumber;
            caseListing.ControlNumber = @case.ControlNumber;
            caseListing.DefendantStyling = @case.DefendantStyling;
            caseListing.PlaintiffStyling = @case.PlaintiffStyling;
            caseListing.CreateDate = @case.CreateDate.ConvertToLocalDateTimeIfTimeZoneIsUTC().DisplayAs_9_23_1976();
            caseListing.DateFiled = @case.DateFiled.TryConvertToLocalDateTimeIfTimeZoneIsUTC().DisplayAs_9_23_1976();
            caseListing.JudgmentDate = @case.JudgmentDate.TryConvertToLocalDateTimeIfTimeZoneIsUTC().DisplayAs_9_23_1976();
            caseListing.CaseStatus = _mediator.Send(new GetCaseStatus.Request(@case)).Result;
            caseListing.BankruptcyNumber = @case.LinkedBankruptcyCaseNumbers.Join(", ");
            caseListing.CaseAlert = _mediator.Send(new FormatCaseAlert.Request(@case, userCache)).Result;
            caseListing.AmountsDue = new List<LabelValueAngularModel>();
#pragma warning restore IDE0017
            // ReSharper restore UseObjectOrCollectionInitializer
            if (includeAccountNumbers)
            {
                caseListing.AccountNumbers = @case.GetActiveTracts().Select(x => x.AccountNumber).OrderBy(x => x).Join(", ");
            }

            caseListing.AmountsDue.Add(GetAmountsDue(@case, subjurisdictionCache));
            if (@case.JudgmentDate.HasValue)
            {
                var judgmentAmountsDue = GetJudgmentAmountsDue(@case);
                if (!(judgmentAmountsDue is null))
                {
                    caseListing.AmountsDue.Add(judgmentAmountsDue);
                }
            }

            caseListing.AmountsDue.Add(GetCaseDataloadAmountsDue(@case));
            return caseListing;
        }

        [NotNull]
        private LabelValueAngularModel GetCaseDataloadAmountsDue(RavenSuitCase @case)
        {
            var tractPropertyAccounts = @case
                .GetActiveTracts()
                .SelectMany(x => x.PropertyAccounts)
                .Where(x => !x.Inactive)
                .ToList();

            var usableEnterprisePropertyAccountIds = tractPropertyAccounts.Select(x => x.EnterprisePropertyAccountId).Where(x => !string.IsNullOrEmpty(x)).ToList();

            var infos = !usableEnterprisePropertyAccountIds.Any()
                ? new List<DataloadAmountsAndYearsDue>()
                : usableEnterprisePropertyAccountIds.Select(x => _mediator.Send(new GetDataloadAmountsAndYearsDueForEnterprisePropertyAccount.Request(x)).Result).ToList();

            var result = new LabelValueAngularModel
            {
                Label = "Dataload:",
                BaseTax = infos.Sum(x => x.BaseTax).FormatAsDollarValue(),
                TotalDue = infos.Sum(x => x.TotalDue).FormatAsDollarValue(),
                YearsDue = infos.SelectMany(x => x.YearsDue).ToList().GroupNumbersAsText(),
                IsAmountDue = true
            };
            return result;
        }

        [CanBeNull]
        private static LabelValueAngularModel GetJudgmentAmountsDue(RavenSuitCase @case)
        {
            var judgmentTaxRecords = @case
                .GetActiveTracts()
                .SelectMany(x => x.PropertyAccounts)
                .Where(x => !x.Inactive)
                .SelectMany(x => x.JudgmentTaxRecords)
                .ToList();
            if (!judgmentTaxRecords.Any())
            {
                return null;
            }

            var baseTax = judgmentTaxRecords.Sum(y => y.BaseTax);
            var totalDue = judgmentTaxRecords.Sum(y => y.TotalDue);
            var result = new LabelValueAngularModel
            {
                Label = "Judgment:",
                BaseTax = baseTax.FormatAsDollarValue(),
                TotalDue = totalDue.FormatAsDollarValue(),
                YearsDue = judgmentTaxRecords.Select(x => x.TaxYear).ToArray().GroupNumbersAsText(),
                IsAmountDue = true
            };
            return result;
        }

        [NotNull]
        private LabelValueAngularModel GetAmountsDue(RavenSuitCase @case, SubjurisdictionCache subjurisdictionCache)
        {
            var tractTaxRecords = @case.GetActiveTracts()
                .SelectMany(x => x.PropertyAccounts)
                .SelectMany(x => x.TaxRecords)
                .ToList();
            var baseTax = tractTaxRecords.Sum(x => x.BaseTax);
            var totalDue = _mediator.Send(new CalculateCurrentTotalDue.Request(@case, subjurisdictionCache)).Result;
            var result = new LabelValueAngularModel
            {
                Label = "Case:",
                BaseTax = baseTax.FormatAsDollarValue(),
                TotalDue = totalDue.FormatAsDollarValue(),
                YearsDue = tractTaxRecords.Select(x => x.TaxYear).ToArray().GroupNumbersAsText(),
                IsAmountDue = true
            };
            return result;
        }

        protected override SuitCaseListing Handle(Request request)
        {
            var suitCaseListing = Get(request.Case, request.IncludeAccountNumbers, request.SubjurisdictionCache, request.UserCache);
            if (request.DisplayOrderNumber.HasValue)
            {
                suitCaseListing.DisplayOrderNumber = request.DisplayOrderNumber.Value;
            }

            return suitCaseListing;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseListing>
        {
            public Request(RavenSuitCase @case, bool includeAccountNumbers, SubjurisdictionCache subjurisdictionCache, UserCache userCache, int? displayOrderNumber = null)
            {
                Case = @case;
                IncludeAccountNumbers = includeAccountNumbers;
                SubjurisdictionCache = subjurisdictionCache;
                DisplayOrderNumber = displayOrderNumber;
                UserCache = userCache;
            }

            public RavenSuitCase Case { get; }
            public bool IncludeAccountNumbers { get; }
            public SubjurisdictionCache SubjurisdictionCache { get; }
            public int? DisplayOrderNumber { get; }
            public UserCache UserCache { get; }
        }
    }
}