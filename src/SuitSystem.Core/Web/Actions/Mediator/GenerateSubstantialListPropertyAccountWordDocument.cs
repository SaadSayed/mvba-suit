using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateSubstantialListPropertyAccountWordDocument : RequestHandler<GenerateSubstantialListPropertyAccountWordDocument.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateSubstantialListPropertyAccountWordDocument(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private string Generate(IEnumerable<SubstantialListAccount> substantialListAccounts, SubstantialListFormData formData, User requestedByUser)
        {
            var substantialListTemplateData = ConvertPropertyAccounts(substantialListAccounts, formData);
//            substantialListTemplateData.SerializeToJsonFile(@"C:\Projects\mvba-suit\src\SuitSystem.Web.UI.Tests\TestData\SubstantialListAccounts.json");

            var outputFileName = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, requestedByUser.LoginName.Replace(": ", ".") + "." + _mediator.CurrentDateTime().ToString("yyyyMMdd.HHmmss") + ".SubstantialAccountList.docx");

            var notification = _mediator.Send(new QueueTemplateGeneration.Request(substantialListTemplateData, "SuitSystem_SubstantialAccounts", "Substantial List", outputFileName, requestedByUser, true)).Result;
            if (!notification.IsValid)
            {
                throw new Exception(notification.ToString());
            }

            return outputFileName;
        }

        private SubstantialListTemplateData ConvertPropertyAccounts(IEnumerable<SubstantialListAccount> substantialListAccounts, SubstantialListFormData formData)
        {
            var substantialListTemplateData = new SubstantialListTemplateData
            {
                Accounts = substantialListAccounts.ToList(),
                CurrentDate = _mediator.CurrentDateTime(),
                FormData = formData
            };
            var dataLoadDetails = _mediator.Send(new GetDataLoadDetails.Request(substantialListTemplateData.Accounts)).Result;
            substantialListTemplateData.FormData.DataLoadFileDate = dataLoadDetails.DataLoadDate;
            substantialListTemplateData.FormData.DataLoadFileName = dataLoadDetails.DataLoadFileName;

            return substantialListTemplateData;
        }

        protected override string Handle(Request request)
        {
            return Generate(request.Accounts, request.FormData, request.RequestedByUser);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(IEnumerable<SubstantialListAccount> accounts, SubstantialListFormData formData, User requestedByUser)
            {
                Accounts = accounts;
                FormData = formData;
                RequestedByUser = requestedByUser;
            }

            public IEnumerable<SubstantialListAccount> Accounts { get; }
            public SubstantialListFormData FormData { get; }

            public User RequestedByUser { get; }
        }
    }
}