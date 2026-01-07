using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class GetTaxYearBaseTaxDifferencesAngular : RequestHandler<GetTaxYearBaseTaxDifferencesAngular.Request, DataloadTaxYearBaseTaxDifferencesModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetTaxYearBaseTaxDifferencesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DataloadTaxYearBaseTaxDifferencesModel GetChanges(string fileName, [CanBeNull] string taxYear, bool onlyIncreases)
        {
            var data = _mediator.Send(new VerifyDataload.Request(fileName, taxYear)).Result;
            var dataForTaxYear = data.SumsByYear?.SingleOrDefault(x => x.TaxYear == taxYear);

            var result = new DataloadTaxYearBaseTaxDifferencesModel
            {
                FileName = fileName,
                TaxYear = taxYear
            };

            if (!(dataForTaxYear is null))
            {
                var problemData = dataForTaxYear.TaxRecordsWhereBaseTaxChanged;
                foreach (var entry in problemData
                             .OrderBy(x => x.AccountNumber)
                             .ThenBy(x => x.FileLineIds.Any() ? int.Parse(x.FileLineIds.First()) : 0))
                {
                    var dataloadBaseTaxDifferencesModel = new DataloadBaseTaxDifferencesModel
                    {
                        AccountNumber = entry.AccountNumber ?? new EnterprisePropertyAccountId(entry.EnterprisePropertyAccountId).AccountNumber,
                        SubjurisdictionCode = entry.SubjurisdictionCode,
                        BaseTaxDecimal = entry.BaseTax,
                        ExistingBaseTaxDecimal = entry.ExistingBaseTax,
                        EnterprisePropertyAccountId = entry.EnterprisePropertyAccountId
                    };
                    if (onlyIncreases && dataloadBaseTaxDifferencesModel.BaseTaxDecimal <= dataloadBaseTaxDifferencesModel.ExistingBaseTaxDecimal)
                    {
                        continue; // filter at the account level, not the tax record level
                    }

                    result.Changes.Add(dataloadBaseTaxDifferencesModel);
                }
            }

            return result;
        }

        protected override DataloadTaxYearBaseTaxDifferencesModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DataloadTaxYearBaseTaxDifferencesModel
                {
                    Alert = alert
                };
            }
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, request.FileName);
            if (!_mediator.FileExists(filePath))
            {
                return new DataloadTaxYearBaseTaxDifferencesModel
                {
                    Alert = Alert.Failure("File '" + request.FileName + "' not found.")
                };
            }
            return GetChanges(request.FileName, request.TaxYear, request.OnlyIncreases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadTaxYearBaseTaxDifferencesModel>
        {
            public Request(string fileName, string taxYear, bool onlyIncreases)
            {
                FileName = fileName;
                TaxYear = taxYear;
                OnlyIncreases = onlyIncreases;
            }
            [TsNotNull, NotNull]
            public string FileName { get; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string TaxYear { get; }
            public bool OnlyIncreases { get; }
        }
    }
}