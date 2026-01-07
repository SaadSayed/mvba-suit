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
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateSubstantialListPropertyOwnerWordDocument : RequestHandler<GenerateSubstantialListPropertyOwnerWordDocument.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateSubstantialListPropertyOwnerWordDocument(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private string Generate(IEnumerable<SubstantialListOwner> substantialListOwners, SubstantialListFormData formData, User requestedByUser)
        {
            var substantialListTemplateData = ConvertPropertyOwners(substantialListOwners, formData);
//            substantialListTemplateData.SerializeToJsonFile(@"C:\Projects\mvba-suit\src\SuitSystem.Web.UI.Tests\TestData\SubstantialListOwners.json");

            var outputFileName = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, requestedByUser.LoginName.Replace(": ", ".") + "." + _mediator.CurrentDateTime().ToString("yyyyMMdd.HHmmss") + ".SubstantialOwnerList.docx");

            var notification = _mediator.Send(new QueueTemplateGeneration.Request(substantialListTemplateData, "SuitSystem_SubstantialOwners", "Substantial List", outputFileName, requestedByUser, true)).Result;
            if (!notification.IsValid)
            {
                throw new Exception(notification.ToString());
            }

            return outputFileName;
        }

        private SubstantialListTemplateData ConvertPropertyOwners(IEnumerable<SubstantialListOwner> substantialListOwners, SubstantialListFormData formData)
        {
            var substantialListTemplateData = new SubstantialListTemplateData
            {
                Owners = substantialListOwners.ToList(),
                CurrentDate = _mediator.CurrentDateTime(),
                FormData = formData
            };
            var substantialListAccounts = substantialListTemplateData.Owners.FirstOrDefault().ToNonNull().PropertyAccounts;
            var dataLoadDetails = _mediator.Send(new GetDataLoadDetails.Request(substantialListAccounts)).Result;
            substantialListTemplateData.FormData.DataLoadFileDate = dataLoadDetails.DataLoadDate;
            substantialListTemplateData.FormData.DataLoadFileName = dataLoadDetails.DataLoadFileName;

            return substantialListTemplateData;
        }

        protected override string Handle(Request request)
        {
            return Generate(request.Owners, request.FormData, request.RequestedByUser);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(IEnumerable<SubstantialListOwner> owners, SubstantialListFormData formData, User requestedByUser)
            {
                Owners = owners;
                FormData = formData;
                RequestedByUser = requestedByUser;
            }

            public IEnumerable<SubstantialListOwner> Owners { get; }
            public SubstantialListFormData FormData { get; }
            public User RequestedByUser { get; }
        }
    }
}