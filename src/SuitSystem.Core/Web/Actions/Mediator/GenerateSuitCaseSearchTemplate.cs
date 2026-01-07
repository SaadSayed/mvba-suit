using System;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateSuitCaseSearchTemplate : RequestHandler<GenerateSuitCaseSearchTemplate.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateSuitCaseSearchTemplate(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private string Generate(CaseSearchDataResultsModel results, CaseSearchFormData formData, string fileName, User requestedByUser)
        {
            var templateData = new CaseSearchResultsTemplateData
            {
                CaseSearchDataResults = results,
                CurrentDate = _mediator.CurrentDateTime(),
                FormData = formData,
                RequestedByUser = requestedByUser.DisplayName
            };

            var outputFileName = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, requestedByUser.LoginName.Replace(": ", ".") + "." + _mediator.CurrentDateTime().ToString("yyyyMMdd.HHmmss") + "." + fileName + ".docx");

            var notification = _mediator.Send(new QueueTemplateGeneration.Request(templateData, "SuitSystem_CaseSearchResults", "Case Search Results List", outputFileName, requestedByUser, true)).Result;
            if (!notification.IsValid)
            {
                throw new Exception(notification.ToString());
            }

            return outputFileName;
        }

        protected override string Handle(Request request)
        {
            return Generate(request.Model, request.FormData, request.FileName, request.RequestedByUser);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(CaseSearchDataResultsModel model, CaseSearchFormData formData, string fileName, User requestedByUser)
            {
                Model = model;
                FormData = formData;
                FileName = fileName;
                RequestedByUser = requestedByUser;
            }

            public CaseSearchDataResultsModel Model { get; }
            public CaseSearchFormData FormData { get; }
            public string FileName { get; }
            public User RequestedByUser { get; }
        }
    }
}