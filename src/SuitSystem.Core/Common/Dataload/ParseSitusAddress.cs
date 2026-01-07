using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class ParseSitusAddress : RequestHandler<ParseSitusAddress.Request, Address>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public static Address GetSitusAddress(string situsString, StringMatchGroup texasCitiesStringMatch)
        {
            var parts = situsString.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToList();
            var possibleZip = parts.Last();
            if (possibleZip == "LOT")
            {
                return new Address
                {
                    Street = situsString
                };
            }

            var possibleZipPlus = "";
            var haveZipPlus = false;
            if (possibleZip.Length == 10 && possibleZip[5] == '-')
            {
                possibleZipPlus = possibleZip.Substring(6);
                possibleZip = possibleZip.Substring(0, 5);
            }

            var haveZip = possibleZip.Length == 5 && possibleZip.All(char.IsDigit);
            if (haveZip && possibleZipPlus.Length > 0 && possibleZipPlus.All(char.IsDigit))
            {
                haveZipPlus = true;
            }

            if (!haveZip && char.IsDigit(situsString.Last()))
            {
                return new Address
                {
                    Street = situsString
                };
            }

            if (parts.Count > 0 && haveZip)
            {
                situsString = situsString.Substring(0, situsString.Length - parts.Last().Length).TrimEnd();
                parts.RemoveAt(parts.Count - 1);
            }

            var haveTx = parts.Any(x => x.Equals("TX", StringComparison.CurrentCultureIgnoreCase));

            if (parts.Count > 0 && haveTx && parts.Last() == "TX")
            {
                parts.RemoveAt(parts.Count - 1);
                situsString = situsString.Substring(0, situsString.Length - "TX".Length).TrimEnd();
            }

            var cityMatch = texasCitiesStringMatch.TryGetMatch(situsString, 0, Notification.Empty, "");
            // because: st num, st name, st type i.e. 208 commerce; 123 hickory ridge
            // ridge and commerce are tx city names but here are street related
            var haveCity = !(cityMatch is null) && cityMatch.Text != "COMMERCE" && cityMatch.Text != "RIDGE";
            if (!haveCity)
            {
                return new Address
                {
                    Street = parts.Join(" "),
                    City = "",
                    State = haveTx ? "TX" : "",
                    ZipCode = haveZip ? possibleZip : "",
                    ZipPlus = haveZipPlus ? possibleZipPlus : ""
                };
            }

            var possibleCity = cityMatch.Text;

            var possibleCityParts = possibleCity.Split(' ').ToList();
            while (possibleCityParts.Any() && parts.Last() == possibleCityParts.Last())
            {
                parts.RemoveAt(parts.Count - 1);
                possibleCityParts.RemoveAt(possibleCityParts.Count - 1);
            }

            return new Address
            {
                Street = parts.Join(" "),
                City = haveCity ? possibleCity : "",
                State = haveTx || haveCity ? "TX" : "",
                ZipCode = haveZip ? possibleZip : "",
                ZipPlus = haveZipPlus ? possibleZipPlus : ""
            };
        }

        protected override Address Handle(Request request)
        {
            var situsResult = ("situs|" + request.SitusString).TryGetFromSessionStorage(() => GetSitusAddress(request.SitusString, request.TexasCitiesStringMatch));

            return situsResult;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Address>
        {
            public Request(string situsString,
                StringMatchGroup texasCitiesStringMatch)
            {
                SitusString = situsString;
                TexasCitiesStringMatch = texasCitiesStringMatch;
            }

            public string SitusString { get; }
            public StringMatchGroup TexasCitiesStringMatch { get; }
        }
    }
}