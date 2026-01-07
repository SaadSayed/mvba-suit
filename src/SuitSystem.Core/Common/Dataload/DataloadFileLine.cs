using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Collections;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Common.Dataload
{
	public class DataloadFileLine
	{
		public int LineNumber { get; }
		public int Length => OriginalString.Length;
		public string OriginalString { get; }
		private readonly Func<string, FileColumnDefinition> _getFieldDefinition;
        [CanBeNull]
		private readonly string[] _fieldValues;

		public DataloadFileLine(string originalString, int lineNumber, Func<string,FileColumnDefinition> getFieldDefinition, string[] fieldValues = null)
		{
			LineNumber = lineNumber + 1; // visual line number
			OriginalString = originalString;
			_getFieldDefinition = getFieldDefinition;
			_fieldValues = fieldValues;
		}

		public DataloadFileFieldValue GetValue(string fieldName, bool trim = true)
		{
			return GetValueInternal(fieldName, true, trim).Item1;
		}

		private Tuple<DataloadFileFieldValue,Notification> GetValueInternal(string fieldName, bool setFieldUsed, bool trim)
		{
            var fileColumnDefinition = _getFieldDefinition(fieldName);
            if (fileColumnDefinition is null)
            {
                return new Tuple<DataloadFileFieldValue, Notification>(new DataloadFileFieldValue("", 0, DataColumnContentType.String), Notification.Empty);
            }
            return GetValueInternal(fileColumnDefinition, setFieldUsed, trim);
        }
		public DataloadFileFieldValue GetValue([NotNull] FileColumnDefinition fileColumnDefinition, bool verifying, bool trim = true)
		{
			return GetValueInternal(fileColumnDefinition, !verifying, trim).Item1;
		}

		private Tuple<DataloadFileFieldValue, Notification> GetValueInternal([NotNull] FileColumnDefinition fileColumnDefinition, bool setFieldUsed, bool trim)
		{
			var fieldName = fileColumnDefinition.Key;
			var lookupKey = fieldName+trim;
			var dataloadFileFieldValue = GetValueInternal(fileColumnDefinition, setFieldUsed, trim, lookupKey);
            return dataloadFileFieldValue;
        }

        private Tuple<DataloadFileFieldValue, Notification> GetValueInternal(FileColumnDefinition fileColumnDefinition, bool setFieldUsed, bool trim, string lookupKey)
        {
            if (setFieldUsed && !fileColumnDefinition.IsUsed)
            {
                fileColumnDefinition.IsUsed = true;
            }

            // Now, get the cross-line cache from SessionStorage.
            var cleanedFieldValueCaches = nameof(DataloadFileLine).TryGetFromSessionStorage(() => new Dictionary<string, LruCache<string, string>>());
            if (!cleanedFieldValueCaches.TryGetValue(lookupKey, out var cleanedFieldValueCache))
            {
                cleanedFieldValueCache = cleanedFieldValueCaches[lookupKey] = new LruCache<string, string>(100);
            }

            // Check the cross-line cache for the raw value before doing any work.
            // We get the raw value and use it as a cache key.
            string rawValue;
            if (!fileColumnDefinition.IsDelimitedField)
            {
                if (OriginalString.Length >= fileColumnDefinition.ZeroBasedStartingColumn + fileColumnDefinition.Length)
                {
                    rawValue = OriginalString.Substring(fileColumnDefinition.ZeroBasedStartingColumn, fileColumnDefinition.Length);
                }
                else
                {
                    rawValue = string.Empty;
                }
            }
            else // delimited
            {
#if DEBUG
                if (_fieldValues is null)
                {
                    return new Tuple<DataloadFileFieldValue, Notification>(null, Notification.ErrorFor("FieldValues must be supplied in the constructor for CSV rows"));
                }
#endif                
                if (_fieldValues.Length <= fileColumnDefinition.ZeroBasedFieldNumber)
                {
                    return new Tuple<DataloadFileFieldValue, Notification>(null, Notification.ErrorFor($"Insufficient fields. Cannot read column {fileColumnDefinition.TheirFieldName}"));
                }
                rawValue = _fieldValues[fileColumnDefinition.ZeroBasedFieldNumber];
            }

            // Now, check the cross-line LruCache using the raw string as a key.
            if (!cleanedFieldValueCache.TryGetValue(rawValue, out var cleanedValue))
            {
                // Not in cache. Perform the expensive cleaning work.
                cleanedValue = GetCleanValue(rawValue, trim);
                cleanedFieldValueCache.Add(rawValue, cleanedValue);
            }
            var dataloadFileFieldValue = new DataloadFileFieldValue(cleanedValue, LineNumber, fileColumnDefinition.Type);

            return new Tuple<DataloadFileFieldValue, Notification>(dataloadFileFieldValue, Notification.Empty);
        }
        
        public Notification VerifyColumns(IEnumerable<FileColumnDefinition> fields)
        {
            var notification = new Notification();

            foreach (var column in fields.Where(x => x.Length > 0 && x.IsUsed && x.Type != DataColumnContentType.String))
            {
                // Get the value and check for errors immediately
                var (value, valueNotification) = GetValueInternal(column, false, column.Type != DataColumnContentType.Char);
                if (!valueNotification.IsValid)
                {
                    notification.Add(valueNotification);
                    continue;
                }
                if (column.Type == DataColumnContentType.Char)
                {
                    continue;
                }

                var stringValue = value.StringValue;
                
                // Check for blank value first, then validate the content
                if (string.IsNullOrWhiteSpace(stringValue))
                {
                    if (!column.Type.CanBeBlank)
                    {
                        notification.Add(Notification.WarningFor($"Column {column.Key}{GetMessage()} is of type {column.Type.Key} but is blank."));
                    }
                }
                else if (!column.Type.IsValid(stringValue))
                {
                    notification.Add(Notification.WarningFor($"'{stringValue}'{GetMessage()} is invalid for type {column.Type.Key}"));
                }

                continue;

                // Use a local function to get the message for cleaner code
                string GetMessage() => $" in column '{column.Key}' at offset {column.ZeroBasedStartingColumn + 1}";
            }

            return notification;
        }
        
        private static string GetCleanValue(string value, bool trim)
		{
			if (value.Length == 0)
			{
				return value;
			}

			if (trim)
			{
				value = value.Trim();
            }

            var cleanedChars = new char[value.Length];
            var cleanedLength = 0;
            
            // Filter out control characters and non-ASCII characters in a single pass
            foreach (var c in value)
            {
                if (c >= 32 && c <= 126) // Check for printable ASCII characters
                {
                    cleanedChars[cleanedLength++] = c;
                }
            }

            string cleanedValue;
            if (cleanedLength == value.Length)
            {
                cleanedValue = value; // No changes needed, return original (or trimmed) string
            }
            else if (cleanedLength == 0)
            {
                cleanedValue = string.Empty;
            }
            else
            {
                cleanedValue = new string(cleanedChars, 0, cleanedLength);
            }

			return cleanedValue;
		}

        public bool HasField(string fieldName)
        {
            var definition = _getFieldDefinition(fieldName);
            return !(definition is null);
        }

        public FileColumnDefinition GetFieldDefinition(string fieldName)
        {
            return _getFieldDefinition(fieldName);
        }
    }
}