using System;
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
    public sealed class GetTaxYearOwnerDifferencesAngular : RequestHandler<GetTaxYearOwnerDifferencesAngular.Request, DataloadTaxYearOwnerDifferencesModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetTaxYearOwnerDifferencesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DataloadTaxYearOwnerDifferencesModel GetChanges(string fileName, [CanBeNull] string taxYear)
        {
            var data = _mediator.Send(new VerifyDataload.Request(fileName, taxYear)).Result;
            var dataForTaxYear = data.SumsByYear?.SingleOrDefault(x => x.TaxYear == taxYear);

            var result = new DataloadTaxYearOwnerDifferencesModel
            {
                FileName = fileName,
                TaxYear = taxYear
            };

            if (!(dataForTaxYear is null))
            {
                var problemData = dataForTaxYear.TaxRecordsWhereOwnerChanged;
                foreach (var grp in problemData
                             .GroupBy(x => (x.Owner ?? "") + (x.ExistingOwner ?? ""))
                             .OrderBy(x => x.Key))
                {
                    var first = grp.First();
                    var dataloadOwnerDifferencesModel = new DataloadOwnerDifferencesModel
                    {
                        AccountNumbers = grp.Select(x => new DataloadAccountNumberEnterprisePropertyAccountIdModel(x.AccountNumber, x.EnterprisePropertyAccountId)).Distinct().OrderBy(x => x.AccountNumber).ToList(),
                        SubjurisdictionCode = string.Join(", ", grp.Select(x => x.SubjurisdictionCode).Distinct().OrderBy(x => x)),
                        Owner = first.Owner.FormatAddress(),
                        ExistingOwner = first.ExistingOwner.FormatAddress()
                    };
                    dataloadOwnerDifferencesModel.CaseOnly = dataloadOwnerDifferencesModel.Owner.Replace(" ", "").Replace(",", "").Equals(dataloadOwnerDifferencesModel.ExistingOwner.Replace(" ", "").Replace(",", ""), StringComparison.CurrentCultureIgnoreCase);
                    result.Changes.Add(dataloadOwnerDifferencesModel);
                }
            }

            return result;
        }

        protected override DataloadTaxYearOwnerDifferencesModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DataloadTaxYearOwnerDifferencesModel
                {
                    Alert = alert
                };
            }
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, request.FileName);
            if (!_mediator.FileExists(filePath))
            {
                return new DataloadTaxYearOwnerDifferencesModel
                {
                    Alert = Alert.Failure("File '" + request.FileName + "' not found.")
                };
            }
            return GetChanges(request.FileName, request.TaxYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadTaxYearOwnerDifferencesModel>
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