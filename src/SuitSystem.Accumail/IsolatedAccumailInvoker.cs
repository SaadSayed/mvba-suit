using System;
using System.IO;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;

using MvbaCore;

using SuitSystem.Accumail.Common.AccuMail;

namespace SuitSystem.Accumail
{
	[Serializable]
	public class IsolatedAccumailInvoker : IDisposable
	{
		[NonSerialized]
		private readonly AppDomain _isolatedDomain;
		private AccuMail _accumail;
        private bool _disposed;

        public IsolatedAccumailInvoker()
		{
			var info = new AppDomainSetup
			{
				ApplicationBase = AppDomain.CurrentDomain.BaseDirectory,
				PrivateBinPath = AppDomain.CurrentDomain.RelativeSearchPath
			};
			var friendlyName = Guid.NewGuid().ToString();
			var grantSet = new PermissionSet(PermissionState.Unrestricted);
			var executingAssembly = Assembly.GetExecutingAssembly();
			_isolatedDomain = AppDomain.CreateDomain(friendlyName, AppDomain.CurrentDomain.Evidence, info, grantSet, CreateStrongName(executingAssembly));
			_isolatedDomain.Load(executingAssembly.FullName);
			// ReSharper disable once AssignNullToNotNullAttribute
			_accumail = (AccuMail)Activator.CreateInstance(_isolatedDomain, executingAssembly.FullName, typeof(AccuMail).FullName).Unwrap();
		}

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this); // Prevent finalizer from running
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
                if (!(_accumail is null))
                {
                    _accumail.Close();
                    _accumail = null;
                }
            }
            
            // Dispose unmanaged resources

            try
            {
                if (!(_isolatedDomain is null))
                {
                    AppDomain.Unload(_isolatedDomain);
                }
            }
#pragma warning disable CS0168 // Variable is declared but never used
            catch (CannotUnloadAppDomainException _)
#pragma warning restore CS0168 // Variable is declared but never used
            {
                // Console.Error.WriteLine($"Failed to unload AppDomain: {ex.Message}");
            }
            _disposed = true;
        }
        ~IsolatedAccumailInvoker()
        {
            Dispose(false);
        }

        private static StrongName CreateStrongName(Assembly assembly)
		{
			new FileIOPermission(PermissionState.None)
			{
				AllLocalFiles = FileIOPermissionAccess.PathDiscovery
			}.Assert();
			var name = assembly.GetName();
			CodeAccessPermission.RevertAssert();
			return new StrongName(new StrongNamePublicKeyBlob(name.GetPublicKey()), name.Name, name.Version);
		}

		public Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit[], Notification> GetAccuMailedAddressesWithDeliveryPointAndCheckDigit(AccuMailableAddress[] accuMailableAddresses, string accumailPath)
		{
			try
			{
				var result = _accumail.GetAccuMailedAddressesWithDeliveryPointAndCheckDigit(accuMailableAddresses, accumailPath, GetAccuMailAssemblyName());
				return result;
			}
			finally
			{
				// _accumail.Close();
			}
		}

		public Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit, Notification> GetAccuMailedAddressWithDeliveryPointAndCheckDigit(AccuMailableAddress accuMailableAddress, string accumailPath)
		{
            try
            {
                var result = _accumail.GetAccuMailedAddressWithDeliveryPointAndCheckDigit(accuMailableAddress, accumailPath, GetAccuMailAssemblyName());
                return result;
            }
			finally
			{
				// _accumail.Close();
			}
		}

		public int? GetExpirationDays(string accumailPath)
		{
			try
			{
				var result = _accumail.GetExpirationDays(accumailPath, GetAccuMailAssemblyName());
				return result;
			}
			finally
			{
				// _accumail.Close();
			}
		}

		private static string GetAccuMailAssemblyName()
		{
			var appBinDir = AssemblyDirectory;
			var assemblyName = Environment.Is64BitProcess ? "Z4DLL64_NET4.x64dll" : "Z4DLL32_NET4.x32dll";
			return Path.Combine(appBinDir, assemblyName);
		}

		private static string AssemblyDirectory
		{
			get
			{
				var codeBase = Assembly.GetExecutingAssembly().CodeBase;
				var uri = new UriBuilder(codeBase);
				var path = Uri.UnescapeDataString(uri.Path);
				return Path.GetDirectoryName(path);
			}
		}
	}
}