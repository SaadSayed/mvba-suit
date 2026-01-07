using System;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore.ApplicationConfiguration;

using NHibernate;

using StructureMap;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;

using PathUtility = SuitSystem.Core.Utilities.PathUtility;

namespace SuitSystem.MessageProcessor
{
	[UsedImplicitly]
	internal class Program
	{
        // ReSharper disable once PossibleNullReferenceException
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

		private static void Main(string[] args)
		{
			try
			{
				var uninstalling = args.Length > 0 && args.Any(x => x == "uninstall");
				var iocInitialized = false;
				IContainer container = null;
                if (!uninstalling)
				{
					Console.WriteLine("Bootstrapping StructureMap");
					container = Bootstrapper.Bootstrap();
                    // FORCE INITIALIZATION: Access the factory here to force the 
                    // expensive build so that the slow operation occurs before any
                    // user request arrives.
                    // ReSharper disable once PossibleNullReferenceException
                    IoCUtility.MainContainer.GetInstance<ISessionFactory>();

                    iocInitialized = true;

					if (EnvironmentExtensions.IsProgrammerBox())
					{
						try
						{
							IoCUtility.AssertConfigurationIsValid();
						}
#pragma warning disable 168
						catch (Exception exception)
#pragma warning restore 168
						{

							log.Error(exception.Message);
						}
					}
				}
				var applicationConfigurationSettingProvider = new ApplicationConfigurationSettingProvider();
                var appBase = applicationConfigurationSettingProvider.GetSetting(Core.Common.Constants.ApplicationConfigurationKeys.SuitSystem.AppBase);

                var sourcePath = PathUtility.TryFindSubDir(appBase, "SuitSystem.Messages");
				var serviceName = applicationConfigurationSettingProvider.GetSetting(Core.Common.Constants.ApplicationConfigurationKeys.MessageProcessor.ServiceName);
				var displayName = applicationConfigurationSettingProvider.GetSetting(Core.Common.Constants.ApplicationConfigurationKeys.MessageProcessor.DisplayName);
				var runAsUsername = applicationConfigurationSettingProvider.GetSetting(Core.Common.Constants.ApplicationConfigurationKeys.MessageProcessor.RunAsUsername);
				var runAsPassword = applicationConfigurationSettingProvider.GetSetting(Core.Common.Constants.ApplicationConfigurationKeys.MessageProcessor.RunAsPassword);
				var launcher = uninstalling
					? new TopShelfLauncher(null)
					: container.GetInstance<ITopShelfLauncher>();
				if (sourcePath is null)
				{
					throw new ApplicationException("Unable to find the SuitMessages folder. So, I can not install or uninstall the message processor.");
				}
				launcher.Launch(sourcePath, serviceName, displayName, runAsUsername, runAsPassword, args, iocInitialized);
			}
			catch (Exception exception)
			{
				log.Error(" caught exception launching message processor", exception);
				throw;
			}
		}
	}
}