using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateAddressLabelWithoutSessionStore : RequestHandler<GenerateAddressLabelWithoutSessionStore.Request, FileDownloadInfo>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateAddressLabelWithoutSessionStore(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private FileDownloadInfo GenerateDocument(IList<AddressLabel> addressLabels)
        {
            var lastLabel = addressLabels.LastOrDefault();
            var name = Guid.NewGuid().ToString();
            if (!(lastLabel is null))
            {
                lastLabel.AddPageBreak = false;
                if (!lastLabel.Name.IsNullOrEmpty(true))
                {
                    name = new string(lastLabel.Name.Select(x => char.IsLetterOrDigit(x) ? x : '_').ToArray());
                }
            }

            var user = _mediator.CurrentUser();
            var outputFileName = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, user.LoginName + "_impact_address_label_" + name + "_" + Guid.NewGuid() + ".docx");
            var downloadFileName = "MailingAddressLabel " + GenerateAndSaveSuitTemplate.GetSanitizedFileName(lastLabel?.Name ?? "") + ".docx";
            var addressLabelTemplateData = new AddressLabelTemplateData
            {
                AddressLabels = addressLabels
            };
            var userIsWaiting = _mediator.GetApplicationConfigurationSetting(Core.Constants.RavenDB.Database) != "developer_slow_tests";
            var notification = _mediator.Send(new QueueTemplateGeneration.Request(addressLabelTemplateData, "SuitSystem_AddressLabel", "Address Label", outputFileName, user, userIsWaiting)).Result;
            return new FileDownloadInfo(outputFileName, ReportOutputType.Docx.MimeType, downloadFileName)
            {
                Notification = notification
            };
        }

        private FileDownloadInfo GenerateDocumentStoreInSession(IList<AddressLabel> addressLabels)
        {
            return GenerateDocument(addressLabels);
        }

        protected override FileDownloadInfo Handle(Request request)
        {
            return GenerateDocumentStoreInSession(request.AddressLabels);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<FileDownloadInfo>
        {
            public Request([NotNull] IList<AddressLabel> addressLabels)
            {
                AddressLabels = addressLabels;
            }

            [NotNull]
            public IList<AddressLabel> AddressLabels { get; }
        }
    }
}