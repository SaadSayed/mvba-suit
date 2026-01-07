using System;
using System.Collections.Generic;
using System.IO;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetDirectoryStructureForFile : RequestHandler<GetDirectoryStructureForFile.Request, string>
    {
        private static string Get(DateTime date, string id)
        {
            var path = new List<string>();

            var year = date.ToString("yyyy");
            path.Add(year);
            var month = date.ToString("MM");
            path.Add(month);
            var idStartsWith = id[0];
            if (idStartsWith >= 'A' && idStartsWith <= 'F')
            {
                path.Add("A-F");
            }
            else if (idStartsWith >= 'G' && idStartsWith <= 'L')
            {
                path.Add("G-L");
            }
            else if (idStartsWith >= 'M' && idStartsWith <= 'R')
            {
                path.Add("M-R");
            }
            else if (idStartsWith >= 'S' && idStartsWith <= 'Z')
            {
                path.Add("S-Z");
            }
            else if (idStartsWith >= '1' && idStartsWith <= '2')
            {
                path.Add("1-2");
            }
            else if (idStartsWith >= '3' && idStartsWith <= '4')
            {
                path.Add("3-4");
            }
            else if (idStartsWith >= '5' && idStartsWith <= '6')
            {
                path.Add("5-6");
            }
            else if (idStartsWith >= '7' && idStartsWith <= '9')
            {
                path.Add("7-9");
            }
            else
            {
                path.Add("Unresolved");
            }

            return Path.Combine(path.ToArray());
        }

        private static string Get(string id)
        {
            var path = new List<string>();
            var idStartsWith = id[0];
            if (idStartsWith >= '1' && idStartsWith <= '2')
            {
                path.Add("1-2");
            }
            else if (idStartsWith >= '3' && idStartsWith <= '4')
            {
                path.Add("3-4");
            }
            else if (idStartsWith >= '5' && idStartsWith <= '6')
            {
                path.Add("5-6");
            }
            else if (idStartsWith >= '7' && idStartsWith <= '9')
            {
                path.Add("7-9");
            }
            else if (idStartsWith >= 'A' && idStartsWith <= 'F')
            {
                path.Add("A-F");
            }
            else if (idStartsWith >= 'G' && idStartsWith <= 'L')
            {
                path.Add("G-L");
            }
            else if (idStartsWith >= 'M' && idStartsWith <= 'R')
            {
                path.Add("M-R");
            }
            else if (idStartsWith >= 'S' && idStartsWith <= 'Z')
            {
                path.Add("S-Z");
            }
            else
            {
                path.Add("Unresolved");
            }

            return Path.Combine(path.ToArray());
        }

        protected override string Handle(Request request)
        {
            if (!request.Date.HasValue)
            {
                return Get(request.Id);
            }

            return Get(request.Date.Value, request.Id);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(string id, DateTime? date = null)
            {
                Id = id;
                Date = date;
            }

            public string Id { get; }
            public DateTime? Date { get; }
        }
    }
}