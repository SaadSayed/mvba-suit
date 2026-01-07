using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class GetTaxYearLegalDescriptionDifferencesAngular : RequestHandler<GetTaxYearLegalDescriptionDifferencesAngular.Request, DataloadTaxYearLegalDescriptionDifferencesModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetTaxYearLegalDescriptionDifferencesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DataloadTaxYearLegalDescriptionDifferencesModel GetChanges(string fileName, [CanBeNull] string taxYear)
        {
            var data = _mediator.Send(new VerifyDataload.Request(fileName, taxYear)).Result;
            var dataForTaxYear = data.SumsByYear?.SingleOrDefault(x => x.TaxYear == taxYear);

            var result = new DataloadTaxYearLegalDescriptionDifferencesModel
            {
                FileName = fileName,
                TaxYear = taxYear
            };

            if (!(dataForTaxYear is null))
            {
                var problemData = dataForTaxYear.TaxRecordsWhereLegalDescriptionChanged;
                foreach (var grp in problemData
                             .GroupBy(x => (x.Legal ?? "") + (x.ExistingLegal ?? ""))
                             .OrderBy(x => x.Key))
                {
                    var first = grp.First();
                    var dataloadLegalDescriptionDifferencesModel = new DataloadLegalDescriptionDifferencesModel
                    {
                        AccountNumbers = grp.Select(x => new DataloadAccountNumberEnterprisePropertyAccountIdModel(x.AccountNumber, x.EnterprisePropertyAccountId)).Distinct().OrderBy(x => x.AccountNumber).ToList(),
                        SubjurisdictionCode = string.Join(", ", grp.Select(x => x.SubjurisdictionCode).Distinct().OrderBy(x => x)),
                        LegalDescription = first.Legal?.Replace("|", "\n"),
                        ExistingLegalDescription = first.ExistingLegal?.Replace("|", "\n")
                    };
                    result.Changes.Add(dataloadLegalDescriptionDifferencesModel);
                }
            }

            return result;
        }

        protected override DataloadTaxYearLegalDescriptionDifferencesModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DataloadTaxYearLegalDescriptionDifferencesModel
                {
                    Alert = alert
                };
            }
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, request.FileName);
            if (!_mediator.FileExists(filePath))
            {
                return new DataloadTaxYearLegalDescriptionDifferencesModel
                {
                    Alert = Alert.Failure("File '" + request.FileName + "' not found.")
                };
            }
            return GetChanges(request.FileName, request.TaxYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadTaxYearLegalDescriptionDifferencesModel>
        {
            public Request(string fileName, string taxYear)
            {
                FileName = fileName;
                TaxYear = taxYear;
            }
            [TsNotNull, NotNull]
            public string FileName { get; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string TaxYear { get; }
        }
    }
}