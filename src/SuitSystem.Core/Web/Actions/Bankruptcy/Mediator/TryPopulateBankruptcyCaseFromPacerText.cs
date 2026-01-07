using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Pacer;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class TryPopulateBankruptcyCaseFromPacerText : RequestHandler<TryPopulateBankruptcyCaseFromPacerText.Request, Notification>
    {
#if RELEASE
        private static readonly log4net.ILog aeridyAndDeveloperLogger = log4net.LogManager.GetLogger(Core.Service.ChatAeridyAndDevAppender.ConfigLabel);
#endif
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public TryPopulateBankruptcyCaseFromPacerText(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Notification Populate(string rawPacerText, BankruptcyCase @case, bool keepPartialCourt = false)
        {
            var grouped = CreateGroups(rawPacerText);

            var notification = new Notification();
            var attorneyMapper = IoCUtility.GetInstance<MapPacerDataAttorney>();
            foreach (var group in grouped)
            {
#if RELEASE
                try
                {
#endif
                var mapPacerDataRequest = new MapPacerDataRequest(@case, group, keepPartialCourt);
                _mediator.Publish(mapPacerDataRequest).Wait();
                if (mapPacerDataRequest.AnyMatched)
                {
                    continue;
                }

                if (!@case.Participants.Any())
                {
                    // not possible to have an attorney by itself
                    continue;
                }

                var firstLineInGroup = group.First();
                if (firstLineInGroup.Length < 2)
                {
                    continue;
                }

                if (!char.IsUpper(firstLineInGroup[0]))
                {
                    // person's name must start with an upper case letter
                    continue;
                }

                if (!char.IsLetter(firstLineInGroup[1]) &&
                    firstLineInGroup[1] == '.')
                {
                    // second character of person's name must be '.' or a letter
                    continue;
                }

                // force it to be an attorney
                attorneyMapper.Populate(@case, group, keepPartialCourt);
#if RELEASE
                }
                catch (Exception exception)
				{
					aeridyAndDeveloperLogger.Error("Caught exception parsing PACER segment - " + exception.Message + Environment.NewLine + string.Join(Environment.NewLine, group) + Environment.NewLine + "--- from PACER data ---" + Environment.NewLine + rawPacerText + Environment.NewLine + Environment.NewLine + "--- Exception ---", exception);
					if (notification.IsValid)
					{
						notification.Add(Notification.InfoFor("One or more segments could not be parsed. Please check the result."));
					}
				}
#endif
            }

            if (@case.CaseNumber is null)
            {
                notification.Add(Notification.WarningFor("Could not determine the CaseNumber"));
            }

            if (@case.Court is null)
            {
                notification.Add(Notification.WarningFor("Could not determine the Court"));
            }

            if (@case.DateFiled is null)
            {
                notification.Add(Notification.WarningFor("Could not determine the Date Filed"));
            }

            if (@case.ChapterType is null)
            {
                notification.Add(Notification.WarningFor("Could not determine the Chapter"));
            }

            return notification;
        }

        public static IEnumerable<PacerDataGroup> CreateGroups(string rawPacerText)
        {
            var groups = InitializeGroups(rawPacerText);
            DetermineGroupTypes(groups);
            return groups.Where(x => !x.Types.Contains(PacerDataGroupType.Ignore));
        }

        private static void DetermineGroupTypes(IList<PacerDataGroup> groups)
        {
            foreach (var pacerDataGroupType in PacerDataGroupType.GetAll().OrderBy(x => x.SearchOrder))
            {
                foreach (var group in groups)
                {
                    if (pacerDataGroupType.IsMatch(group))
                    {
                        group.Types.Add(pacerDataGroupType);
                    }
                }
            }
        }

        private static List<PacerDataGroup> InitializeGroups(string rawPacerText)
        {
            var splitLines = SplitIntoLinesAndCorrectFormattingProblems(rawPacerText);
            var grouped = splitLines.GroupBy("").Where(x => x.Any()).Select(x => new PacerDataGroup(x)).ToList();
            for (var i = 0; i < grouped.Count; i++)
            {
                var group = grouped[i];
                group.Previous = i == 0 ? PacerDataGroup.Empty : grouped[i - 1];
                group.Next = i == grouped.LastIndex() ? PacerDataGroup.Empty : grouped[i + 1];
            }

            return grouped;
        }

        private static string[] SplitIntoLinesAndCorrectFormattingProblems(string rawPacerText)
        {
            var splitLines = rawPacerText
                .Split(new[] { '\n' }, StringSplitOptions.None)
                .Select(x => x.Trim())
                .SelectMany(x =>
                {
                    var index = x.IndexOf("represented by", StringComparison.CurrentCulture);
                    if (index < 1)
                    {
                        return new[] { x };
                    }

                    // attorney overlaps participant, separate them
                    return new[] { x.Substring(0, index), "", x.Substring(index) };
                })
                .ToList();

            var alternateNameMarkers = AlternateNameType.GetAll().Select(x => x.ParseKey).ToHashSet();

            for (var i = 0; i < splitLines.Count; i++)
            {
                if (alternateNameMarkers.Contains(splitLines[i]) || (splitLines[i].TrimEnd().EndsWith(":") && !splitLines[i].Trim().Equals("Assigned to:", StringComparison.CurrentCultureIgnoreCase)) || splitLines[i].EndsWith("represented by"))
                {
                    while (splitLines[i + 1].IsNullOrEmpty(true))
                    {
                        splitLines.RemoveAt(i + 1);
                    }

                    splitLines[i] += " " + splitLines[i + 1];
                    splitLines.RemoveAt(i + 1);
                }
            }

            return splitLines.ToArray();
        }

        protected override Notification Handle(Request request)
        {
            return Populate(request.RawPacerText, request.Case, request.KeepPartialCourt);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(string rawPacerText, BankruptcyCase @case, bool keepPartialCourt = false)
            {
                RawPacerText = rawPacerText;
                Case = @case;
                KeepPartialCourt = keepPartialCourt;
            }

            public string RawPacerText { get; }
            public BankruptcyCase Case { get; }
            public bool KeepPartialCourt { get; }
        }
    }
}