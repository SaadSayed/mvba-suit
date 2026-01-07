using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;

using JetBrains.Annotations;

using MvbaCore;

using MvbaMapper;

using SuitSystem.Accumail.Common.AccuMail;

namespace SuitSystem.Accumail
{
	[UsedImplicitly]
	[Serializable]
	public class AccuMail : IDisposable
	{
		private string _accumailDb;
		private int? _expirationDays;
		private static int _expirationDaysRequestCount;
		private bool _initialized;
		private bool _standardizeStreets;
		private bool _useAlias;
		private bool _useMixedCase;
		[NonSerialized]
		private Z4DllWrapper _z4Object;

        private bool _disposed;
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
                Close();
            }
            // Free unmanaged resources here if any
            _disposed = true;
        }
        ~AccuMail()
        {
            Dispose(false);
        }

        public void Close()
		{
			if (!(_z4Object is null))
			{
				_z4Object.Dispose();
				_z4Object = null;
				_expirationDays = 0;
			}
		}

		private static AccuMailedAddressWithDeliveryPointAndCheckDigit Convert(AccuMailedAddressWithDeliveryPointAndCheckDigit source)
		{
			var address = source.MapTo<AccuMailedAddressWithDeliveryPointAndCheckDigit>();
			address.CountyName = source.CountyName;
			return address;
		}

		public Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit[], Notification> GetAccuMailedAddressesWithDeliveryPointAndCheckDigit(AccuMailableAddress[] accuMailableAddresses, string accumailPath, string assemblyFile)
		{
			// ReSharper disable once ConditionIsAlwaysTrueOrFalse
			if (accuMailableAddresses is null || accuMailableAddresses.Length == 0)
			{
				throw new ArgumentException("Accumail received null or empty addresses");
			}

			return new Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit[], Notification>(accuMailableAddresses.Select(accuMailableAddress => GetAddressWithDeliveryPointAndCheckDigit(accuMailableAddress, accumailPath, assemblyFile)).ToArray(), Notification.Empty);
		}

		public Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit, Notification> GetAccuMailedAddressWithDeliveryPointAndCheckDigit(AccuMailableAddress accuMailableAddress, string accumailPath, string assemblyFile)
		{
			var accuMailedAddress = GetAddressWithDeliveryPointAndCheckDigit(accuMailableAddress, accumailPath, assemblyFile);
			return new Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit, Notification>(Convert(accuMailedAddress), Notification.Empty);
		}

		private AccuMailedAddressWithDeliveryPointAndCheckDigit GetAddressWithDeliveryPointAndCheckDigit(IAccuMailableAddress accuMailableAddress, string accumailPath, string assemblyFile)
		{

			var key = ToKey(accuMailableAddress);
			if (key == "")
			{
				return new AccuMailedAddressWithDeliveryPointAndCheckDigit
				{
					Name = accuMailableAddress.Name,
					Company = accuMailableAddress.Company,
					AccuMailReturnCode = 6
				};
			}

			if (string.IsNullOrEmpty(accuMailableAddress.Street))
			{
				// not enough info to accumail yet, just return what we received
				return new AccuMailedAddressWithDeliveryPointAndCheckDigit
				{
					Name = accuMailableAddress.Name,
					Company = accuMailableAddress.Company,
					Street = accuMailableAddress.Street,
					City = accuMailableAddress.City,
					State = accuMailableAddress.State,
					ZipCode = accuMailableAddress.ZipCode,
					ZipPlus = accuMailableAddress.ZipPlus,
					AccuMailReturnCode = 6
				};
			}

            try
            {
                var lookUpAddress = LookUpAddressWithDeliveryPointAndCheckDigit(accuMailableAddress.Street, accuMailableAddress.City, accuMailableAddress.State, accuMailableAddress.ZipCode, accumailPath, assemblyFile);
                if (!lookUpAddress.IsValid ||
                    lookUpAddress.Street != accuMailableAddress.Street ||
                    lookUpAddress.City != accuMailableAddress.City ||
                    lookUpAddress.State != accuMailableAddress.State ||
                    lookUpAddress.ZipCode != accuMailableAddress.ZipCode)
                {
                    for (var i = 0; i < 3; i++)
                    {
                        var result = LookUpAddressWithDeliveryPointAndCheckDigit(lookUpAddress.Street, lookUpAddress.City, lookUpAddress.State, lookUpAddress.ZipCode, accumailPath, assemblyFile);
                        if (result.IsValid &&
                            result.Street == lookUpAddress.Street &&
                            result.City == lookUpAddress.City &&
                            result.State == lookUpAddress.State &&
                            result.ZipCode == lookUpAddress.ZipCode)
                        {
                            lookUpAddress = result;
                            break;
                        }

                        lookUpAddress = result;
                    }
                }

                var addressToReturn = lookUpAddress;
// ReSharper disable PossibleNullReferenceException
                addressToReturn.Name = accuMailableAddress.Name;
// ReSharper restore PossibleNullReferenceException
                addressToReturn.Company = accuMailableAddress.Company;

                return addressToReturn;
            }
#pragma warning disable CS0168 // Variable is declared but never used
            catch (Exception _)
#pragma warning restore CS0168 // Variable is declared but never used
            {
                var expirationDays = GetExpirationDays(accumailPath, assemblyFile);
                if (expirationDays is null || expirationDays <= 0 || expirationDays > 365)
                {
                    throw new ArgumentException($"Accumail is expired - expirationDays = {expirationDays} in {nameof(GetAddressWithDeliveryPointAndCheckDigit)}.");
                }

                return accuMailableAddress.MapTo<AccuMailedAddressWithDeliveryPointAndCheckDigit>();
            }
		}

		public int? GetExpirationDays(string accumailPath, string assemblyFile)
		{
			if (_z4Object is null ||
			    _expirationDaysRequestCount == 0 ||
			    _expirationDays < 2 && _expirationDaysRequestCount % 100 == 0)
			{
				GetZ4Object(accumailPath, assemblyFile);
				if (!(_z4Object is null))
				{
					_expirationDays = _z4Object.GetExpirationDays(_accumailDb);
					_expirationDaysRequestCount++;
				}
			}
			
			return _expirationDays;
		}

		[SuppressMessage("ReSharper", "StringLiteralTypo")]
		private Z4DllWrapper GetZ4Object(string accumailPath, string assemblyFile)
		{
			if (!(_z4Object is null))
			{
				return _z4Object;
			}

			if (!_initialized)
			{
				_useAlias = false;
				_standardizeStreets = true;
				_useMixedCase = true;

				_accumailDb = "National";
				_initialized = true;
			}

			try
			{
				_z4Object = CreateZ4Object(accumailPath, assemblyFile);

				if (_z4Object.Open(_accumailDb))
				{
					_z4Object.Settings("STANDARD", _standardizeStreets);
					_z4Object.Settings("USEALIAS", _useAlias);
					_z4Object.Settings("MIXED", _useMixedCase);
				}
				else
				{
					_z4Object = null;
				}
			}
#pragma warning disable 168
			catch (Exception exception)
#pragma warning restore 168
			{
				_z4Object = null;
				throw;
			}

			return _z4Object;
		}

		private static Z4DllWrapper CreateZ4Object(string accumailPath, string assemblyFileName)
		{
			// if this throws: Could not load file or assembly 'Z4DLL64_NET4.z64dll
			// you probably need to install the latest version of the Visual Studio c++ redistributable for 64bit
			//
			// As of 5/15/2025, it is available here:
			// https://learn.microsoft.com/en-us/cpp/windows/latest-supported-vc-redist?view=msvc-170
			//
			// but that will probably not be an evergreen link. I did a web search for visual c++ redistributable download
			//
			// If the problem is that it is trying to call the 'Z4DLL32_NET4.z32dll, then you need to modify the application
			// pool for the iMPACT website to disable "Allow 32-bit Applications" in IIS.

			try
			{
				var types = Assembly.LoadFile(assemblyFileName).GetTypes();
				var type = types.First(t => t.Name == "Z4DLL");
				var settingType = types.First(x => x.FullName == type.FullName + "+Setting");
				var fieldType = types.First(x => x.FullName == type.FullName + "+Field");
				var z4DllWrapper = new Z4DllWrapper(Activator.CreateInstance(
						type,
						accumailPath),
					settingType,
					fieldType);
				return z4DllWrapper;
			}
			catch (FileNotFoundException innerException)
			{
				if (!File.Exists(assemblyFileName))
				{
					throw new ApplicationException($"Accumail calling assembly does not exist: {assemblyFileName}", innerException);
				}

				throw new ApplicationException($"Unable to load Accumail assembly {assemblyFileName}. Accumail requires the Visual Studio 2010 C++ Redistributable. That has been the problem in the past when it could not launch Accumail.", innerException);
			}
		}

		[NotNull]
		private AccuMailedAddressWithDeliveryPointAndCheckDigit LookUpAddressWithDeliveryPointAndCheckDigit([CanBeNull] string street, [CanBeNull] string city, [CanBeNull] string state, [CanBeNull] string zipCode, string accumailPath, string assemblyFile)
		{
			var inputAddress = new InputAddress
			{
				Street = street ?? "",
				City = city ?? "",
				State = state ?? "",
				Zip = zipCode ?? ""
			};
			var result = LookupRecord(inputAddress, accumailPath, assemblyFile);

			var deliveryPointCode = result.Dpb ?? "";
            // ReSharper disable UseObjectOrCollectionInitializer
            var accumailedAddress = new AccuMailedAddressWithDeliveryPointAndCheckDigit();
            accumailedAddress.Street = result.Street ?? "";
            accumailedAddress.City = result.City ?? "";
            accumailedAddress.State = result.State ?? "";
            accumailedAddress.ZipCode = result.Zip ?? "";
            accumailedAddress.ZipPlus = result.Plus4 ?? "";
            accumailedAddress.CountyName = result.CountyName ?? "";
            accumailedAddress.DeliveryPoint = string.IsNullOrEmpty(result.Plus4) || string.IsNullOrEmpty(deliveryPointCode) ? null : deliveryPointCode.Length <= 2 ? deliveryPointCode : deliveryPointCode.Substring(0, 2).PadLeft(3, '0');
            accumailedAddress.CheckDigit = string.IsNullOrEmpty(result.Plus4) || string.IsNullOrEmpty(deliveryPointCode) || deliveryPointCode.Length < 3 ? null : deliveryPointCode.Substring(2, 1);
            accumailedAddress.AccuMailReturnCode = result.Result;
            // ReSharper restore UseObjectOrCollectionInitializer

            return accumailedAddress;
		}

		[SuppressMessage("ReSharper", "StringLiteralTypo")]
		[NotNull]
		private OutputAddress LookupRecord(InputAddress inputAddress, string accumailPath, string assemblyFile)
		{
			var z4Object = GetZ4Object(accumailPath, assemblyFile);
			if (z4Object is null)
			{
				return new OutputAddress();
			}
			z4Object.PutField("COMPANY", "");
			z4Object.PutField("STREET", "");
			z4Object.PutField("SUITE", "");
			z4Object.PutField("STREET2", "");
			z4Object.PutField("URB", "");
			z4Object.PutField("CITY", "");
			z4Object.PutField("STATE", "");
			z4Object.PutField("ZIP", "");
			z4Object.PutField("ZIP4", "");
			z4Object.PutField("HOUSENUM", "");
			z4Object.PutField("PREDIR", "");
			z4Object.PutField("STREETNAME", "");
			z4Object.PutField("POSTDIR", "");
			z4Object.PutField("SUFFIX", "");
			z4Object.PutField("SUD", "");
			z4Object.PutField("UNITNUM", "");
			z4Object.PutField("PMB", "");
			z4Object.PutField("LEFTOVERS", "");
			z4Object.PutField("DPBC", "");
			z4Object.PutField("CRRT", "");
			z4Object.PutField("LOT", "");
			z4Object.PutField("LOT_DIR", "");
			z4Object.PutField("COUNTYNUM", "");
			z4Object.PutField("COUNTYNAME", "");
			z4Object.PutField("CONGRESS_DIST", "");
			z4Object.PutField("LACS", "");
			z4Object.PutField("DPV", "");
			z4Object.PutField("DPVFOOTNOTES", "");
			z4Object.PutField("RDI", "");
			z4Object.PutField("CORRECTIONS", "");

			z4Object.PutField("STREET", inputAddress.Street);
			z4Object.PutField("CITY", inputAddress.City);
			z4Object.PutField("STATE", inputAddress.State);
			z4Object.PutField("ZIP", inputAddress.Zip);

			OutputAddress output;
			if (z4Object.Lookup())
			{
				output = new OutputAddress
				{
					Street = z4Object.GetField("STREET"),
					City = z4Object.GetField("CITY"),
					State = z4Object.GetField("STATE"),
					Zip = z4Object.GetField("ZIP"),
					Plus4 = z4Object.GetField("ZIP4"),
					CountyName = z4Object.GetField("COUNTYNAME"),
					Dpb = z4Object.GetField("DPBC"),
					Result = z4Object.GetErrorNum()
				};
			}
			else
			{
				output = new OutputAddress
				{
					Street = inputAddress.Street,
					City = inputAddress.City,
					State = inputAddress.State,
					Zip = inputAddress.Zip,
					Result = z4Object.GetErrorNum()
				};
			}

			return output;
		}

		private static string ToKey(IAccuMailableAddress accuMailableAddress)
		{
			var key = new[]
			{
				accuMailableAddress.Street ?? "",
				accuMailableAddress.City ?? "",
				accuMailableAddress.State ?? "",
				accuMailableAddress.ZipCode ?? ""
            }.Join("");

			return key;
		}
	}
}