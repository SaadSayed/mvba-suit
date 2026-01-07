using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ParsePhoneNumber : RequestHandler<ParsePhoneNumber.Request, IList<RavenPhone>>
    {
        public static IList<RavenPhone> Parse(string storageText)
        {
            var ravenPhones = new List<RavenPhone>();
            if (string.IsNullOrEmpty(storageText))
            {
                return ravenPhones;
            }

            int idx;
            do
            {
                idx = storageText.IndexOf(" or ", StringComparison.CurrentCulture);
                string phoneNumber;
                if (idx != -1)
                {
                    phoneNumber = storageText.Substring(0, idx);
                    storageText = storageText.Substring(idx + " or ".Length);
                }
                else
                {
                    phoneNumber = storageText;
                }

                // (512) 555 1212, ext. 42 -> 5125551212xxx42
                var numbersOrX = new string(phoneNumber.Where(char.IsLetterOrDigit).Select(x => char.IsDigit(x) ? x : 'x').ToArray());
                var parts = numbersOrX.Split('x'); // ["5125551212",,,"42"]

                if (parts.Length == 0)
                {
                    continue;
                }

                if (parts[0].Length < 10)
                {
                    if (ravenPhones.Count == 0)
                    {
                        continue;
                    }
                    ravenPhones.Add(new RavenPhone
                    {
                        Number = ravenPhones.Last().Number,
                        Extension = parts[0]
                    });
                    continue;
                }

                var phoneModel = new RavenPhone
                {
                    Number = parts[0]
                };

                string extension = null;
                if (parts.Length > 1)
                {
                    extension = parts.Skip(1).SkipWhile(x=>x.Length == 0).First();
                }

                if (!string.IsNullOrEmpty(extension))
                {
                    phoneModel.Extension = extension;
                }

                ravenPhones.Add(phoneModel);
            } while (idx != -1);

            return ravenPhones;
        }

        protected override IList<RavenPhone> Handle(Request request)
        {
            return Parse(request.StorageText);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<RavenPhone>>
        {
            public Request(string storageText)
            {
                StorageText = storageText;
            }

            public string StorageText { get; }
        }
    }
}