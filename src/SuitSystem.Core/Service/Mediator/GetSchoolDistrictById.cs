using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetSchoolDistrictById : RequestHandler<GetSchoolDistrictById.Request, SchoolDistrict>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSchoolDistrictById(
            IRepository repository)
        {
            _repository = repository;
        }

        protected override SchoolDistrict Handle(Request request)
        {
            return _repository.Get<SchoolDistrict>(request.SchoolDistrictId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SchoolDistrict>
        {
            public Request(int schoolDistrictId)
            {
                SchoolDistrictId = schoolDistrictId;
            }

            public int SchoolDistrictId { get; }
        }
    }
}