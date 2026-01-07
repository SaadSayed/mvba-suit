using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class GetPropertyTypeBaseTaxDifferencesAngular : RequestHandler<GetPropertyTypeBaseTaxDifferencesAngular.Request, DataloadPropertyTypeBaseTaxDifferencesModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetPropertyTypeBaseTaxDifferencesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DataloadPropertyTypeBaseTaxDifferencesModel GetChanges(string fileName, [CanBeNull] string propertyTypeCode, bool onlyIncreases)
        {
            var data = _mediator.Send(new VerifyDataload.Request(fileName)).Result;
            var dataForPropertyType = data.PropertyTypeSums?.SingleOrDefault(x => x.PropertyTypeCode == propertyTypeCode);

            var result = new DataloadPropertyTypeBaseTaxDifferencesModel
            {
                FileName = fileName,
                PropertyTypeCode = propertyTypeCode
            };

            if (!(dataForPropertyType is null))
            {
                result.PropertyTypeDescription = dataForPropertyType.PropertyTypeDescription;
                var problemData = dataForPropertyType.TaxRecordsWhereBaseTaxChanged;
                foreach (var entry in problemData
                             .OrderBy(x => x.AccountNumber)
                             .ThenBy(x => x.FileLineIds.Any() ? int.Parse(x.FileLineIds.First()) : 0))
                {
                    var dataloadBaseTaxDifferencesModel = new DataloadBaseTaxDifferencesModel
                    {
                        AccountNumber = entry.AccountNumber ?? new EnterprisePropertyAccountId(entry.EnterprisePropertyAccountId).AccountNumber,
                        SubjurisdictionCode = entry.SubjurisdictionCode,
                        TaxYear = entry.TaxYear,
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

            result.Alert = Alert.Success("");

            return result;
        }

        protected override DataloadPropertyTypeBaseTaxDifferencesModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DataloadPropertyTypeBaseTaxDifferencesModel
                {
                    Alert = alert
                };
            }
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, request.FileName);
            if (!_mediator.FileExists(filePath))
            {
                return new DataloadPropertyTypeBaseTaxDifferencesModel
                {
                    Alert = Alert.Failure("File '" + request.FileName + "' not found.")
                };
            }

            return GetChanges(request.FileName, request.PropertyTypeCode, request.OnlyIncreases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadPropertyTypeBaseTaxDifferencesModel>
        {
            public Request(string fileName, string propertyTypeCode, bool onlyIncreases)
            {
                FileName = fileName;
                PropertyTypeCode = propertyTypeCode;
                OnlyIncreases = onlyIncreases;
            }

            [TsNotNull, NotNull]
            public string FileName { get; }
            [TsNull, CanBeNull, ValidationType(typeof(PropertyAccountType))]
            public string PropertyTypeCode { get; }
            public bool OnlyIncreases { get; }
        }
    }
}