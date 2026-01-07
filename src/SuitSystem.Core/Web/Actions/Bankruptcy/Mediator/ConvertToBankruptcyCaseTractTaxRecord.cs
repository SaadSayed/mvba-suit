using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using DateTimeExtensions = SuitSystem.Core.Extensions.DateTimeExtensions;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyCaseTractTaxRecord : RequestHandler<ConvertToBankruptcyCaseTractTaxRecord.Request, BankruptcyTaxRecord>
    {
        public static BankruptcyTaxRecord Convert(int requestSubjurisdictionId, int requestTaxYear, decimal? requestBaseTax, DateTime? requestDelinquencyDate, bool requestIsEstimate, BankruptcyPropertyAccount propertyAccount, SubjurisdictionCache subjurisdictionCache)
        {
            var subjurisdiction = subjurisdictionCache.Get(requestSubjurisdictionId);
            return ConvertInternal(subjurisdiction, requestTaxYear, requestBaseTax, requestDelinquencyDate, requestIsEstimate, propertyAccount);
        }

        private static BankruptcyTaxRecord ConvertInternal(Subjurisdiction subjurisdiction, int requestTaxYear, decimal? requestBaseTax, DateTime? requestDelinquencyDate, bool requestIsEstimate, BankruptcyPropertyAccount propertyAccount)
        {
            var baseTaxType = propertyAccount.Jurisdiction.BaseTaxType.OrDefault();
            var bankruptcyTaxRecord = propertyAccount.BankruptcyTaxRecords.FirstOrDefault(x => x.Subjurisdiction == subjurisdiction && x.TaxYear == requestTaxYear);
            if (bankruptcyTaxRecord is null)
            {
                bankruptcyTaxRecord = new BankruptcyTaxRecord
                {
                    DelinquencyDate = DateTimeExtensions.GetDelinquencyDate(requestTaxYear, requestDelinquencyDate),
                    Subjurisdiction = subjurisdiction,
                    PaidIndicator = PaidIndicatorType.No,
                    CancelIndicator = CancelIndicatorType.No,
                    TaxYear = requestTaxYear
                };
                propertyAccount.BankruptcyTaxRecords.Add(bankruptcyTaxRecord);
            }

            if (baseTaxType == BaseTaxType.Mois && bankruptcyTaxRecord.BaseTax != requestBaseTax)
            {
                bankruptcyTaxRecord.MaintenanceOperationsTax = requestBaseTax ?? 0m;
                bankruptcyTaxRecord.InterestSinkingTax = 0m;
            }

            bankruptcyTaxRecord.BaseTax = requestBaseTax ?? 0m;
            bankruptcyTaxRecord.IsEstimate = requestIsEstimate;
            return bankruptcyTaxRecord;
        }

        protected override BankruptcyTaxRecord Handle(Request request)
        {
            if (!string.IsNullOrEmpty(request.SubjurisdictionKey))
            {
                var subjurisdiction = request.SubjurisdictionCache.Get(request.SubjurisdictionKey);
                return ConvertInternal(subjurisdiction, request.TaxYear, request.BaseTax, request.DelinquencyDate, request.IsEstimate, request.PropertyAccount);
            }

            if (request.SubjurisdictionId.HasValue)
            {
                var subjurisdiction = request.SubjurisdictionCache.Get(request.SubjurisdictionId.Value); // checked
                return ConvertInternal(subjurisdiction, request.TaxYear, request.BaseTax, request.DelinquencyDate, request.IsEstimate, request.PropertyAccount);
            }

            // will throw
            return Convert(0, request.TaxYear, request.BaseTax, request.DelinquencyDate, request.IsEstimate, request.PropertyAccount, request.SubjurisdictionCache);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyTaxRecord>
        {
            public Request([NotNull] TaxRecordAngularModel taxRecordModel, [NotNull] BankruptcyPropertyAccount propertyAccount, SubjurisdictionCache subjurisdictionCache)
            {
                PropertyAccount = propertyAccount;
                SubjurisdictionCache = subjurisdictionCache;
                SubjurisdictionId = taxRecordModel.SubjurisdictionId;
                TaxYear = taxRecordModel.TaxYear;
                BaseTax = taxRecordModel.BaseTax;
                DelinquencyDate = taxRecordModel.DelinquencyDate;
                IsEstimate = taxRecordModel.IsEstimate;
            }
            public Request([NotNull] RequestAddTaxRecordModel addTaxRecordModel, [NotNull] BankruptcyPropertyAccount propertyAccount, SubjurisdictionCache subjurisdictionCache)
            {
                PropertyAccount = propertyAccount;
                SubjurisdictionCache = subjurisdictionCache;
                SubjurisdictionKey = addTaxRecordModel.SubjurisdictionKey; // checked
                TaxYear = addTaxRecordModel.TaxYear.GetYear(); // checked
                BaseTax = addTaxRecordModel.BaseTax.GetDollarAmount(); // checked
                DelinquencyDate = addTaxRecordModel.DelinquencyDate.TryGetDate(); // checked
                IsEstimate = addTaxRecordModel.IsEstimate;
            }


            [NotNull]
            public BankruptcyPropertyAccount PropertyAccount { get; }
            public SubjurisdictionCache SubjurisdictionCache { get; }
            public int? SubjurisdictionId { get; }
            [CanBeNull]
            public string SubjurisdictionKey { get; }
            public int TaxYear { get; }
            public decimal? BaseTax { get; }
            public DateTime? DelinquencyDate { get; }
            public bool IsEstimate { get; }
        }
    }
}