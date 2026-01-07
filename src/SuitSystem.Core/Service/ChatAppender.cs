using System;
using System.Linq;
using System.Threading;

using JetBrains.Annotations;

using log4net.Appender;
using log4net.Core;

using MvbaCore;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Service
{
    public abstract class ChatAppender : AppenderSkeleton
    {
        private static NotificationSeverity GetSeverity(LoggingEvent loggingEvent)
        {
            var notificationSeverity = NotificationSeverity.Info;
            switch (loggingEvent.Level?.Name)
            {
                case "DEBUG":
                case "INFO":
                    notificationSeverity = NotificationSeverity.Info;
                    break;
                case "WARN":
                    notificationSeverity = NotificationSeverity.Warning;
                    break;
                case "ERROR":
                case "FATAL":
                    notificationSeverity = NotificationSeverity.Error;
                    break;
            }

            return notificationSeverity;
        }

        protected void Notify(ChatChannel chatChannel, LoggingEvent loggingEvent, params EnvironmentName[] environments)
        {
            var severity = GetSeverity(loggingEvent);
            if (severity == NotificationSeverity.Info &&
                chatChannel.MinSeverityToSendNotification != NotificationSeverity.Info)
            {
                return;
            }

            if (severity == NotificationSeverity.Warning &&
                chatChannel.MinSeverityToSendNotification == NotificationSeverity.Error)
            {
                return;
            }

            var message = RenderLoggingEvent(loggingEvent);
            var chatNotifier = IoCUtility.GetInstance<IMicrosoftTeamsChannelNotifier>();
            var user = Thread.CurrentPrincipal.Identity.Name;
            if (!(user is null))
            {
                var machineHipChatId = ChatUser.GetFor(Environment.MachineName);
                if (!(machineHipChatId is null))
                {
                    // is a developer machine - email them instead					
                    chatNotifier.PrivateMessage(machineHipChatId.ImpactLoginName + "@mvbalaw.com", Environment.MachineName + " " + message, severity, new[] { EnvironmentName.Production, EnvironmentName.Development }.Concat(environments ?? Array.Empty<EnvironmentName>()).ToArray());
                    return;
                }

                var userHipChatId = ChatUser.GetFor(user);
                if (!(userHipChatId is null))
                {
                    // is a developer - email them instead					
                    chatNotifier.PrivateMessage(userHipChatId.ImpactLoginName + "@mvbalaw.com", message, severity, new[] { EnvironmentName.Production, EnvironmentName.Development }.Concat(environments ?? Array.Empty<EnvironmentName>()).ToArray());
                    return;
                }
            }

            if (message.Contains("disk full"))
            {
                chatChannel = ChatChannel.AeridyAndDevCriticalErrors;
            }

            if (string.IsNullOrEmpty(chatChannel.EmailAddress))
            {
                chatChannel = ChatChannel.AeridyAndDevCriticalErrors;
            }

            chatNotifier.Notify(chatChannel, message, loggingEvent.ExceptionObject, severity, new[] { EnvironmentName.Production, EnvironmentName.Test }.Concat(environments ?? Array.Empty<EnvironmentName>()).ToArray());
        }
    }

    public class ChatAeridyAndDevAppender : ChatAppender
    {
        public const string ConfigLabel = "Chat.AeridyAndDev.Logger";

        protected override void Append(LoggingEvent loggingEvent)
        {
            "error-reported".TryGetBoolFromSessionStorage(true);
            Notify(ChatChannel.AeridyAndDevCriticalErrors, loggingEvent);
        }
    }

    public class ChatDataLoadsAppender : ChatAppender
    {
        public const string ConfigLabel = "Chat.DataLoads.Logger";

        protected override void Append(LoggingEvent loggingEvent)
        {
            Notify(ChatChannel.DataLoads, loggingEvent);
        }
    }

    [UsedImplicitly]
    public class ChatMessageProcessorAppender : ChatAppender
    {
        public const string ConfigLabel = "Chat.MessageProcessor.Logger";

        protected override void Append(LoggingEvent loggingEvent)
        {
            Notify(ChatChannel.MessageProcessor, loggingEvent);
        }
    }

    public class ChatTechnologyAppender : ChatAppender
    {
        public const string ConfigLabel = "Chat.Technology.Logger";

        protected override void Append(LoggingEvent loggingEvent)
        {
            Notify(ChatChannel.Technology, loggingEvent);
        }
    }

    public class ChatEFileActivityAppender : ChatAppender
    {
        public const string ConfigLabel = "Chat.EFileActivity.Logger";

        protected override void Append(LoggingEvent loggingEvent)
        {
            Notify(ChatChannel.EFileActivity, loggingEvent);
        }
    }

    public class ChatEFileErrorsAppender : ChatAppender
    {
        public const string ConfigLabel = "Chat.EFileErrors.Logger";

        protected override void Append(LoggingEvent loggingEvent)
        {
            Notify(ChatChannel.EFileErrors, loggingEvent);
        }
    }

    public class ChatDeveloperAppender : ChatAppender
    {
        public const string ConfigLabel = "Chat.Developer.Logger";

        protected override void Append(LoggingEvent loggingEvent)
        {
            Notify(ChatChannel.DevInternalCriticalErrors, loggingEvent, EnvironmentName.Development);
        }
    }

    public class ChatImpactMessagesAppender : ChatAppender
    {
        public const string ConfigLabel = "Chat.ImpactMessages.Logger";

        protected override void Append(LoggingEvent loggingEvent)
        {
            Notify(ChatChannel.ImpactMessages, loggingEvent, EnvironmentName.Production, EnvironmentName.Development);
        }
    }
}