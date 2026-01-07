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
    public sealed class ReVerifyAngular : RequestHandler<ReVerifyAngular.Request, PreVerifyModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public ReVerifyAngular(IMediator mediator)
        {
            _mediator = mediator;
        }

        public static PreVerifyModel ConvertToPreVerifyModel(DataloadPreVerifyModel result)
        {
            var model = new PreVerifyModel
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
                PropertyTypeSums = result.PropertyTypeSums is null ? new List<DataloadPreVerifyPropertyTypeSumModel>() : result.PropertyTypeSums.Select(x => x.MapTo<DataloadPreVerifyPropertyTypeSumModel>()).ToList(),
                SubjurisdictionSums = result.SubjurisdictionSums is null ? new List<DataloadPreVerifySubjurisdictionSumModel>() : result.SubjurisdictionSums.Select(x => x.MapTo<DataloadPreVerifySubjurisdictionSumModel>()).ToList(),
                SumsAndCounts = result.SumsAndCounts is null ? new List<DataloadSumsAndCountsModel>() : result.SumsAndCounts.Select(x => x.MapTo<DataloadSumsAndCountsModel>()).ToList(),
                SumsByYear = result.SumsByYear is null ? new List<DataloadPreVerifyYearSumModel>() : result.SumsByYear.Select(x => x.MapTo<DataloadPreVerifyYearSumModel>()).ToList(),
                TotalBaseTaxDecimal = result.TotalBaseTaxDecimal,
                TotalExistingBaseTaxDecimal = result.TotalExistingBaseTaxDecimal,
                TotalExistingInterestSinkingTaxDecimal = result.TotalExistingInterestSinkingTaxDecimal,
                TotalExistingMaintenanceOperationsTaxDecimal = result.TotalExistingMaintenanceOperationsTaxDecimal,
                TotalInterestSinkingTaxDecimal = result.TotalInterestSinkingTaxDecimal,
                TotalMaintenanceOperationsTaxDecimal = result.TotalMaintenanceOperationsTaxDecimal,
                Validation = result.Validation,
                YearsInFile = result.YearsInFile
            };
            return model;
        }

        private PreVerifyModel ReVerify(string fileName)
        {
            var result = _mediator.Send(new ReVerify.Request(fileName)).Result;

            var model = ConvertToPreVerifyModel(result);
            return model;
        }

        protected override PreVerifyModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new PreVerifyModel
                {
                    Alert = alert
                };
            }

            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, request.Id);
            if (!_mediator.FileExists(filePath))
            {
                return new PreVerifyModel
                {
                    Alert = Alert.Failure("File '" + request.Id + "' not found.")
                };
            }

            return ReVerify(request.Id);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<PreVerifyModel>
        {
            public Request(string id)
            {
                Id = id;
            }

            [TsNotNull, NotNull]
            public string Id { get; }
        }
    }

    public class PreVerifyModel : IHaveAlert, IHaveValidation
    {
        public DateTime DataloadFileDate { get; set; }
        public string DataloadFileName { get; set; }
        public string FileName { get; set; }
        public string MostRecentDataloadFileName { get; set; }
        public List<DataloadPreVerifyResultItemModel> PreVerifyErrorMessages { get; set; }
        public List<DataloadPreVerifyPropertyTypeSumModel> PropertyTypeSums { get; set; }
        public List<DataloadPreVerifySubjurisdictionSumModel> SubjurisdictionSums { get; set; }
        public List<DataloadSumsAndCountsModel> SumsAndCounts { get; set; }
        public List<DataloadPreVerifyYearSumModel> SumsByYear { get; set; }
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

    public class DataloadPreVerifyPropertyTypeSumModel
    {
        public int NumBaseTaxesThatIncreased { get; set; }

        public int NumBaseTaxesThatChanged { get; set; }
        public int NumLegalDescriptionsThatChanged { get; set; }
        public int NumOwnersThatChanged { get; set; }

        public string PropertyTypeCode { get; set; }
        public string PropertyTypeDescription { get; set; }
        public decimal TotalBaseTaxDecimal { get; set; }
        public decimal TotalExistingBaseTaxDecimal { get; set; }
        public decimal TotalExistingInterestSinkingTaxDecimal { get; set; }
        public decimal TotalExistingMaintenanceOperationsTaxDecimal { get; set; }
        public decimal TotalInterestSinkingTaxDecimal { get; set; }
        public int TotalLegalDescriptions { get; set; }
        public decimal TotalMaintenanceOperationsTaxDecimal { get; set; }
        public int TotalOwners { get; set; }
        public int TotalTaxRecords { get; set; }
    }

    public class DataloadPreVerifySubjurisdictionSumModel
    {
        public int NumBaseTaxesThatIncreased { get; set; }
        public int NumBaseTaxesThatChanged { get; set; }
        public int NumLegalDescriptionsThatChanged { get; set; }
        public int NumOwnersThatChanged { get; set; }

        public string SubjurisdictionCode { get; set; }
        public string SubjurisdictionName { get; set; }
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
        public int TotalLegalDescriptions { get; set; }
        public string TotalMaintenanceOperationsTax => TotalMaintenanceOperationsTaxDecimal.FormatAsDollarValue();
        public decimal TotalMaintenanceOperationsTaxDecimal { get; set; }
        public int TotalOwners { get; set; }
        public int TotalTaxRecords { get; set; }
    }

    public class DataloadSumsAndCountsModel
    {
        public string TaxYearRange { get; set; }

        public string Label { get; set; }
        public int NumAccounts { get; set; }
        public int NumBankruptcies { get; set; }
        public int NumNewAccounts { get; set; }

        public int NumOwners { get; set; }
        public int NumSuits { get; set; }
        public int NumTaxRecords { get; set; }
        public string TotalBaseTax => TotalBaseTaxDecimal.FormatAsDollarValue();
        public decimal TotalBaseTaxDecimal { get; set; }
        public string TotalInterestSinkingTax => TotalInterestSinkingTaxDecimal.FormatAsDollarValue();
        public decimal TotalInterestSinkingTaxDecimal { get; set; }
        public string TotalMaintenanceOperationsTax => TotalMaintenanceOperationsTaxDecimal.FormatAsDollarValue();
        public decimal TotalMaintenanceOperationsTaxDecimal { get; set; }
    }

    public class DataloadPreVerifyYearSumModel
    {
        public int NumBaseTaxesThatIncreased { get; set; }

        public int NumBaseTaxesThatChanged { get; set; }
        public int NumLegalDescriptionsThatChanged { get; set; }
        public int NumOwnersThatChanged { get; set; }

        public string TaxYear { get; set; }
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
        public int TotalLegalDescriptions { get; set; }
        public string TotalMaintenanceOperationsTax => TotalMaintenanceOperationsTaxDecimal.FormatAsDollarValue();
        public decimal TotalMaintenanceOperationsTaxDecimal { get; set; }
        public int TotalOwners { get; set; }
        public int TotalTaxRecords { get; set; }
    }
}