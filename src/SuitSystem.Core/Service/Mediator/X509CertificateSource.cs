using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Extensions;

using TexasCourtFiling;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public class X509CertificateSourceFromKeyStore : IX509CertificateSource
	{
		private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

		private X509Certificate2 _certificate;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public X509CertificateSourceFromKeyStore(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public X509Certificate2 Certificate
		{
			get
			{
				if (_certificate is null)
				{
					var keyStoreSubjectName = _mediator.GetApplicationConfigurationSetting("sslKeyStore.SubjectName");
					if (string.IsNullOrEmpty(keyStoreSubjectName))
					{
						efileErrorsLogger.Error("sslKeyStore.SubjectName" + " is not defined in the config file.");
					}

					_certificate = LoadCertificateFromStore(keyStoreSubjectName);
				}
				return _certificate;
			}
		}

		private static X509Certificate2 LoadCertificateFromStore(string subjectName)
		{
			// Open the Certificates (Local Computer) --> Personal certificate store
			var store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
			store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);

			// Find a particular certificate by Subject Name
			var certificate = store.Certificates.Find(X509FindType.FindBySubjectName, subjectName, false).OfType<X509Certificate2>().FirstOrDefault();

			// Close the certificate store
			store.Close();

			return certificate;
		}
	}

	[UsedImplicitly]
	public class X509CertificateSourceFromFile : IX509CertificateSource, IDisposable
	{
		private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

		private X509Certificate2 _certificate;
		private readonly IMediator _mediator;
        private bool _disposed;

        [System.Diagnostics.DebuggerStepThrough]
		public X509CertificateSourceFromFile(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public X509Certificate2 Certificate
		{
			get
			{
                if (_disposed)
                {
                    throw new ObjectDisposedException(nameof(X509CertificateSourceFromFile));
                }
                if (_certificate is null)
				{
					var sslCertificateFilePath = _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.eFileTexas.SslKeyFilePath);
					if (string.IsNullOrEmpty(sslCertificateFilePath))
					{
						efileErrorsLogger.Error(ApplicationConfigurationKeys.eFileTexas.SslKeyFilePath + " is not defined in the config file.");
					}

					var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
					// ReSharper disable AssignNullToNotNullAttribute
					var baseDirPath = Path.Combine(baseDirectory, sslCertificateFilePath);
					var binDirPath = Path.Combine(Path.Combine(baseDirectory, "bin"), sslCertificateFilePath);
					// ReSharper restore AssignNullToNotNullAttribute
					sslCertificateFilePath = _mediator.FileExists(baseDirPath) ? baseDirPath : binDirPath;
					var sslPassword = _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.eFileTexas.SslKeyFilePassword);
					if (string.IsNullOrEmpty(sslPassword))
					{
						efileErrorsLogger.Error(ApplicationConfigurationKeys.eFileTexas.SslKeyFilePassword + " is not defined in the config file.");
					}
					_certificate = new X509Certificate2(sslCertificateFilePath, sslPassword);
				}
				return _certificate;
			}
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
                _certificate?.Dispose();
            }
            // Free unmanaged resources here if any
            _disposed = true;
        }
        ~X509CertificateSourceFromFile()
        {
            Dispose(false);
        }
    }
}