using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

using Elmah;

using FluentWebControls;

using log4net;
using log4net.Config;

using MediatR;

using MvbaCore.Interfaces;
using MvbaCore.Services;

using NHibernate;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain.Raven;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas.Model;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Web.ModelBinding;

using PathUtility = SuitSystem.Core.Utilities.PathUtility;

namespace SuitSystem.Web
{
    public class MvcApplication : HttpApplication
    {
        private const string NestedContainerKey = "Nested.Container";
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);

        private static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.IgnoreRoute("{Content}/Images/{*pathInfo}");
            routes.IgnoreRoute("{Content}/StyleSheet/{*pathInfo}");
            routes.IgnoreRoute("{Content}/JavaScript/{*pathInfo}");
            routes.IgnoreRoute("{*all_app}", new { all_app = "app/(.*)?" }); // everything under the app dir
            routes.IgnoreRoute("favicon.ico");
            routes.IgnoreRoute("Files/{*pathInfo}");
            routes.IgnoreRoute("FormsBankFiles/{*pathInfo}");
            routes.IgnoreRoute("");

            routes.MapRoute(
                "ReactApp", // Route name
                "UI/{*pathInfo}", // URL with parameters
                defaults:new { controller = "UI", action = "Index", id = UrlParameter.Optional }
            );

            //search paging route
            routes.MapRoute(
                "Pager", // Route name
                "EFileTexasFilings/Page/{pageSize}/{pageNumber}/{searchTerm}", // URL with parameters
                new
                {
                    controller = "EFileTexasFilings",
                    action = "Page",
                    pageSize = "",
                    pageNumber = "",
                    searchTerm = ""
                } // Parameter defaults
            );

            routes.MapRoute(
                "Referrer", // Route name
                "{controller}/{action}/{id}/{referrerId}", // URL with parameters
                new
                {
                    controller = "Home",
                    action = "Index",
                    id = "",
                    referrerId = ""
                } // Parameter defaults
            );

