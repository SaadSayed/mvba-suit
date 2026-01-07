using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class GetSubjurisdictionBaseTaxDifferencesAngular : RequestHandler<GetSubjurisdictionBaseTaxDifferencesAngular.Request, DataloadSubjurisdictionBaseTaxDifferencesModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSubjurisdictionBaseTaxDifferencesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DataloadSubjurisdictionBaseTaxDifferencesModel GetChanges(string fileName, [CanBeNull] string subjurisdictionCode, bool onlyIncreases)
        {
            var data = _mediator.Send(new VerifyDataload.Request(fileName, subjurisdictionCode:subjurisdictionCode)).Result;
            var dataForSubjurisdiction = data.SubjurisdictionSums?.SingleOrDefault(x => x.SubjurisdictionCode == subjurisdictionCode);

            var result = new DataloadSubjurisdictionBaseTaxDifferencesModel
            {
                FileName = fileName,
                SubjurisdictionCode = subjurisdictionCode
            };

            if (!(dataForSubjurisdiction is null))
            {
                var problemData = dataForSubjurisdiction.TaxRecordsWhereBaseTaxChanged;
                foreach (var group in problemData
                             .GroupBy(x => x.AccountNumber)
                             .OrderBy(x => x.Key))
                {
                    var first = group.First();
                    var dataloadBaseTaxDifferencesModel = new DataloadBaseTaxDifferencesModel
                    {
                        AccountNumber = first.AccountNumber ?? new EnterprisePropertyAccountId(first.EnterprisePropertyAccountId).AccountNumber,
                        SubjurisdictionCode = first.SubjurisdictionCode,
                        TaxYear = group.Select(x => x.TaxYear).Distinct().ToYearRange(),
                        BaseTaxDecimal = group.Sum(x => x.BaseTax),
                        ExistingBaseTaxDecimal = group.Sum(x => x.ExistingBaseTax),
                        EnterprisePropertyAccountId = first.EnterprisePropertyAccountId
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

        protected override DataloadSubjurisdictionBaseTaxDifferencesModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DataloadSubjurisdictionBaseTaxDifferencesModel
                {
                    Alert = alert
                };
            }
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, request.FileName);
            if (!_mediator.FileExists(filePath))
            {
                return new DataloadSubjurisdictionBaseTaxDifferencesModel
                {
                    Alert = Alert.Failure("File '" + request.FileName + "' not found.")
                };
            }
            return GetChanges(request.FileName, request.SubjurisdictionCode, request.OnlyIncreases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadSubjurisdictionBaseTaxDifferencesModel>
        {
            public Request(string fileName, string subjurisdictionCode, bool onlyIncreases)
            {
                FileName = fileName;
                SubjurisdictionCode = subjurisdictionCode;
                OnlyIncreases = onlyIncreases;
            }
            [TsNotNull, NotNull]
            public string FileName { get; }
            [TsNull, CanBeNull]  // file only contains code not key ValidationType(typeof(Subjurisdiction))
            public string SubjurisdictionCode { get; }
            public bool OnlyIncreases { get; }
        }
    }
}