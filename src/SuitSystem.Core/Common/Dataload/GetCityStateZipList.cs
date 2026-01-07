using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class GetCityStateZipList : RequestHandler<GetCityStateZipList.Request, IList<Address>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCityStateZipList(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IList<Address> Load()
        {
            var filePath = Path.Combine(Utilities.PathUtility.SuitSystemWeb, "USZipCodes.txt");

            var items = _mediator.Send(new ReadLinesFromFile.Request(filePath)).Result
                .Where(x => !x.StartsWith("%"))
                .OrderByDescending(x => x.Length)
                .Select(x => x.Split('\t', ','))
                .SelectMany(x => GetCityNameVariants(x[1]).Select(y => new[] { x[0], y, x[2] }))
                .GroupBy(x => new
                {
                    City = x[1].Trim(),
                    State = x[2].Trim(),
                    ZipCode = x[0].Trim()
                })
                .Select(x => x.Key)
                .Select(x => x.MapTo<Address>())
                .ToList();

            return items;
        }

        private static IEnumerable<string> GetCityNameVariants(string city)
        {
            yield return city;
            yield return city.Replace(" ", ""); // deleon vs de leon
            if (city.StartsWith("fort ", StringComparison.CurrentCultureIgnoreCase))
            {
                yield return "ft " + city.Substring("fort ".Length);
            }

            if (city.StartsWith("saint ", StringComparison.CurrentCultureIgnoreCase))
            {
                yield return "st " + city.Substring("saint ".Length);
            }

            if (city.StartsWith("mount ", StringComparison.CurrentCultureIgnoreCase))
            {
                yield return "mt " + city.Substring("mount ".Length);
            }

            if (city.StartsWith("the ", StringComparison.CurrentCultureIgnoreCase))
            {
                yield return city.Substring("the ".Length);
            }
        }

        public static Dictionary<string, string> GetCityZipToStateLookup(IList<Address> items)
        {
            return items.Select(x => new { City = "", x.ZipCode, x.State })
                .Concat(items
                    .Where(x => !string.IsNullOrEmpty(x.City))
                    .Where(x => !string.IsNullOrEmpty(x.ZipCode))
                    .Where(x => x.ZipCode.Any(y => y != '0'))
                    .Where(x => !x.State.IsNullOrEmpty(true) && !(State.GetFor(x.State) is null))
                    // ReSharper disable once PossibleNullReferenceException
                    .Select(x => new { City = x.City.ToUpper(), x.ZipCode, x.State })
                )
                .GroupBy(x => x.City + x.ZipCode)
                .ToDictionary(x => x.Key, x => x.Select(y => y.State).Distinct().Single());
        }

        public static Dictionary<string, HashSet<string>> GetCityToStateLookup(IEnumerable<Address> items)
        {
            return items
                .Where(x => !string.IsNullOrEmpty(x.City))
                .Where(x => !x.State.IsNullOrEmpty(true) && !(State.GetFor(x.State) is null))
                // ReSharper disable once PossibleNullReferenceException
                .GroupBy(x => x.City.ToUpper())
                .ToDictionary(x => x.Key, x => x.Select(y => y.State).ToHashSet());
        }

        public static Dictionary<string, HashSet<string>> GetZipToCityLookup(IEnumerable<Address> items)
        {
            return items
                .Where(x => !string.IsNullOrEmpty(x.City))
                .Where(x => !x.ZipCode.IsNullOrEmpty(true))
                .GroupBy(x => x.ZipCode)
                // ReSharper disable once PossibleNullReferenceException
                .ToDictionary(x => x.Key, x => x.Select(y => y.City.ToUpper()).ToHashSet());
        }

        protected override IList<Address> Handle(Request request)
        {
            return Load();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<Address>>
        {
        }
    }
}