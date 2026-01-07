using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SetupEFileTexasFilingsAngular : RequestHandler<SetupEFileTexasFilingsAngular.Request, EFileTexasFilterModel>
    {
        private readonly IDropDownListValueService _dropDownListValueService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupEFileTexasFilingsAngular(
            IDropDownListValueService dropDownListValueService,
            IMediator mediator)
        {
            _dropDownListValueService = dropDownListValueService;
            _mediator = mediator;
        }

        private EFileTexasFilterModel Get()
        {
            var filterModel = new EFileTexasFilterModel
            {
                FilingCounty = new DropDownListModel
                {
                    Values = _dropDownListValueService
                        .GetFilingCountiesForAllActiveTaxCollectionJurisdictionsOrderedByName()
                        .Select(x => new KeyValue(x.Id, x.Name))
                        .ToList()
                },
                FilingCourt = new DropDownListModel
                {
                    Values = _dropDownListValueService.GetStateCourtsForDropDownListOrderedByCourtNumber().Select(x => new KeyValue(x.Id, x.Key, x.CourtNumber)).ToList()
                },
                Submitter = new DropDownListModel
                {
                    Values = _mediator
                        .Send(new GetAllActiveUsersForList.Request()).Result
                        .Where(x => x.HasFieldsNeededToFileCase)
                        .OrderBy(x=>x.DisplayName)
                        .Select(x => new KeyValue(x.DisplayName, x.DisplayName))
                        .ToList()
                },
                Status = new DropDownListModel
                {
                    Values = EFileTexasFilingStatus.GetAll().Select(x => new KeyValue(x.Key, x.Description)).ToList()
                },
                CanSeeOthersEFilingsInTheMasterList = _mediator.CurrentUserPermissions().ToSeeOthersEFilingsInTheMasterList,
                MaxItems = GenerateEFilingCsvAngular.MaxItems
            };
            return filterModel;
        }

        protected override EFileTexasFilterModel Handle(Request request)
        {
            return Get();
        }

        [Serializable]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFileTexasFilterModel>
        {
            public EFileTexasFilterModel Filter { get; set; }
        }
    }
}