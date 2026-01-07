<%@ Page language="c#" AutoEventWireup="true" %>
<%@ Import Namespace="MediatR" %>
<%@ Import Namespace="SuitSystem.Core" %>
<%@ Import Namespace="SuitSystem.Core.Common.InversionOfControl" %>
<%@ Import Namespace="SuitSystem.Core.Common.Messaging" %>
<%@ Import Namespace="SuitSystem.Core.Utilities" %>
<%@ Import Namespace="SuitSystem.Core.Utilities.Json" %>

<%= JsonReaderWriter.SerializeForWebRequest(new SessionInfo
    {
        Name = HttpContext.Current.User.Identity.Name,
        IsAuthenticated = HttpContext.Current.User.Identity.IsAuthenticated,
        AuthentcationType = HttpContext.Current.User.Identity.AuthenticationType,
        SuitMessagesDir = PathUtility.SuitMessages,
        TempDir = IoCUtility.GetInstance<IMediator>().Send(new GetTempPath.Request()).Result
    }) %>