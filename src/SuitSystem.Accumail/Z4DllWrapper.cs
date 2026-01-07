using System;
using System.Linq;
using System.Reflection;

namespace SuitSystem.Accumail
{
	public class Z4DllWrapper : IDisposable
	{
		private readonly Type _fieldType;
		private readonly Type _settingType;
		private MethodInfo _getErrorNumFunction;
		private MethodInfo _getExpirationDaysFunction;
		private MethodInfo _getFieldFunction;
		private MethodInfo _lookupFunction;
		private MethodInfo _putFieldFunction;
		private MethodInfo _settingsFunction;
		private object _z4dll;
		private bool _disposed;

		public Z4DllWrapper(object z4dll, Type settingType, Type fieldType)
		{
			_z4dll = z4dll;
			_settingType = settingType;
			_fieldType = fieldType;
		}

		// Reference:
		// https://docs.microsoft.com/en-us/dotnet/api/system.idisposable.dispose?view=net-5.0
		// Do not make this method virtual.
		// A derived class should not be able to override this method.
		public void Dispose()
		{
			Dispose(true);
			// This object will be cleaned up by the Dispose method.
			// Therefore, you should call GC.SuppressFinalize to
			// take this object off the finalization queue
			// and prevent finalization code for this object
			// from executing a second time.
			GC.SuppressFinalize(this);
		}

		// Dispose(bool disposing) executes in two distinct scenarios.
		// If disposing equals true, the method has been called directly
		// or indirectly by a user's code. Managed and unmanaged resources
		// can be disposed.
		// If disposing equals false, the method has been called by the
		// runtime from inside the finalizer and you should not reference
		// other objects. Only unmanaged resources can be disposed.
		protected virtual void Dispose(bool disposing)
		{
			// Check to see if Dispose has already been called.
			if (!_disposed)
			{
				// If disposing equals true, dispose all managed
				// and unmanaged resources.
				if (disposing)
				{
					// Dispose managed resources.
					var f = _z4dll.GetType().GetMethod("Dispose");
					// ReSharper disable once PossibleNullReferenceException
					f.Invoke(_z4dll, null);
					_z4dll = null;
				}

				// Call the appropriate methods to clean up
				// unmanaged resources here.
				// If disposing is false,
				// only the following code is executed.

				// Note disposing has been done.
				_disposed = true;
			}
		}

		public int GetErrorNum()
		{
			if (_getErrorNumFunction is null)
			{
				_getErrorNumFunction = _z4dll.GetType().GetMethod("GetErrorNum");
			}

			// ReSharper disable once PossibleNullReferenceException
			return (int)_getErrorNumFunction.Invoke(_z4dll, null);
		}

		public int GetExpirationDays(string accumailDb)
		{
			if (_getExpirationDaysFunction is null)
			{
				_getExpirationDaysFunction = _z4dll.GetType().GetMethod("GetExpirationDays");
			}

			// ReSharper disable once PossibleNullReferenceException
			return (int)_getExpirationDaysFunction.Invoke(_z4dll, new object[] { accumailDb });
		}

		public string GetField(string fieldName)
		{
			var fieldValue = GetFieldEnumValueGivenName(fieldName);
			if (_getFieldFunction is null)
			{
				_getFieldFunction = _z4dll.GetType().GetMethod("GetField");
			}

			// ReSharper disable once PossibleNullReferenceException
			return (string)_getFieldFunction.Invoke(_z4dll, new[] { fieldValue });
		}

		private object GetFieldEnumValueGivenName(string fieldName)
		{
			var value = Enum.Parse(_fieldType, fieldName);
			return value;
		}

		private object GetSettingEnumValueGivenName(string settingName)
		{
			var value = Enum.Parse(_settingType, settingName);
			return value;
		}

		public bool Lookup()
		{
			if (_lookupFunction is null)
			{
				_lookupFunction = _z4dll.GetType().GetMethod("Lookup");
			}

			// ReSharper disable once PossibleNullReferenceException
			return (bool)_lookupFunction.Invoke(_z4dll, null);
		}

		public bool Open(string accumailDb)
		{
			var f = _z4dll.GetType().GetMethod("Open");
			// ReSharper disable once PossibleNullReferenceException
			return (bool)f.Invoke(_z4dll, new object[] { accumailDb });
		}

		public void PutField(string fieldName, string value)
		{
			var fieldValue = GetFieldEnumValueGivenName(fieldName);
			if (_putFieldFunction is null)
            {
                var options = _z4dll.GetType().GetMethods().Where(x => x.Name == "PutField").ToList();
                if (options.Count == 1)
                {
                    _putFieldFunction = options[0];
                }
                else
                {
                    _putFieldFunction = options.First(x=>x.GetParameters().Length == 2); // key and value
                }
            }

			// ReSharper disable once PossibleNullReferenceException
			_putFieldFunction.Invoke(_z4dll, new[] { fieldValue, value });
		}

		public void Settings(string settingName, bool value)
		{
			var settingValue = Convert.ChangeType(GetSettingEnumValueGivenName(settingName), _settingType);
			if (_settingsFunction is null)
			{
				_settingsFunction = _z4dll.GetType().GetMethod("Settings");
			}

			// ReSharper disable once PossibleNullReferenceException
			_settingsFunction.Invoke(_z4dll, new[] { settingValue, value });
		}
	}
}