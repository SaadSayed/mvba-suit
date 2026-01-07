using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using NameParsing;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ParseDefendantNameAngular : RequestHandler<ParseDefendantNameAngular.Request, ParseDefendantNameAngular.NameParts>
    {
        public static NameParsing.NameParts Parse(string name)
        {
            if (IsNotIndividual(name))
            {
                return new NameParsing.NameParts();
            }

            try
            {
                return name.ParseName();
            }
            catch
            {
                return new NameParsing.NameParts();
            }
        }

        private static bool IsNotIndividual(string line)
        {
            if (line is null)
            {
                return true;
            }

            if (line.Count(x => x == ',') > 3)
            {
                return true;
            }

            if (new[]
                {
                    " inc",
                    " llc",
                    " llp",
                    " lp",
                    " ltd"
                }.Any(x => line.EndsWith(x, StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }

            if (new[]
                {
                    " also ",
                    " and ",
                    " as ",
                    " as,",
                    " by ",
                    " co.",
                    " et al",
                    " for ",
                    " inc.",
                    " known ",
                    " ltd.",
                    " of ",
                    " the ",
                    " to ",
                    "'s ",
                    ", guardian",
                    ", inc",
                    ", llc",
                    ", llp",
                    ", lp",
                    ", member",
                    ", n.a.",
                    ", unknown",
                    "&",
                    "#",
                    "*",
                    "%",
                    "(",
                    ";",
                    "0",
                    "1",
                    "2",
                    "3",
                    "4",
                    "5",
                    "6",
                    "7",
                    "8",
                    "9",
                    "assign",
                    "association",
                    "business",
                    "c/o",
                    "company",
                    "construction",
                    "corp.",
                    "corporation",
                    "credit",
                    "decease",
                    "dept.",
                    "enterprises",
                    "estate",
                    "executor",
                    "heir at law",
                    "heir-at-law",
                    "heirs",
                    "incorporated",
                    "individually",
                    "institute",
                    "investment",
                    "l.l.c",
                    "l.p.",
                    "lienholder",
                    "memorial",
                    "national",
                    "occupant",
                    "partnership",
                    "property",
                    "successor",
                    "trust",
                    "unknown "
                }.Any(x => line.IndexOf(x, StringComparison.OrdinalIgnoreCase) != -1))
            {
                return true;
            }

            return false;
        }

        protected override NameParts Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new NameParts
                {
                    Alert = alert
                };
            }
            return Parse(request.Name).MapTo<NameParts>();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<NameParts>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Name { get; set; } = "";
        }

        public class NameParts : IHaveAlert
        {
            [CanBeNull]
            public string GivenName { get; set; }

            [CanBeNull]
            public string MiddleName { get; set; }

            public string Prefix { get; set; }

            public string Suffix { get; set; }

            [CanBeNull]
            public string Surname { get; set; }
            public Alert Alert { get; set; } = Alert.Success("");
        }
    }
}