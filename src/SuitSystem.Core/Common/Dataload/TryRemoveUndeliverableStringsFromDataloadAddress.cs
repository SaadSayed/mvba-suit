using System;
using System.Text.RegularExpressions;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class TryRemoveUndeliverableStringsFromDataloadAddress : RequestHandler<TryRemoveUndeliverableStringsFromDataloadAddress.Request, bool>
    {
        private static bool Check(MapoutFileRecord rec, StringMatchGroup undeliverableStringMatches, int lineNumber, Notification notification)
        {
            var rtn = false;

            var match = TryGetMatchingUndeliverableString(rec.Name2);
            if (!(match is null))
            {
                if (match.RemoveIt)
                {
                    rec.Name2 = ReplaceUndeliverableString(rec.Name2, match);
                }

                rtn = true;
            }

            match = TryGetMatchingUndeliverableString(rec.MailingAddress?.Street);
            if (!(match is null))
            {
                if (match.RemoveIt && !(rec.MailingAddress is null))
                {
                    rec.MailingAddress.Street = ReplaceUndeliverableString(rec.MailingAddress.Street, match);
                }

                rtn = true;
            }

            match = TryGetMatchingUndeliverableString(rec.MailingAddress?.CareOf);
            if (!(match is null))
            {
                if (match.RemoveIt && !(rec.MailingAddress is null))
                {
                    rec.MailingAddress.CareOf = ReplaceUndeliverableString(rec.MailingAddress.CareOf, match);
                }

                rtn = true;
            }

            match = TryGetMatchingUndeliverableString(rec.MailingAddress?.City);
            if (!(match is null))
            {
                if (match.RemoveIt && !(rec.MailingAddress is null))
                {
                    rec.MailingAddress.City = ReplaceUndeliverableString(rec.MailingAddress.City, match);
                }

                rtn = true;
            }

            return rtn;
            // [CanBeNull]

            StringMatch TryGetMatchingUndeliverableString(string str)
            {
                if (str is null)
                {
                    return null;
                }

                var m = undeliverableStringMatches.TryGetMatch(str, lineNumber, notification, "undeliverable address check");
                return m;
            }
        }

        private static string ReplaceUndeliverableString(string input, StringMatch match)
        {
            if (match.MatchType == StringMatchType.RegularExpression)
            {
                var result = Regex.Replace(input, match.Text, "", RegexOptions.IgnoreCase);
                return result.Trim();
            }

            if (match.MatchType == StringMatchType.Is ||
                (input.Length == match.Text.Length &&
                 (match.MatchType == StringMatchType.StartsWith || match.MatchType == StringMatchType.EndsWith)))
            {
                return "";
            }

            if (match.MatchType == StringMatchType.StartsWith)
            {
                var result = input.Substring(match.Text.Length);
                return result;
            }

            if (match.MatchType == StringMatchType.EndsWith)
            {
                var result = input.Substring(0, input.Length - match.Text.Length);
                return result;
            }

            if (match.MatchType == StringMatchType.Contains)
            {
                var loc = input.IndexOf(match.Text, StringComparison.CurrentCultureIgnoreCase);
#if DEBUG
                if (EnvironmentExtensions.IsProgrammerBox())
                {
                    if (loc == -1)
                    {
                        throw new Exception("Could not find '" + match.Text + "' in '" + input + "'");
                    }
                }
#endif
                var result = input.Substring(0, loc) + input.Substring(loc + match.Text.Length);
                return result.Trim();
            }

            throw new NotImplementedException("MatchType " + match.MatchType.Description + " is not supported in " + nameof(TryRemoveUndeliverableStringsFromDataloadAddress));
        }

        protected override bool Handle(Request request)
        {
            return Check(request.Record,
                request.UndeliverableStringMatches,
                request.LineNumber,
                request.Notification);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<bool>
        {
            public Request(MapoutFileRecord record,
                StringMatchGroup undeliverableStringMatches,
                int lineNumber,
                Notification notification)
            {
                Record = record;
                UndeliverableStringMatches = undeliverableStringMatches;
                LineNumber = lineNumber;
                Notification = notification;
            }

            public MapoutFileRecord Record { get; }
            public StringMatchGroup UndeliverableStringMatches { get; }
            public int LineNumber { get; }
            public Notification Notification { get; }
        }
    }
}