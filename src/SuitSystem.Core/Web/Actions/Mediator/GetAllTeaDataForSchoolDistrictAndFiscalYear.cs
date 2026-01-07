using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetAllTeaDataForSchoolDistrictAndFiscalYear : RequestHandler<GetAllTeaDataForSchoolDistrictAndFiscalYear.Request, IReadOnlyList<TeaData>>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAllTeaDataForSchoolDistrictAndFiscalYear(
            IRepository repository)
        {
            _repository = repository;
        }

        private IReadOnlyList<TeaData> Get(int schoolDistrictId, int fiscalYear)
        {
            return _repository.GetAll<TeaData>(
                "select * from TeaData where SchoolDistrict_Id = :schoolDistrictId and year(FiscalYearEndingDate) = :fiscalYear order by FiscalYearEndingDate desc, Year desc",
                new KeyValuePair<string, object>("schoolDistrictId", schoolDistrictId),
                new KeyValuePair<string, object>("fiscalYear", fiscalYear));
        }

        protected override IReadOnlyList<TeaData> Handle(Request request)
        {
            return Get(request.SchoolDistrictId, request.FiscalYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IReadOnlyList<TeaData>>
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