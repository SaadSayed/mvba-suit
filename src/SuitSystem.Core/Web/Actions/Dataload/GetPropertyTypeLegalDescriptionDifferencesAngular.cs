using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class GetPropertyTypeLegalDescriptionDifferencesAngular : RequestHandler<GetPropertyTypeLegalDescriptionDifferencesAngular.Request, DataloadPropertyTypeLegalDescriptionDifferencesModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetPropertyTypeLegalDescriptionDifferencesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DataloadPropertyTypeLegalDescriptionDifferencesModel GetChanges(string fileName, [CanBeNull] string propertyTypeCode)
        {
            var data = _mediator.Send(new VerifyDataload.Request(fileName, propertyTypeCode:propertyTypeCode)).Result;
            var dataForPropertyType = data.PropertyTypeSums?.SingleOrDefault(x => x.PropertyTypeCode == propertyTypeCode);

            var result = new DataloadPropertyTypeLegalDescriptionDifferencesModel
            {
                FileName = fileName,
                PropertyTypeCode = propertyTypeCode
            };

            if (!(dataForPropertyType is null))
            {
                var problemData = dataForPropertyType.TaxRecordsWhereLegalDescriptionChanged;
                foreach (var grp in problemData
                             .GroupBy(x => (x.Legal ?? "") + (x.ExistingLegal ?? ""))
                             .OrderBy(x => x.Key))
                {
                    var first = grp.First();
                    var dataloadLegalDescriptionDifferencesModel = new DataloadLegalDescriptionDifferencesModel
                    {
                        AccountNumbers = grp.Select(x => new DataloadAccountNumberEnterprisePropertyAccountIdModel(x.AccountNumber, x.EnterprisePropertyAccountId)).Distinct().OrderBy(x => x.AccountNumber).ToList(),
                        TaxYear = grp.Select(x => x.TaxYear).ToYearRange(),
                        LegalDescription = first.Legal,
                        ExistingLegalDescription = first.ExistingLegal
                    };
                    result.Changes.Add(dataloadLegalDescriptionDifferencesModel);
                }
            }

            return result;
        }

        protected override DataloadPropertyTypeLegalDescriptionDifferencesModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DataloadPropertyTypeLegalDescriptionDifferencesModel
                {
                    Alert = alert
                };
            }
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, request.FileName);
            if (!_mediator.FileExists(filePath))
            {
                return new DataloadPropertyTypeLegalDescriptionDifferencesModel
                {
                    Alert = Alert.Failure("File '" + request.FileName + "' not found.")
                };
            }
            return GetChanges(request.FileName, request.PropertyTypeCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadPropertyTypeLegalDescriptionDifferencesModel>
        {
            public Request(string fileName, string propertyTypeCode)
            {
                FileName = fileName;
                PropertyTypeCode = propertyTypeCode;
            }
            [TsNotNull, NotNull]
            public string FileName { get; }
            [TsNull, CanBeNull, ValidationType(typeof(PropertyAccountType))]
            public string PropertyTypeCode { get; }
        }
    }
}