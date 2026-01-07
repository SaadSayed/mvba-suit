using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

using JetBrains.Annotations;

using MailKit.Net.Smtp;

using MediatR;

using MimeKit;

using MvbaCore;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class SendEmail : RequestHandler<SendEmail.Request>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public SendEmail(
            IRavenDbMessageRepository ravenDbMessageRepository,
            IMediator mediator)
        {
            _ravenDbMessageRepository = ravenDbMessageRepository;
            _mediator = mediator;
        }

        private void Send(IList<string> recipients, string subject, string body, NotificationSeverity emailPriority, string replyToUser, string[] attachmentPaths)
        {
            var sendIt = EnvironmentExtensions.IsProductionServer() || EnvironmentExtensions.IsTestServer();
            if (!sendIt)
            {
                recipients = recipients.Where(x => x.IndexOf("thornton", StringComparison.CurrentCultureIgnoreCase) != -1 ||
                                                   x.IndexOf("weston", StringComparison.CurrentCultureIgnoreCase) != -1 ||
                                                   x.IndexOf("binford", StringComparison.CurrentCultureIgnoreCase) != -1 ||
                                                   x.IndexOf("clinton", StringComparison.CurrentCultureIgnoreCase) != -1 ||
                                                   x.IndexOf("sheppard", StringComparison.CurrentCultureIgnoreCase) != -1).ToList();
                if (!recipients.Any())
                {
                    return;
                }
            }

            var activityDate = _mediator.CurrentDateTime();
            if (emailPriority != NotificationSeverity.Info)
            {
                body = "Server time: " + activityDate + Environment.NewLine + body;
            }

            foreach (var recipient in recipients)
            {
                var request = new SendEmailAsync.Request(recipient, subject, body, emailPriority, replyToUser, attachmentPaths);
                if (subject.Contains(WaitForFileGenerationToComplete.IsTheMessageProcessorRunning) ||
                    body.Contains(WaitForFileGenerationToComplete.IsTheMessageProcessorRunning) ||
                    EnvironmentExtensions.IsProgrammerBox())
                {
                    _mediator.Send(request).Wait();
                }
                else
                {
                    _ravenDbMessageRepository.Save(request, _mediator.CurrentUser().LoginName);
                }
            }
        }

        protected override void Handle(Request request)
        {
            Send(request.Recipients, request.Subject, request.Body, request.EmailPriority, request.ReplyToUser, request.AttachmentsPaths);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(IList<string> recipients, string subject, string body, NotificationSeverity emailPriority, string replyToUser, params string[] attachmentsPaths)
            {
                Recipients = recipients;
                Subject = subject;
                Body = body;
                EmailPriority = emailPriority;
                ReplyToUser = replyToUser;
                AttachmentsPaths = attachmentsPaths;
            }

            public IList<string> Recipients { get; }
            public string Subject { get; }
            public string Body { get; }
            public NotificationSeverity EmailPriority { get; }
            public string ReplyToUser { get; }
            public string[] AttachmentsPaths { get; }
        }
    }

    [UsedImplicitly]
    public sealed class SendEmailAsync : RequestHandler<SendEmailAsync.Request, Notification<ResultType>>
    {
        private static readonly Dictionary<NotificationSeverity, DateTime> SendNextMessageAfter = Enum.GetValues(typeof(NotificationSeverity)).Cast<NotificationSeverity>().ToDictionary(x => x, x => DateTime.Now.AddMinutes(-1));
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SendEmailAsync(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
            _ravenDbSaveService = ravenDbSaveService;
        }

        // ReSharper disable once ParameterTypeCanBeEnumerable.Local
        private Notification<ResultType> Send(string recipient, string subject, string body, NotificationSeverity emailPriority, string replyToUser, string[] attachmentsPaths)
        {
            var settingsResult = _mediator.Send(new LoadEmailSettings.Request()).Result;

            if (!settingsResult.Item2.IsValid)
            {
                return new Notification<ResultType>(settingsResult.Item2)
                {
                    Item = ResultType.Error
                };
            }

            var settings = settingsResult.Item1;

            var sendAfter = SendNextMessageAfter[emailPriority];
            if (_mediator.CurrentDateTime() < sendAfter)
            {
                return new Notification<ResultType>
                {
                    Item = ResultType.DelayProcessing
                };
            }

            if ((body ?? "").Contains(nameof(SendEmailAsync)))
            {
                // don't try to send emails about being unable to send an email
                return new Notification<ResultType>
                {
                    Item = ResultType.Processed
                };
            }

            var comparisonBody = recipient + (body ?? "") + (subject ?? "");
            {
                // remove variable things from the comparison so that we can tell if we've already sent this message
                // example: "Server time: 2/10/2024 11:37:02 AM\r\nMachine: SUITWEBPRD WebApp\r\n
                var index = comparisonBody.IndexOf("Server time: ", StringComparison.CurrentCulture);
                if (index != -1)
                {
                    comparisonBody = comparisonBody.Substring(index + "Server time:".Length);
                    index = comparisonBody.IndexOf("\r\n", StringComparison.CurrentCulture);
                    comparisonBody = comparisonBody.Substring(index).TrimStart();
                }
                index = comparisonBody.IndexOf("Machine: ", StringComparison.CurrentCulture);
                if (index != -1)
                {
                    comparisonBody = comparisonBody.Substring(index + "Machine:".Length);
                    index = comparisonBody.IndexOf("\r\n", StringComparison.CurrentCulture);
                    comparisonBody = comparisonBody.Substring(index).TrimStart();
                }
            }

            var hash = GetHash(comparisonBody);
            var existing = _ravenDbRepository.Get<SentEmail>(hash);
            if (!(existing is null))
            {
                // already sent this email content
                return new Notification<ResultType>
                {
                    Item = ResultType.Processed
                };
            }

            if (EnvironmentExtensions.IsBuildServer())
            {
                // don't send emails from build servers
                return new Notification<ResultType>
                {
                    Item = ResultType.Processed
                };
            }

            var notification = new Notification<ResultType>();
            if (!TrySend(settings.First(), recipient, subject, body, emailPriority, attachmentsPaths, hash, notification, replyToUser))
            {
                if (settings.Length == 1)
                {
                    return notification;
                }

                if (!TrySend(settings.Last(), recipient, subject, body, emailPriority, attachmentsPaths, hash, notification, replyToUser))
                {
                    return notification;
                }
            }

            return new Notification<ResultType>
            {
                Item = ResultType.Processed
            };
        }

        private bool TrySend(LoadEmailSettings.EmailSettings settings, string recipient, string subject, string body, NotificationSeverity emailPriority, string[] attachmentsPaths, string hash, Notification<ResultType> notification1, string replyToUser)
        {
            var fromAddress = new MailboxAddress(settings.from, settings.from);
            var toAddress = new MailboxAddress(recipient, recipient);
            var message = new MimeMessage();
            message.From.Add(fromAddress);
            message.To.Add(toAddress);
            var subjectWithoutNewlines = Regex.Replace(subject, @"([\r\n]+)", " ");
            message.Subject = Regex.Replace(subjectWithoutNewlines, "(<[/a-zA-Z]+>|&#[0-9]+;)", "", RegexOptions.Compiled);
            if (!string.IsNullOrEmpty(replyToUser))
            {
                message.ReplyTo.Add(new MailboxAddress(replyToUser, replyToUser));
            }

            if (body.Contains("Bi-directional dependency"))
            {
                return true;
            }
            var builder = new BodyBuilder
            {
                TextBody = body
            };
            foreach (var attachmentPath in attachmentsPaths.Where(File.Exists))
            {
                builder.Attachments.Add(attachmentPath);
            }

            message.Body = builder.ToMessageBody();

            try
            {
                // https://stackoverflow.com/questions/20228644/smtpexception-unable-to-read-data-from-the-transport-connection-net-io-connect
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;

                using (var smtpClient = new SmtpClient())
                {
                    smtpClient.Connect(settings.smtpServer, settings.smtpPort);
                    smtpClient.Authenticate(settings.userName, settings.password);
                    smtpClient.Send(message);
                    smtpClient.Disconnect(true);
                }
            }
            catch (Exception smtpException)
            {
                if (smtpException.Message.Contains("quota"))
                {
                    SendNextMessageAfter[emailPriority] = DateTime.Today.AddHours(1);
                }

                notification1.Item = ResultType.Error;
                notification1.Add(Notification.ErrorFor(smtpException.Message, smtpException));
                return false;
            }

            SendNextMessageAfter[emailPriority] = _mediator.CurrentDateTime().AddSeconds(5);

            _ravenDbSaveService.Save(new SentEmail { Key = hash });
            return true;
        }

        public static string GetHash(string comparisonBody)
        {
            using (var md5 = MD5.Create())
            {
                {
                    return BitConverter.ToString(md5.ComputeHash(Encoding.ASCII.GetBytes(comparisonBody))).Replace("-", string.Empty);
                }
            }
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            return Send(request.Recipient, request.Subject, request.Body, request.EmailPriority, request.ReplyToUser, request.AttachmentsPaths);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            public Request(string recipient, string subject, string body, NotificationSeverity emailPriority, string replyToUser, params string[] attachmentsPaths)
            {
                Recipient = recipient;
                Subject = subject;
                Body = body;
                EmailPriority = emailPriority;
                ReplyToUser = replyToUser;
                AttachmentsPaths = attachmentsPaths;
            }

            public string Recipient { get; }
            public string Subject { get; }
            public string Body { get; }
            public NotificationSeverity EmailPriority { get; }
            public string ReplyToUser { get; }
            public string[] AttachmentsPaths { get; }
            public SuitSystem.Core.Common.Messaging.MessagePriority Priority => Common.Messaging.MessagePriority.SendEmailAsync;
        }
    }

    [RavenDbCollectionName("SentEmail")]
    public class SentEmail : IHaveStringId
    {
        public string Key { get; set; }
        public string Id => Key.ToFullyQualifiedRavenDbId<SentEmail>();
    }
}