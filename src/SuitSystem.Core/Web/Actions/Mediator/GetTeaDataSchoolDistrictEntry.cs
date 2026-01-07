using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Models;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetTeaDataSchoolDistrictEntry : RequestHandler<GetTeaDataSchoolDistrictEntry.Request, TeaDataSchoolDistrictEntry>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetTeaDataSchoolDistrictEntry(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private TeaDataSchoolDistrictEntry Get(int schoolDistrictId, int fiscalYear)
        {
            var schoolDistrict = _mediator.GetSchoolDistrict(schoolDistrictId);
            var entries = _mediator.Send(new GetAllTeaDataForSchoolDistrictAndFiscalYear.Request(schoolDistrictId, fiscalYear)).Result;
            var teaDataSchoolDistrictEntry = new TeaDataSchoolDistrictEntry
            {
                SchoolDistrict = schoolDistrict,
                Entries = entries,
                FiscalYearEndingDate = GetCollectionPeriodEnd(fiscalYear,
                    entries.Any()
                        ? entries
                        : GetFiscalYearsForSchoolDistrict(schoolDistrictId))
            };
            return teaDataSchoolDistrictEntry;
        }

        private static DateTime GetCollectionPeriodEnd(int fiscalYear, IEnumerable<ITeaDataFiscalYear> entries)
        {
            var closestEntry = entries
                .OrderBy(x => Math.Abs(x.FiscalYearEndingDate.Year - fiscalYear))
                .FirstOrDefault();
            if (!(closestEntry is null))
            {
                return new DateTime(fiscalYear, closestEntry.FiscalYearEndingDate.Month, closestEntry.FiscalYearEndingDate.Day);
            }

            return new DateTime(fiscalYear, 8, 31);
        }

        private IReadOnlyList<ITeaDataFiscalYear> GetFiscalYearsForSchoolDistrict(int schoolDistrictId)
        {
            return _repository.GetAll<TeaDataYear>(@"
select FiscalYearEndingDate
from TeaData where SchoolDistrict_Id = :schoolDistrictId
group by FiscalYearEndingDate ",
                new KeyValuePair<string, object>("schoolDistrictId", schoolDistrictId));
        }

        protected override TeaDataSchoolDistrictEntry Handle(Request request)
        {
            return Get(request.SchoolDistrictId, request.FiscalYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TeaDataSchoolDistrictEntry>
        {
            public Request(int schoolDistrictId, int fiscalYear)
            {
                SchoolDistrictId = schoolDistrictId;
                FiscalYear = fiscalYear;
            }

            public int SchoolDistrictId { get; }
            public int FiscalYear { get; }
        }
    }
}