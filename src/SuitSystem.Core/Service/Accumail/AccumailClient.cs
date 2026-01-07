using System;
using System.IO;

using JetBrains.Annotations;

using MvbaCore;
using MvbaCore.ApplicationConfiguration;
using MvbaCore.Services;

using SuitSystem.Accumail;
using SuitSystem.Accumail.Common.AccuMail;

namespace SuitSystem.Core.Service.Accumail
{
	public interface IAccumailClient
	{
        Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit[], Notification> GetAccuMailedAddressesWithDeliveryPointAndCheckDigit(AccuMailableAddress[] accuMailableAddresses);
        Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit, Notification> GetAccuMailedAddressWithDeliveryPointAndCheckDigit([NotNull] AccuMailableAddress accuMailableAddress);
		DateTime GetExpirationDate();
	}

	[UsedImplicitly]
	public class AccumailClient : IAccumailClient, IDisposable
	{
		private readonly IApplicationConfigurationSettingProvider _applicationConfigurationSettingProvider;
		private readonly ISystemService _systemService;
        private IsolatedAccumailInvoker _invoker;
        private bool _disposed;

        [System.Diagnostics.DebuggerStepThrough]
		public AccumailClient(
			IApplicationConfigurationSettingProvider applicationConfigurationSettingProvider, 
			ISystemService systemService)
		{
			_applicationConfigurationSettingProvider = applicationConfigurationSettingProvider;
			_systemService = systemService;
        }

		
		public Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit[], Notification> GetAccuMailedAddressesWithDeliveryPointAndCheckDigit(AccuMailableAddress[] accuMailableAddresses)
		{
			var accumailPath = GetAccumailPath();
			return GetInvoker().GetAccuMailedAddressesWithDeliveryPointAndCheckDigit(accuMailableAddresses, accumailPath);
		}

		private string GetAccumailPath()
		{
			var accumailPath = _applicationConfigurationSettingProvider.GetSetting(SuitSystem.Accumail.Common.Constants.ApplicationConfigurationKeys.AccuMail.AccuMailDir);
			if (!Directory.Exists(accumailPath))
			{
				throw new Exception("AccuMail path '" + accumailPath + "' referenced in .config setting AccuMailDir does not exist!");
			}

			return accumailPath;
		}

		public Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit, Notification> GetAccuMailedAddressWithDeliveryPointAndCheckDigit(AccuMailableAddress accuMailableAddress)
		{
			var accumailPath = GetAccumailPath();
			return GetInvoker().GetAccuMailedAddressWithDeliveryPointAndCheckDigit(accuMailableAddress, accumailPath);
		}

		public DateTime GetExpirationDate()
		{
			var currentDateTime = _systemService.CurrentDateTime;
			var expirationDate = currentDateTime;
			var accumailPath = GetAccumailPath();
			var expirationDays = GetInvoker().GetExpirationDays(accumailPath);
            if (expirationDays.HasValue)
			{
				expirationDate = currentDateTime.AddDays(expirationDays.Value);
			}
			return expirationDate;
		}

        private IsolatedAccumailInvoker GetInvoker()
        {
            return _invoker ?? (_invoker = new IsolatedAccumailInvoker());
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this); // is called to prevent the finalizer from running if disposal is already handled.
        }
        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }
            if (disposing)
            {
                // Dispose managed resources
                if (!(_invoker is null))
                {
                    _invoker.Dispose();
                    _invoker = null;
                }
            }
            // Free unmanaged resources here if any
            _disposed = true;
        }
        ~AccumailClient()
        {
            // ensures unmanaged resources are cleaned up if Dispose is not explicitly called.
            Dispose(false);
        }
    }
}