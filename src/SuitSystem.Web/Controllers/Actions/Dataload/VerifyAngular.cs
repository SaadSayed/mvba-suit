using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Controllers.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class VerifyAngular : RequestHandler<VerifyAngular.Request, VerifyResultModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public VerifyAngular(IMediator mediator)
        {
            _mediator = mediator;
        }

        private VerifyResultModel Verify(string fileName)
        {
            var result = _mediator.Send(new Verify.Request(fileName)).Result;
            var model = new VerifyResultModel
            {
                Alert = result.Alert,
                AllowLoad = result.AllowLoad,
                ClassName = result.ClassName,
                DataloadFileDate = result.DataloadFileDate,
                DataloadFileName = result.DataloadFileName,
                FileName = result.FileName,
                JurisdictionContractSortName = result.JurisdictionContractSortName,
                JurisdictionId = result.JurisdictionId,
                MostRecentDataloadFileDate = result.MostRecentDataloadFileDate,
                MostRecentDataloadFileName = result.MostRecentDataloadFileName,
                PreVerifyErrorMessages = result.PreVerifyErrorMessages,
                PrimaryOrSecondary = result.PrimaryOrSecondary,
                PropertyTypeSums = result.PropertyTypeSums,
                SubjurisdictionSums = result.SubjurisdictionSums,
                SumsAndCounts = result.SumsAndCounts.Select(x => x.MapTo<DataloadSumsAndCountsModel>()).ToList(),
                SumsByYear = result.SumsByYear,
                TotalBaseTaxDecimal = result.TotalBaseTaxDecimal,
                TotalExistingBaseTaxDecimal = result.TotalExistingBaseTaxDecimal,
                TotalExistingInterestSinkingTaxDecimal = result.TotalExistingInterestSinkingTaxDecimal,
                TotalExistingMaintenanceOperationsTaxDecimal = result.TotalExistingMaintenanceOperationsTaxDecimal,
                TotalInterestSinkingTaxDecimal = result.TotalInterestSinkingTaxDecimal,
                TotalMaintenanceOperationsTaxDecimal = result.TotalMaintenanceOperationsTaxDecimal,
                Validation = result.Validation,
                YearsInFile = result.YearsInFile,
            };
            return model;
        }

        protected override VerifyResultModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new VerifyResultModel
                {
                    Alert = alert
                };
            }
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, request.Id);
            if (!_mediator.FileExists(filePath))
            {
                return new VerifyResultModel
                {
                    Alert = Alert.Failure("File '" + request.Id + "' not found.")
                };
            }

            return Verify(request.Id);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<VerifyResultModel>
        {
            public Request(string id)
            {
                Id = id;
            }

            [TsNotNull, NotNull]
            public string Id { get; }
        }
    }

    public class VerifyResultModel : IHaveAlert, IHaveValidation
    {
        public DateTime DataloadFileDate { get; set; }
        public string DataloadFileName { get; set; }
        public string FileName { get; set; }
        public string MostRecentDataloadFileName { get; set; }
        public List<DataloadPreVerifyResultItemModel> PreVerifyErrorMessages { get; set; }
        public List<DataloadPreVerifyPropertyTypeSumFlatModel> PropertyTypeSums { get; set; }
        public List<DataloadPreVerifySubjurisdictionSumFlatModel> SubjurisdictionSums { get; set; }
        public List<DataloadSumsAndCountsModel> SumsAndCounts { get; set; }
        public List<DataloadPreVerifyYearSumFlatModel> SumsByYear { get; set; }
        public string TotalBaseTax => TotalBaseTaxDecimal.FormatAsDollarValue();
        public decimal TotalBaseTaxDecimal { get; set; }
        public string TotalExistingBaseTax => TotalExistingBaseTaxDecimal.FormatAsDollarValue();
        public decimal TotalExistingBaseTaxDecimal { get; set; }
        public string TotalExistingInterestSinkingTax => TotalExistingInterestSinkingTaxDecimal.FormatAsDollarValue();
        public decimal TotalExistingInterestSinkingTaxDecimal { get; set; }
        public string TotalExistingMaintenanceOperationsTax => TotalExistingMaintenanceOperationsTaxDecimal.FormatAsDollarValue();
        public decimal TotalExistingMaintenanceOperationsTaxDecimal { get; set; }
        public string TotalInterestSinkingTax => TotalInterestSinkingTaxDecimal.FormatAsDollarValue();
        public decimal TotalInterestSinkingTaxDecimal { get; set; }
        public string TotalMaintenanceOperationsTax => TotalMaintenanceOperationsTaxDecimal.FormatAsDollarValue();
        public decimal TotalMaintenanceOperationsTaxDecimal { get; set; }
        public int JurisdictionId { get; set; }
        public string JurisdictionContractSortName { get; set; }
        public string MostRecentDataloadFileDate { get; set; }
        public SemanticDropDownListModel PrimaryOrSecondary { get; set; }
        public bool AllowLoad { get; set; }
        public string YearsInFile { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; }
        public string ClassName { get; set; }
    }
}