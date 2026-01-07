using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetDataloadsForJurisdictionDropDownListAngular : RequestHandler<GetDataloadsForJurisdictionDropDownListAngular.Request, DropDownListModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravendbRepository;

        [DebuggerStepThrough]
        public GetDataloadsForJurisdictionDropDownListAngular(
            IRavenDbRepository ravendbRepository,
            IMediator mediator)
        {
            _ravendbRepository = ravendbRepository;
            _mediator = mediator;
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public static KeyValue GetItem(Core.Service.EnterpriseData.Dataload x)
        {
            if (x is null)
            {
                return new KeyValue();
            }

            return new KeyValue(x.Key, x.FileDate.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().DisplayAs_09_23_1976());
        }

        private DropDownListModel GetDropDownList(string jurisdictionKey)
        {
            IList<Core.Service.EnterpriseData.Dataload> dataloads;
            using (var session = _ravendbRepository.OpenSessionForQuery)
            {
                var query = session.Query<Core.Service.EnterpriseData.Dataload, DataloadSearchIndex>()
                    .Where(x => x.JurisdictionKey == jurisdictionKey);
                dataloads = session.GetAllFrom(query).ToList();
            }

            dataloads = dataloads
                .Where(x => _ravendbRepository.Exists<DataloadSummary>(x.Key.ToFullyQualifiedRavenDbId<DataloadSummary>()))
                .OrderByDescending(x => x.FileDate)
                .ToList();

            var dropDownListModel = new DropDownListModel
            {
                Values = dataloads.Select(GetItem).ToList(),
                UseId = false
            };
            return dropDownListModel;
        }

        protected override DropDownListModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DropDownListModel
                {
                    Alert = alert
                };
            }
            var jurisdiction = _mediator.GetJurisdiction(request.Jurisdiction.Id); // checked
            return GetDropDownList(jurisdiction.Key);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<DropDownListModel>
        {
            public Request(SelectedValueWithId value)
            {
                Jurisdiction = value;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeId)]
            public SelectedValueWithId Jurisdiction { get; }
        }
    }
}