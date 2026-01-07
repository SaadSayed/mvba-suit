using System;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MvbaCore;
using MvbaCore.ApplicationConfiguration;

using MvbaMapper;

using SuitSystem.Accumail.Common.AccuMail;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Core.Service.Accumail
{
	public interface IAccumailService
	{
		Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit,Notification> GetAccumailedAddress(AccuMailableAddress address);
        Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit[], Notification> GetAccumailedAddresses(AccuMailableAddress[] addresses);
		DateTime? GetExpirationDate();
	}

	[UsedImplicitly]
	public class AccumailService : IAccumailService
	{
// ReSharper disable once InconsistentNaming
		private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
		private readonly IAccumailClient _accuMail;
		private readonly IApplicationConfigurationSettingProvider _applicationConfigurationSettingProvider;

		[System.Diagnostics.DebuggerStepThrough]
		public AccumailService(
			IAccumailClient accuMail,
			IApplicationConfigurationSettingProvider applicationConfigurationSettingProvider)
		{
			_accuMail = accuMail;
			_applicationConfigurationSettingProvider = applicationConfigurationSettingProvider;
		}

		public Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit, Notification> GetAccumailedAddress(AccuMailableAddress address)
		{
			var setting = _applicationConfigurationSettingProvider.GetSettingAsBool(SuitSystem.Accumail.Common.Constants.ApplicationConfigurationKeys.AccuMail.AccumailEnabled);
			if (!setting)
			{
				return new Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit, Notification>(null, Notification.WarningFor("Accumail is currently unavailable."));
			}
            Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit, Notification> accumailedAddress;
			try
			{
				accumailedAddress = _accuMail.GetAccuMailedAddressWithDeliveryPointAndCheckDigit(address);

				if (accumailedAddress.Item2.IsValid)
				{
					return accumailedAddress;
				}
			}
			catch (Exception exception)
			{
				aeridyAndDevLogger.Error("Error accumailing address " + JsonReaderWriter.SerializeForWebRequest(address) + " -- " + exception.Message+Environment.NewLine+Environment.NewLine+exception.StackTrace);
                if (exception.Message.StartsWith("Accumail is expired"))
                {
                    return new Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit, Notification>(null, Notification.ErrorFor("Unable to accumail addresses at this time - accumail is expired."));
                }
				throw new Exception("Unable to accumail addresses at this time.");
			}
			aeridyAndDevLogger.Error("Error accumailing multiple address -- " + accumailedAddress.Item2.ErrorsAndWarnings);
			throw new Exception("Error accumailing multiple address -- " + accumailedAddress.Item2.ErrorsAndWarnings);
		}

		public Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit[], Notification> GetAccumailedAddresses(AccuMailableAddress[] addresses)
		{
			var accumailEnabled = _applicationConfigurationSettingProvider.GetSettingAsBool(SuitSystem.Accumail.Common.Constants.ApplicationConfigurationKeys.AccuMail.AccumailEnabled);
			if (!accumailEnabled)
			{
				return new Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit[], Notification>(addresses.Select(x => x.MapTo<AccuMailedAddressWithDeliveryPointAndCheckDigit>()).ToArray(), Notification.Empty);
			}

            Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit[], Notification> accumailedAddresses;
			try
			{
				accumailedAddresses = _accuMail.GetAccuMailedAddressesWithDeliveryPointAndCheckDigit(addresses);
				if (accumailedAddresses.Item2.IsValid)
				{
					return accumailedAddresses;
				}
			}
			catch (Exception exception)
			{
				aeridyAndDevLogger.Error("Error accumailing multiple addresses -- " + exception.Message);
				throw new Exception("Unable to accumail addresses at this time.");
			}
			aeridyAndDevLogger.Error("Error accumailing multiple addresses -- " + accumailedAddresses.Item2.ErrorsAndWarnings);
			throw new Exception("Error accumailing multiple addresses -- " + accumailedAddresses.Item2.ErrorsAndWarnings);
		}

        [CanBeNull]
        public DateTime? GetExpirationDate()
		{
			var setting = _applicationConfigurationSettingProvider.GetSettingAsBool(SuitSystem.Accumail.Common.Constants.ApplicationConfigurationKeys.AccuMail.AccumailEnabled);
			if (!setting)
			{
				return null;
			}
			try
			{
				var expirationDate = _accuMail.GetExpirationDate();
				return expirationDate;
			}
			catch (Exception exception)
			{
				aeridyAndDevLogger.Error("Error getting Accumail expiration date.", exception);
				throw new ApplicationException("Unable to determine Accumail expiration at this time. Developers have been notified.");
			}
		}
	}
}