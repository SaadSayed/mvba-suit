using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetAllMyWorkingSets : RequestHandler<GetAllMyWorkingSets.Request, IEnumerable<MyWorkingSetModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAllMyWorkingSets(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private IEnumerable<MyWorkingSetModel> GetAll(Case @case = null)
        {
            var myWorkingSets = _mediator.GetWorkingSetsForUserOrderedByDisplayOrderNumber().ToList();

            if (!(@case is null))
            {
                if (myWorkingSets.Any(x => x.WorkingSetType == WorkingSetType.Normal))
                {
                    var caseSetCases = _repository.GetAll(new GetCaseSetCasesByCaseQuery(@case));
                    myWorkingSets.Where(x => caseSetCases.Any(y => y.CaseSet.Id == x.ReferenceId)).ForEach(x => x.IsCaseInWorkingSet = true);
                }

                if (myWorkingSets.Any(x => x.WorkingSetType == WorkingSetType.Sale))
                {
                    var saleCases = _repository.GetAll(new GetSaleCasesByCaseQuery(@case));
                    myWorkingSets.Where(x => saleCases.Any(y => y.Sale.Id == x.ReferenceId)).ForEach(x => x.IsCaseInWorkingSet = true);
                }

                if (myWorkingSets.Any(x => x.WorkingSetType == WorkingSetType.Setting))
                {
                    var settingCases = _repository.GetAll(new GetSettingCaseByCaseQuery(@case));
                    myWorkingSets.Where(x => settingCases.Any(y => y.Setting.Id == x.ReferenceId)).ForEach(x => x.IsCaseInWorkingSet = true);
                }
            }

            return myWorkingSets.Select(GetMyWorkingSetModel);
        }

        private static MyWorkingSetModel GetMyWorkingSetModel(WorkingSet x)
        {
            return new MyWorkingSetModel
            {
                Id = x.Id,
                Name = x.Name,
                IsCurrent = x.IsCurrent,
                IsCaseInWorkingSet = x.IsCaseInWorkingSet
            };
        }

        protected override IEnumerable<MyWorkingSetModel> Handle(Request request)
        {
            return GetAll(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<MyWorkingSetModel>>
        {
            public Request(Case @case = null)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}