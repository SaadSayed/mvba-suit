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
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateAddressLabel : RequestHandler<GenerateAddressLabel.Request, Alert>
    {
        public const string SessionKey = nameof(GenerateAddressLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateAddressLabel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private FileDownloadInfo GenerateDocument2(IList<AddressLabel> addressLabels)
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
            var outputFileName = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, user.LoginName + "_impact_address_label_" + name + ".docx");
            var downloadFileName = "MailingAddressLabel " + GenerateAndSaveSuitTemplate.GetSanitizedFileName(lastLabel?.Name ?? "") + ".docx";

            var addressLabelTemplateData = new AddressLabelTemplateData
            {
                AddressLabels = addressLabels
            };
            var notification = _mediator.Send(new QueueTemplateGeneration.Request(addressLabelTemplateData, "SuitSystem_AddressLabel", "Address Label", outputFileName, user, true)).Result;
            if (!notification.IsValid)
            {
                throw new Exception(notification.ToString());
            }

            return new FileDownloadInfo(outputFileName, ReportOutputType.Docx.MimeType, downloadFileName);
        }

        private Alert GenerateDocumentStoreInSession(IList<AddressLabel> addressLabels)
        {
            var downloadInfo = GenerateDocument2(addressLabels);
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SessionKey, downloadInfo, "Address Label")).Result;
        }

        protected override Alert Handle(Request request)
        {
            return GenerateDocumentStoreInSession(request.AddressLabels);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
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