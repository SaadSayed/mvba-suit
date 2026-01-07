using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using Raven.Client.Documents;
using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class ListDataloadsAngular : RequestHandler<ListDataloadsAngular.Request, DataloadListModel>
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravendbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public ListDataloadsAngular(
            IMediator mediator,
            IRavenDbRepository ravendbRepository)
        {
            _mediator = mediator;
            _ravendbRepository = ravendbRepository;
        }

        private DataloadListModel GetList([CanBeNull] string selectedJurisdictionKey, [CanBeNull] string searchTerm, bool includeInactive, bool includePurged)
        {

            var model = new DataloadListModel();
            try
            {
                IEnumerable<DataloadListItemModel> dataloads;
                using (var session = _ravendbRepository.OpenSessionForQuery)
                {
                    var query = session.Query<DataloadSearchIndex.DataloadRow, DataloadSearchIndex>();
                    if (!(selectedJurisdictionKey is null))
                    {
                        query = query.Where(x => x.JurisdictionKey == selectedJurisdictionKey);
                    }

                    if (!includePurged)
                    {
                        query = query.Where(x => !x.Purged);
                    }

                    dataloads = session.GetAllFrom(query.ProjectInto<DataloadListItemModel>()).ToList();
                }

                var allJurisdictions = _mediator.GetAllJurisdictions().ToList();
                var activeTaxCollectionJurisdictions = GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName.FilterJurisdictions(allJurisdictions).ToList();
                var jurisdictionLookup = (includeInactive ? allJurisdictions : activeTaxCollectionJurisdictions).ToDictionary(x => x.Key);
                model.Jurisdictions = (includeInactive ? allJurisdictions : activeTaxCollectionJurisdictions).Select(x => GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(x)).ToList();

                model.Items = dataloads
                    .Where(x => jurisdictionLookup.ContainsKey(x.JurisdictionKey))
                    .OrderBy(x => x.JurisdictionKey)
                    .ThenByDescending(x => x.FileDate)
                    .Select(x =>
                    {
                        var jurisdiction = jurisdictionLookup[x.JurisdictionKey];
                        x.JurisdictionId = jurisdiction.Id;
                        x.JurisdictionName = jurisdiction.ContractSortName;
                        x.StatusDescription = GetStatusDescription(x);
                        return x;
                    })
                    .ToList();

                if (!(searchTerm is null))
                {
                    model.Items = model.Items.Where(x => x.Key.IndexOf(searchTerm, StringComparison.CurrentCultureIgnoreCase) != -1 || x.FileName.IndexOf(searchTerm, StringComparison.CurrentCultureIgnoreCase) != -1 || x.JurisdictionName.IndexOf(searchTerm, StringComparison.CurrentCultureIgnoreCase) != -1).ToList();
                }
            }
            catch (Exception exception)
            {
                model.Alert = Alert.Failure("Error fetching dataloads -- " + exception.Message, 500);
                aeridyAndDevLogger.Error("Unable to fetch dataloads", exception);
                return model;
            }

            return model;
        }

        private string GetStatusDescription(DataloadListItemModel dataloadListItemModel)
        {
            var jurisdiction = _mediator.GetJurisdiction(dataloadListItemModel.JurisdictionKey);
            return GetStatusDescription(dataloadListItemModel, jurisdiction);
        }

        public static string GetStatusDescription(DataloadListItemModel dataloadListItemModel, Jurisdiction jurisdiction)
        {
            if (dataloadListItemModel.Status == "Loaded" && jurisdiction.HasDataloadKey &&
                (jurisdiction.DataLoadKey == dataloadListItemModel.Key || jurisdiction.DataLoadFileName == dataloadListItemModel.FileName ||
                 jurisdiction.OneOffDataLoadKey == dataloadListItemModel.Key || jurisdiction.OneOffDataLoadFileName == dataloadListItemModel.FileName))
            {
                return "Online as " + OrderType.GetFor(dataloadListItemModel.IsOneOff).Description;
            }

            return dataloadListItemModel.Status;
        }

        protected override DataloadListModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DataloadListModel
                {
                    Alert = alert
                };
            }

            return GetList(request.SelectedJurisdiction?.Key, request.SearchTerm, request.IncludeInactive, request.IncludePurged);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadListModel>
        {
            public bool IncludeInactive { get; set; }
            public bool IncludePurged { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public SelectedValueWithKey SelectedJurisdiction { get; set; }
            [TsNull, CanBeNull]
            public string SearchTerm { get; set; }
        }
    }
}