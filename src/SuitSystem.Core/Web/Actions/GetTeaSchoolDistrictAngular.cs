using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetTeaSchoolDistrictAngular : RequestHandler<GetTeaSchoolDistrictAngular.Request, TeaDataSchoolDistrictEntryModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetTeaSchoolDistrictAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private TeaDataSchoolDistrictEntryModel Edit(int schoolDistrictId, int fiscalYear)
        {
            var entry = _mediator.Send(new GetTeaDataSchoolDistrictEntry.Request(schoolDistrictId, fiscalYear)).Result;
            var currentYear = _mediator.CurrentDateTime().Year;

            var model = new TeaDataSchoolDistrictEntryModel
            {
                FiscalDate = entry.FiscalYearEndingDate,
                FiscalYears = Enumerable.Range(0, 10).OrderByDescending(x => x).Select(x => fiscalYear - x).ToList(),
                TaxYears = Enumerable.Range(1, 10).OrderByDescending(x => x).Select(x => fiscalYear - x).ToList(),
                BeginningBalances = Enumerable.Range(2, 9).OrderByDescending(x => x)
                    .Select(x =>
                    {
                        var year = fiscalYear - x;
                        return new TeaEntryModel(entry.GetBeginningBalanceFor(year), year);
                    })
                    .ToList(),
                TotalBeginningBalance = entry.GetTotalBeginningBalance(),
                CurrentLevy = entry.GetCurrentLevyFor(fiscalYear - 1),
                TotalLevy = entry.GetTotalLevy(),
                MaintenanceCollections = Enumerable.Range(1, 10).OrderByDescending(x => x)
                    .Select(x =>
                    {
                        var year = fiscalYear - x;
                        return new TeaEntryModel(entry.GetMaintenanceCollectionFor(year), year);
                    })
                    .ToList(),
                TotalMaintenanceCollection = entry.GetTotalMaintenanceCollection(),
                DebtServiceCollections = Enumerable.Range(1, 10).OrderByDescending(x => x)
                    .Select(x =>
                    {
                        var year = fiscalYear - x;
                        return new TeaEntryModel(entry.GetDebtServiceCollectionFor(year), year);
                    })
                    .ToList(),
                TotalDebtServiceCollection = entry.GetTotalDebtServiceCollection(),
                Adjustments = Enumerable.Range(1, 10).OrderByDescending(x => x)
                    .Select(x =>
                    {
                        var year = fiscalYear - x;
                        return new TeaEntryModel(entry.GetAdjustmentFor(year), year);
                    })
                    .ToList(),
                TotalAdjustment = entry.GetTotalAdjustment(),
                EndingBalances = Enumerable.Range(1, 10).OrderByDescending(x => x)
                    .Select(x =>
                    {
                        var year = fiscalYear - x;
                        return new TeaEntryModel(entry.GetEndingBalanceFor(year), year);
                    })
                    .ToList(),
                TotalEndingBalance = entry.GetTotalEndingBalance(),
                SchoolDistrict = new KeyValue(entry.SchoolDistrict.Id, $"{entry.SchoolDistrict.Name} ({entry.SchoolDistrict.Number})"),
                Comments = entry.SchoolDistrict.Comments ?? "",
                Year = fiscalYear,
                HasNextYear = fiscalYear < currentYear
            };
            var schoolDistricts = entry.SchoolDistrict.County.SchoolDistricts;
            var schoolDistrictBeforeThisOne = schoolDistricts
                .TakeWhile(x => x.Id != entry.SchoolDistrict.Id)
                .LastOrDefault();
            if (!(schoolDistrictBeforeThisOne is null))
            {
                model.HasPreviousSchoolDistrict = true;
                model.PreviousSchoolDistrict = new KeyValue(schoolDistrictBeforeThisOne.Id, schoolDistrictBeforeThisOne.Name);
            }

            model.PreviousYear = fiscalYear - 1;

            var schoolDistrictAfterThisOne = schoolDistricts
                .SkipWhile(x => x.Id != entry.SchoolDistrict.Id)
                .Skip(1)
                .FirstOrDefault();
            if (!(schoolDistrictAfterThisOne is null))
            {
                model.HasNextSchoolDistrict = true;
                model.NextSchoolDistrict = new KeyValue(schoolDistrictAfterThisOne.Id, schoolDistrictAfterThisOne.Name);
            }

            model.HasNextYear = fiscalYear < _mediator.CurrentDateTime().Year;
            model.NextYear = fiscalYear + 1;

            return model;
        }

        protected override TeaDataSchoolDistrictEntryModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new TeaDataSchoolDistrictEntryModel
                {
                    Alert = alert
                };
            }

            var schoolDistrict = _mediator.GetSchoolDistrict(request.SchoolDistrictId); // checked

            var fiscalYear = request.FiscalYear.GetYear(); // checked
            return Edit(schoolDistrict.Id, fiscalYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TeaDataSchoolDistrictEntryModel>
        {
            public Request([NotNull] string schoolDistrictId, [NotNull] string fiscalYear)
            {
                SchoolDistrictId = schoolDistrictId;
                FiscalYear = fiscalYear;
            }

            [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
            public string FiscalYear { get; }

            [TsNotNull, NotNull, ValidationType(typeof(SchoolDistrict))]
            public string SchoolDistrictId { get; }
        }
    }
}