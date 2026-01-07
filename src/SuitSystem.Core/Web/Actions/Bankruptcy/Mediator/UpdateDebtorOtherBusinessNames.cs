using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class UpdateDebtorOtherBusinessNames : RequestHandler<UpdateDebtorOtherBusinessNames.Request>
    {
        private static void Update(Request request)
        {
            var @case = request.Case;
            MapDbasAndFdbas(request.DBAs, @case, AlternateBusinessNameType.DBA);
            MapDbasAndFdbas(request.FDBAs, @case, AlternateBusinessNameType.FDBA);
        }

        private static void MapDbasAndFdbas([CanBeNull] ICollection<string> newItems, BankruptcyCase @case, AlternateBusinessNameType alternateBusinessNameType)
        {
            var masterList = @case.OtherBusinessNames;
            MapStringsToBusinessNames(newItems ?? new List<string>(), masterList, alternateBusinessNameType);
        }

        private static void MapStringsToBusinessNames([NotNull] ICollection<string> newItems, ICollection<AlternateBusinessName> masterList, AlternateBusinessNameType type)
        {
            var currentItems = masterList.Where(x => x.NameType == type).ToList();
            var currentItemsLookup = currentItems.Select(x => x.Name).ToHashSet();
            foreach (var item in newItems)
            {
                if (currentItemsLookup.Contains(item))
                {
                    continue;
                }

                masterList.Add(new AlternateBusinessName
                {
                    NameType = type,
                    Name = item
                });
            }

            foreach (var item in currentItems.Where(currentAka => !newItems.Contains(currentAka.Name)))
            {
                masterList.Remove(item);
            }
        }

        protected override void Handle(Request request)
        {
            Update(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request([NotNull] BankruptcyCase @case, [CanBeNull] ICollection<string> dbas, [CanBeNull] ICollection<string> fdbas)
            {
                Case = @case;
                DBAs = dbas;
                FDBAs = fdbas;
            }

            public BankruptcyCase Case { get; }
            public ICollection<string> DBAs { get; }
            public ICollection<string> FDBAs { get; }
        }
    }
}