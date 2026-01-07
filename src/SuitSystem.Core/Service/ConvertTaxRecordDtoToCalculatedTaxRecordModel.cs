using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class ConvertTaxRecordDtoToCalculatedTaxRecordModel : RequestHandler<ConvertTaxRecordDtoToCalculatedTaxRecordModel.Request, CalculatedTaxRecordModel>
    {
        private static CalculatedTaxRecordModel Convert(TaxRecordDto taxRecordDto, Subjurisdiction subjurisdiction, int displayOrder, string taxRecordKey, int taxRecordId, bool isEstimate, bool hasDueDate, DateTime dueDate)
        {
            var calculatedTractTaxRecordModel = new CalculatedTaxRecordModel();
            calculatedTractTaxRecordModel.BaseTax = taxRecordDto.BaseTax;
            calculatedTractTaxRecordModel.CancelIndicator = taxRecordDto.CancelIndicator.OrDefault().Key;
            calculatedTractTaxRecordModel.DelinquencyDate = taxRecordDto.DelinquencyDate;
            calculatedTractTaxRecordModel.DisplayDelinquencyDate = taxRecordDto.DisplayDelinquencyDate.DisplayAs_9_23_1976();
            calculatedTractTaxRecordModel.DisplayOrderNumber = displayOrder;
            calculatedTractTaxRecordModel.FeeDue = taxRecordDto.FeeDue;
            calculatedTractTaxRecordModel.FeeSource = taxRecordDto.FeeSource;
            calculatedTractTaxRecordModel.Id = taxRecordId;
            calculatedTractTaxRecordModel.InterestDue = taxRecordDto.InterestDue;
            calculatedTractTaxRecordModel.InterestSinkingTax = taxRecordDto.InterestSinkingTax;
            calculatedTractTaxRecordModel.IsEstimate = isEstimate;
            calculatedTractTaxRecordModel.Key = taxRecordKey;
            calculatedTractTaxRecordModel.MaintenanceOperationsTax = taxRecordDto.MaintenanceOperationsTax;
            calculatedTractTaxRecordModel.PaidIndicator = taxRecordDto.PaidIndicator.OrDefault().Key;
            calculatedTractTaxRecordModel.PenaltyDue = taxRecordDto.PenaltyDue;
            calculatedTractTaxRecordModel.RollbackIndicator = taxRecordDto.RollbackIndicator.OrDefault().Key;
            calculatedTractTaxRecordModel.SubjurisdictionId = subjurisdiction.Id;
            calculatedTractTaxRecordModel.SubjurisdictionName = subjurisdiction.ContractSortName;
            calculatedTractTaxRecordModel.Subjurisdiction = IoCUtility.GetInstance<IMediator>().ToSubjurisdictionModel(subjurisdiction);
            calculatedTractTaxRecordModel.TaxYear = taxRecordDto.TaxYear;
            calculatedTractTaxRecordModel.TotalDue = taxRecordDto.TotalDue;
            if (hasDueDate)
            {
                calculatedTractTaxRecordModel.DueDate = dueDate;
            }

            return calculatedTractTaxRecordModel;
        }

        public static CalculatedTaxRecordModel Convert(TaxRecordDto taxRecordDto, Subjurisdiction subjurisdiction, int displayOrder, string taxRecordKey, bool isEstimate, DateTime dueDate)
        {
            return Convert(taxRecordDto, subjurisdiction, displayOrder, taxRecordKey, 0, isEstimate, true, dueDate);
        }

        public static CalculatedTaxRecordModel Convert(TaxRecordDto taxRecordDto, Subjurisdiction subjurisdiction, int displayOrder, string taxRecordKey)
        {
            return Convert(taxRecordDto, subjurisdiction, displayOrder, taxRecordKey, 0, false, false, DateTime.MinValue);
        }

        protected override CalculatedTaxRecordModel Handle(Request request)
        {
            var model = Convert(request.TaxRecordDto, request.Subjurisdiction, request.DisplayOrder, request.TaxRecordKey, request.TaxRecordId, request.IsEstimate, request.HasDueDate, request.DueDate);
            return model;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CalculatedTaxRecordModel>
        {
            public Request(TaxRecordDto taxRecordDto, Subjurisdiction subjurisdiction, int displayOrder, string taxRecordKey)
            {
                TaxRecordDto = taxRecordDto;
                Subjurisdiction = subjurisdiction;
                DisplayOrder = displayOrder;
                TaxRecordKey = taxRecordKey;
            }

            public Request(TaxRecordDto taxRecordDto, Subjurisdiction subjurisdiction, int displayOrder, string taxRecordKey, bool isEstimate, DateTime dueDate)
            {
                TaxRecordDto = taxRecordDto;
                Subjurisdiction = subjurisdiction;
                DisplayOrder = displayOrder;
                TaxRecordKey = taxRecordKey;
                IsEstimate = isEstimate;
                DueDate = dueDate;
                HasDueDate = true;
            }

            public Request(TaxRecordDto taxRecordDto, Subjurisdiction subjurisdiction, int displayOrder, int taxRecordId)
            {
                TaxRecordDto = taxRecordDto;
                Subjurisdiction = subjurisdiction;
                DisplayOrder = displayOrder;
                TaxRecordId = taxRecordId;
            }

            public Request(TaxRecordDto taxRecordDto, Subjurisdiction subjurisdiction, int displayOrder, int taxRecordId, bool isEstimate, DateTime dueDate)
            {
                TaxRecordDto = taxRecordDto;
                Subjurisdiction = subjurisdiction;
                DisplayOrder = displayOrder;
                TaxRecordId = taxRecordId;
                IsEstimate = isEstimate;
                DueDate = dueDate;
                HasDueDate = true;
            }

            public bool HasDueDate { get; }
            public int DisplayOrder { get; }
            public Subjurisdiction Subjurisdiction { get; }
            public TaxRecordDto TaxRecordDto { get; }
            public int TaxRecordId { get; }
            public bool IsEstimate { get; }
            public DateTime DueDate { get; }
            public string TaxRecordKey { get; }
        }
    }
}