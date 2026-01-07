using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using MvbaMapper;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using DateTimeExtensions = SuitSystem.Core.Extensions.DateTimeExtensions;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSuitCaseTractTaxRecord : RequestHandler<ConvertToSuitCaseTractTaxRecord.Request, TractTaxRecord>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSuitCaseTractTaxRecord(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private TractTaxRecord Convert(TaxRecordModel source)
        {
            var tractTaxRecord = source.MapTo<TractTaxRecord>();
            tractTaxRecord.BaseTax = source.BaseTax.GetValueOrDefault();
            if (source.BaseTaxType == BaseTaxType.Mois.Key)
            {
                tractTaxRecord.MaintenanceOperationsTax = source.BaseTax.GetValueOrDefault();
            }

            tractTaxRecord.DelinquencyDate = source.DelinquencyDate.GetValueOrDefault();
            tractTaxRecord.Subjurisdiction = _mediator.GetSubjurisdiction(source.SubjurisdictionId);
            tractTaxRecord.TractPropertyAccount = _mediator.TryGetTractPropertyAccount(source.PropertyAccountId) ?? new TractPropertyAccount();
            tractTaxRecord.PaidIndicator = PaidIndicatorType.No;
            tractTaxRecord.CancelIndicator = CancelIndicatorType.No;
            return tractTaxRecord;
        }

        private TractTaxRecord Convert(TaxRecord source, SubjurisdictionCache subjurisdictionCache)
        {
            var subjurisdiction = subjurisdictionCache.TryGet(source.SubjurisdictionKey);
            return _mediator.Send(new ConvertMessageTaxRecordToTractTaxRecord.Request(source, subjurisdiction)).Result;
        }

        private static TractTaxRecord Convert(TaxRecordAngularModel taxRecordModel, TractPropertyAccount propertyAccount, SubjurisdictionCache subjurisdictionCache)
        {
            var subjurisdiction = subjurisdictionCache.Get(taxRecordModel.SubjurisdictionId);
            var baseTaxType = (propertyAccount?.Jurisdiction.BaseTaxType).OrDefault();
            var tractTaxRecord = propertyAccount?.TractTaxRecords.FirstOrDefault(x => x.Subjurisdiction == subjurisdiction && x.TaxYear == taxRecordModel.TaxYear) ?? new TractTaxRecord
            {
                DelinquencyDate = DateTimeExtensions.GetDelinquencyDate(taxRecordModel.TaxYear, taxRecordModel.DelinquencyDate),
                Subjurisdiction = subjurisdiction,
                PaidIndicator = PaidIndicatorType.No,
                CancelIndicator = CancelIndicatorType.No,
                TaxYear = taxRecordModel.TaxYear
            };

            if (baseTaxType == BaseTaxType.Mois && tractTaxRecord.BaseTax != taxRecordModel.BaseTax)
            {
                tractTaxRecord.MaintenanceOperationsTax = taxRecordModel.BaseTax ?? 0m;
                tractTaxRecord.InterestSinkingTax = 0m;
            }

            tractTaxRecord.BaseTax = taxRecordModel.BaseTax ?? 0m;
            return tractTaxRecord;
        }

        protected override TractTaxRecord Handle(Request request)
        {
            if (!(request.TaxRecord is null))
            {
                return Convert(request.TaxRecord, request.SubjurisdictionCache);
            }

            if (!(request.TaxRecordModel is null))
            {
                return Convert(request.TaxRecordModel);
            }

            return Convert(request.TaxRecordModel2, request.TractPropertyAccount, request.SubjurisdictionCache);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TractTaxRecord>
        {
            public Request(TaxRecordAngularModel taxRecordModel2, TractPropertyAccount tractPropertyAccount, SubjurisdictionCache subjurisdictionCache)
            {
                TaxRecordModel2 = taxRecordModel2;
                TractPropertyAccount = tractPropertyAccount;
                SubjurisdictionCache = subjurisdictionCache;
            }

            public Request(TaxRecord taxRecord, SubjurisdictionCache subjurisdictionCache)
            {
                TaxRecord = taxRecord;
                SubjurisdictionCache = subjurisdictionCache;
            }

            public Request(TaxRecordModel taxRecordModel)
            {
                TaxRecordModel = taxRecordModel;
            }

            public TaxRecord TaxRecord { get; }
            public SubjurisdictionCache SubjurisdictionCache { get; }
            public TaxRecordModel TaxRecordModel { get; }
            public TaxRecordAngularModel TaxRecordModel2 { get; }
            public TractPropertyAccount TractPropertyAccount { get; }
        }
    }
}