            routes.MapRoute(
                "Other", // Route name
                "{controller}/{action}/{id}/{referrerId}/{otherId}", // URL with parameters
                new
                {
                    controller = "Home",
                    action = "Index",
                    id = "",
                    referrerId = "",
                    otherId = "",
                } // Parameter defaults
            );
        }

        protected void Application_Start()
        {
            Bootstrapper.Bootstrap();
            // FORCE INITIALIZATION: Access the factory here to force the 
            // expensive build so that the slow operation occurs before any
            // user request arrives.
            // ReSharper disable once PossibleNullReferenceException
            IoCUtility.MainContainer.GetInstance<ISessionFactory>();

            ModelBinders.Binders.Add(typeof(decimal?), new DecimalModelBinder());
            ModelBinders.Binders.Add(typeof(decimal), new DecimalModelBinder());
            ModelBinders.Binders.Add(typeof(List<decimal>), new ListOfDecimalModelBinder());
            ModelBinders.Binders.Add(typeof(int?), new IntModelBinder());
            ModelBinders.Binders.Add(typeof(int), new IntModelBinder());
            ModelBinders.Binders.Add(typeof(RavenControlNumber), new ControlNumberModelBinder());
            ModelBinders.Binders.DefaultBinder = new StringModelBinderWithHtmlValidation();
            ControllerBuilder.Current.SetControllerFactory(new ControllerFactory());
            RegisterRoutes(RouteTable.Routes);

            Configuration.PathUtility = IoCUtility.GetInstance<IPathUtility>();
            Configuration.ValidationMetaDataFactory = IoCUtility.GetInstance<IBusinessObjectPropertyMetaDataFactory>();

            var fileSystemService = new FileSystemService();
            var suitSystemMessageDirectory = PathUtility.SuitMessages;
// ReSharper disable once AssignNullToNotNullAttribute
            if (!fileSystemService.DirectoryExists(suitSystemMessageDirectory))
            {
// ReSharper disable once AssignNullToNotNullAttribute
                fileSystemService.CreateDirectory(suitSystemMessageDirectory);
            }

            var suitSystemLogsDirectory = PathUtility.SuitLogs;
// ReSharper disable once AssignNullToNotNullAttribute
            if (!fileSystemService.DirectoryExists(suitSystemLogsDirectory))
            {
// ReSharper disable once AssignNullToNotNullAttribute
                fileSystemService.CreateDirectory(suitSystemLogsDirectory);
            }

            IoCUtility.GetInstance<IMediator>().Send(new GetDataloadDirectory.Request()).Wait();

            if (EnvironmentExtensions.IsProductionServer())
            {
                var messageRepository = IoCUtility.GetInstance<IRavenDbMessageRepository>();
                messageRepository.Save(new CheckEFileTexasConfigurationRequest(), MessageSource.Suit, MessageTaskType.UpdateData, "system", MessagePriority.Lowest);
            }

            XmlConfigurator.Configure();
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            var ex = Server.GetLastError();
            var comparisonBody = ex.ToString();

            var hash = SendEmailAsync.GetHash(comparisonBody);
            // ReSharper disable once PossibleNullReferenceException
            using (var errorContainer = IoCUtility.MainContainer.GetNestedContainer())
            {
                try
                {
                    IoCUtility.SetNestedContainer(errorContainer);
                    var existing = IoCUtility.GetInstance<IRavenDbRepository>().Get<SentEmail>(hash);
                    if (!(existing is null))
                    {
                        return;
                    }

                    IoCUtility.GetInstance<IRavenDbSaveService>().Save(new SentEmail { Key = hash });

                    if (Environment.MachineName.Equals("suitwebprd", StringComparison.CurrentCultureIgnoreCase))
                    {
                        developerLogger.Info("Global.asax: " + ex.Message, ex);
                    }
                    else
                    {
                        developerLogger.Error("Global.asax: " + ex.Message, ex);
                    }
                }
                finally
                {
                    IoCUtility.SetNestedContainer(null);
                }
            }
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            // 1. Create the nested container from the main container
            // ReSharper disable once PossibleNullReferenceException
            var nestedContainer = IoCUtility.MainContainer.GetNestedContainer();
            IoCUtility.SetNestedContainer(nestedContainer);

            // 2. Store the container in the REQUEST-SPECIFIC item bag
            HttpContext.Current.Items[NestedContainerKey] = nestedContainer;

            if (EnvironmentExtensions.IsProgrammerBox())
            {
                var headerKeys = HttpContext.Current.Response.Headers.AllKeys.ToHashSet();
                if (!headerKeys.Contains("Access-Control-Allow-Origin"))
                {
                    var origin = IoCUtility.GetInstance<IMediator>().GetApplicationConfigurationSetting("Dev.ServerOrigin");
                    if (!string.IsNullOrEmpty(origin))
                    {
                        HttpContext.Current.Response.AddHeader("Access-Control-Allow-Origin", origin);
                    }
                }
                if (!headerKeys.Contains("Access-Control-Allow-Methods"))
                {
                    HttpContext.Current.Response.AddHeader("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
                }
                if (!headerKeys.Contains("Access-Control-Allow-Headers"))
                {
                    HttpContext.Current.Response.AddHeader("Access-Control-Allow-Headers", "Content-Type, Authorization");
                }
                if (HttpContext.Current.Request.HttpMethod == "OPTIONS")
                {
                    HttpContext.Current.Response.StatusCode = 200;
                    HttpContext.Current.Response.End();
                    return;
                }
            }

            if (Request.ContentType.Contains("application/json"))
            {
                Request.InputStream.Seek(0, SeekOrigin.Begin);
                var reader = new StreamReader(Request.InputStream);
                var json = reader.ReadToEnd();
                // Store the JSON data somewhere accessible
                HttpContext.Current.Items["PostedJson"] = json;
                Request.InputStream.Seek(0, SeekOrigin.Begin);
            }
        }

        protected void Application_EndRequest()
        {
            // DISPOSE the nested container.
            // This is a CRITICAL STEP. Disposing the container automatically
            // calls Dispose() on ALL HybridHttpOrThreadLocalScoped (and ContainerScoped)
            // dependencies it created, including ISession and IUnitOfWork.
            // 1. Retrieve the request-specific container
            var nestedContainer = HttpContext.Current.Items[NestedContainerKey] as StructureMap.IContainer;

            if (!(nestedContainer is null))
            {
                // 2. Dispose of the container specific to this request
                nestedContainer.Dispose();
                IoCUtility.SetNestedContainer(null);

                // (Optional but good practice) Remove it
                HttpContext.Current.Items.Remove(NestedContainerKey);
            }

            ThreadExtensions.ClearSessionKeys();

            var errors = Context.AllErrors;
            if (errors is null)
            {
                return;
            }

            var dateStr = DateTime.Now.DisplayAs_19760923_UNDERSCORE_211532();

            // Access the stored JSON data
            var json = HttpContext.Current.Items["PostedJson"] as string;
            if (!string.IsNullOrEmpty(json))
            {
                System.Diagnostics.Debug.WriteLine("Posted JSON: " + json);
                File.WriteAllText(Path.Combine(PathUtility.SuitLogs, dateStr + "_json.error.log"), json);
            }

            for (var index = 1; index < errors.Length; index++)
            {
                var error = errors[index];
                File.WriteAllText(Path.Combine(PathUtility.SuitLogs, dateStr + "_" + index + ".error.log"), error.ToString());
            }
        }

        // ReSharper disable once UnusedParameter.Local
        // ReSharper disable once UnusedMember.Local
        void ErrorMail_Filtering(object sender, ExceptionFilterEventArgs e)
        {
            // try to prevent Elmah from sending the same email N times
            var comparisonBody = e.Exception.ToString();

            var hash = SendEmailAsync.GetHash(comparisonBody);
            var existing = IoCUtility.GetInstance<IRavenDbRepository>().Get<SentEmail>(hash);
            if (!(existing is null))
            {
                // already sent this email content
                e.Dismiss();
            }
            else
            {
                IoCUtility.GetInstance<IRavenDbSaveService>().Save(new SentEmail { Key = hash });
            }
        }
    }
}