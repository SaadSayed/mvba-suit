using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GetDataLoadDetails : RequestHandler<GetDataLoadDetails.Request, DataLoadDetails>
    {
        private static DataLoadDetails Get(IEnumerable<IHaveDataLoadDetails> list)
        {
            if (list is null)
            {
                return new DataLoadDetails();
            }

            list = list.ToList();
            var details = list.FirstOrDefault();
            if (details is null)
            {
                return new DataLoadDetails();
            }

            return new DataLoadDetails
            {
                DataLoadDate = list.First().DataLoadDate,
                DataLoadFileName = list.First().DataLoadFileName
            };
        }

        protected override DataLoadDetails Handle(Request request)
        {
            return Get(request.Accounts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataLoadDetails>
        {
            public Request(IEnumerable<IHaveDataLoadDetails> accounts)
            {
                Accounts = accounts;
            }

            public IEnumerable<IHaveDataLoadDetails> Accounts { get; }
        }
    }
}