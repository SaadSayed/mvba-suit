using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

using JetBrains.Annotations;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;

// ReSharper disable MemberCanBePrivate.Global

namespace SuitSystem.Core.Common
{
	[System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "IdentifierTypo")]
	public static class Utility
	{
        [CanBeNull]
        [ContractAnnotation("input:null => null; input:notnull => notnull")]
        public static string AddFormatting([CanBeNull] string input, [CanBeNull] string mask, bool maskRightJustify = false)
		{
			if (input is null)
			{
				return null;
			}
			if (mask is null)
			{
				return input;
			}
			if (!ValidateMask(mask))
			{
				//throw new ArgumentOutOfRangeException("mask","The alphanumeric characters in a mask can only be 'A', 'X', or '9'");
				return input;
			}

			var parts = Regex.Split(mask, "[^A-Z0-9]+");
			var seps = Regex.Split(mask, "[A-Z0-9]+");

			var partsLength = parts.Length;
			var sepsLength = seps.Length;

			input = StripFormatting(input);

			string leftOverFlow = null;
			if (maskRightJustify)
			{
				var unformattedMask = StripFormatting(mask);
				// ReSharper disable PossibleNullReferenceException
				if (input.Length > unformattedMask.Length)
					// ReSharper restore PossibleNullReferenceException
				{
					var overFlowLength = input.Length - unformattedMask.Length;
					leftOverFlow = input.Substring(0, overFlowLength);
					input = input.Substring(overFlowLength);
				}
			}

			var sb = new StringBuilder();
			sb.Append(input);
			// ReSharper disable once PossibleNullReferenceException
			var maxLength = input.Length;

			var sepIndex = 1;
			var partIndex = 0;
			var maskIndex = 0;

			// Add the first separator if not blank
			if (seps[0].Length > 0)
			{
				sb.Insert(0, seps[0]);
				maxLength += seps[0].Length;
				maskIndex += seps[0].Length;
				partIndex++;
			}

			maskIndex += parts[partIndex].Length;

			while (maxLength > maskIndex
			       && partIndex < partsLength && sepIndex < sepsLength)
			{
				sb.Insert(maskIndex, seps[sepIndex]);
				maxLength += seps[sepIndex].Length;
				maskIndex += seps[sepIndex].Length;
				partIndex++;
				sepIndex++;
				if (partIndex < partsLength)
				{
					maskIndex += parts[partIndex].Length;
				}
			}
			if (!string.IsNullOrEmpty(leftOverFlow))
			{
				sb.Insert(0, leftOverFlow);
			}
			return sb.ToString();
		}

		/// <summary>
		///     This method examines each of the following fields and adds them
		///     to the current Legal Description. If the field is a blank then it ignores the
		///     field. Sometimes the Lot and Block number are included in the Legal Description
		///     and other times it comes in as separate fields and stored separately in the database.
		/// </summary>
		/// <returns></returns>
		public static string AddToLegalDescription(
			string legalDescription,
			string acres,
			string lot,
			string block,
			string tract,
			string addition,
			string mineralInterest,
			string typeInterest,
			string decimalInterest,
			string leaseType,
			string mineralLeaseNumber)
		{
			// Now - begin adding the various fields before and after what came as the legal description
			// LOT, Block, Tract, Addition + Legal Description
			// Add the fields in by doing it in the reverse order because
			// Ignore the field if it is blank or the value is a zero. 
			// In some cases the field is "0.00" which should also be ignored.

			if (!string.IsNullOrEmpty(addition))
			{
				legalDescription = addition + ", " + legalDescription;
			}
			if (!string.IsNullOrEmpty(tract))
			{
				legalDescription = tract + ", " + legalDescription;
			}
			if (!string.IsNullOrEmpty(block))
			{
				legalDescription = "Block " + block + ", " + legalDescription;
			}
			if (!string.IsNullOrEmpty(lot))
			{
				legalDescription = "LOT " + lot + ", " + legalDescription;
			}

			var significantDigits = "123456789".ToCharArray();
			var letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz".ToCharArray();

			// Mineral fields
			if (!string.IsNullOrEmpty(mineralInterest))
			{
				if (mineralInterest.IndexOfAny(significantDigits) != -1)
				{
					legalDescription = mineralInterest + ", " + legalDescription;
				}
			}
			if (!string.IsNullOrEmpty(mineralLeaseNumber))
			{
				if (mineralLeaseNumber.IndexOfAny(significantDigits) != -1 ||
				    mineralLeaseNumber.IndexOfAny(letters) != -1)
				{
					legalDescription = mineralLeaseNumber + ", " + legalDescription;
				}
			}
			if (!string.IsNullOrEmpty(leaseType))
			{
				if (leaseType.IndexOfAny(significantDigits) != -1 ||
				    leaseType.IndexOfAny(letters) != -1)
				{
					legalDescription = leaseType + ", " + legalDescription;
				}
			}
			if (!string.IsNullOrEmpty(typeInterest))
			{
				if (typeInterest.IndexOfAny(significantDigits) != -1 ||
				    typeInterest.IndexOfAny(letters) != -1)
				{
					legalDescription = typeInterest + ", " + legalDescription;
				}
			}
			if (!string.IsNullOrEmpty(decimalInterest))
			{
				if (decimalInterest.IndexOfAny(significantDigits) != -1)
				{
					legalDescription = decimalInterest + ", " + legalDescription;
				}
			}

			// Acres
			if (!string.IsNullOrEmpty(acres))
			{
				if (acres.IndexOfAny(significantDigits) != -1)
				{
					if (acres.EndsWith(".0"))
					{
						acres = acres.Substring(0, acres.Length - 2);
					}
					legalDescription = legalDescription + ", " + acres + " AC";
				}
			}
			return legalDescription;
		}

		[CanBeNull]
		public static string BuildStringFromList([CanBeNull] IList<string> list, string firstDelimiter, [CanBeNull] string lastDelimiter)
		{
			if (list is null || list.Count == 0)
			{
				return null;
			}
			var stringText = new StringBuilder();
			var firstString = true;
			(list.Count - 1).Times(index =>
			{
				if (!firstString)
				{
					stringText.Append(firstDelimiter);
				}
				stringText.Append(list[index]);
				firstString = false;
			});
			if (list.Count > 1 && !(lastDelimiter is null))
			{
				stringText.Append(lastDelimiter);
			}
			stringText.Append(list[list.LastIndex()]);
			return stringText.ToString();
		}


		/// <summary>
		///     Formats the city state zip.
		/// </summary>
		/// <param name="city">The city.</param>
		/// <param name="state">The state.</param>
		/// <param name="zipCode">The zip code.</param>
		/// <param name="zipPlus">The zip plus.</param>
		[NotNull]
		public static string FormatCityStateZip(string city, string state, string zipCode, string zipPlus)
		{
			var formatedCityStateZip = new StringBuilder();
			if (!string.IsNullOrEmpty(city))
			{
				formatedCityStateZip.Append(city);
			}
			if (formatedCityStateZip.Length > 0)
			{
				formatedCityStateZip.Append(", ");
			}
			if (!string.IsNullOrEmpty(state))
			{
				formatedCityStateZip.Append(state);
				formatedCityStateZip.Append(" ");
			}
			if (!string.IsNullOrEmpty(zipCode))
			{
				formatedCityStateZip.Append(zipCode);
				if (!string.IsNullOrEmpty(zipPlus))
				{
					formatedCityStateZip.Append("-");
					formatedCityStateZip.Append(zipPlus);
				}
			}

			return formatedCityStateZip.ToString();
		}

		/// <summary>
		///     SplitLegalDescription into 4 lines with each line contain no more than 35 characters
		///     May split at blank or comma.
		/// </summary>
		[NotNull]
		public static string[] FormatLegalDescription([CanBeNull] string legalDescription,
			string acres,
			string lot,
			string block,
			string tract,
			string addition,
			string mineralInterest,
			string typeInterest,
			string decimalInterest,
			string leaseType,
			string mineralLeaseNumber)
		{
			var legalDescriptionArray = new[] {"", "", "", ""};
			if (legalDescription is null)
			{
				return legalDescriptionArray;
			}
			//legalDescription = legalDescription.Trim();
			if (legalDescription.Length == 0)
			{
				return legalDescriptionArray;
			}

			// Add format text to legal description before breaking up into 4 lines
			var legal = AddToLegalDescription(legalDescription,
				acres,
				lot,
				block,
				tract,
				addition,
				mineralInterest,
				typeInterest,
				decimalInterest,
				leaseType,
				mineralLeaseNumber);

			//Get 1st line
			legalDescriptionArray[0] = GetSubLegalDescription(legal);

			//Get 2nd line (Subtract out line 1)
			legal = legal.Substring(legalDescriptionArray[0].Length);
			legalDescriptionArray[1] = GetSubLegalDescription(legal);

			//Get 3nd line (Subtract out line 1 & 2)
			legal = legal.Substring(legalDescriptionArray[1].Length);
			legalDescriptionArray[2] = GetSubLegalDescription(legal);

			//Get 3nd line (Subtract out line 1 & 2 & 3)
			legal = legal.Substring(legalDescriptionArray[2].Length);
			legalDescriptionArray[3] = GetSubLegalDescription(legal);

			return legalDescriptionArray;
		}

		/// <summary>
		///     Gets the client code.
		/// </summary>
		/// <param name="clientName">Name of the client.</param>
		public static string GetClientCode([NotNull] string clientName)
		{
			if (string.IsNullOrEmpty(clientName))
			{
				throw new ArgumentNullException(nameof(clientName));
			}
			clientName = clientName.Replace(":", "");
			var indexPosition = clientName.IndexOf(" ", 0, StringComparison.CurrentCulture);
			var lNumber = indexPosition > 0 ? clientName.Substring(0, indexPosition) : clientName;
			return lNumber;
		}

		/// <summary>
		///     Gets the day suffix.
		/// </summary>
		/// <remarks>
		///     Takes Day of the Month and returns appropriate suffix
		///     Returns "st" if day of the month is 1st or 21st or 31st
		///     Returns "nd" if the day of the month is 2nd or 22nd
		///     Returns "rd" if the day of the month is 3rd or 23rd
		///     Returns "th" for all other days of the month
		/// </remarks>
		/// <param name="day">The day of the Month.</param>
		/// <returns></returns>
		public static string GetDaySuffix(int day)
		{
			if (day < 1 || day > 31)
			{
				throw new ArgumentOutOfRangeException(nameof(day));
			}
			string daySuffix;

			switch (day)
			{
				case 1:
				case 21:
				case 31:
					daySuffix = "st";
					break;
				case 2:
				case 22:
					daySuffix = "nd";
					break;
				case 3:
				case 23:
					daySuffix = "rd";
					break;
				default:
					daySuffix = "th";
					break;
			}
			return daySuffix;
		}


		[CanBeNull]
		public static string GetDisplayText([CanBeNull] IEnumerable<string> stringList, string delimeter)
		{
			if (stringList is null)
			{
				return null;
			}
			var sb = new StringBuilder();
			foreach (var info in stringList)
			{
				sb.AppendFormat("{0}{1}", info, delimeter);
			}
			return sb.ToString();
		}

		/// <summary>
		///     Gets the formatted comments.
		/// </summary>
		/// <remarks>
		///     Replaces all occurrences of new line characters with HTML br element
		/// </remarks>
		/// <param name="comments">The comments the needs to be formatted.</param>
		/// <returns>String of formatted comments</returns>
		[CanBeNull]
		public static string GetFormattedComments([CanBeNull] string comments)
		{
            return comments?.Replace("\n", "<br>");
        }

		/// <summary>
		///     Gets formatted name.
		/// </summary>
		/// <param name="courtesyTitle">The courtesy title.</param>
		/// <param name="firstName">Name of the first.</param>
		/// <param name="middleName">Name of the middle.</param>
		/// <param name="lastName">Name of the last.</param>
		/// <param name="nameSuffix">The name suffix.</param>
		/// <returns>String of formatted name</returns>
		public static string GetFormattedName([CanBeNull] string courtesyTitle, [CanBeNull] string firstName, [CanBeNull] string middleName, [CanBeNull] string lastName, [CanBeNull] string nameSuffix)
		{
			var formattedName = new StringBuilder();

			if (!(courtesyTitle is null))
			{
				formattedName = formattedName.Append(courtesyTitle);
			}
			if (!(firstName is null))
			{
				formattedName = formattedName.Append(" ");
				formattedName = formattedName.Append(firstName);
			}
			if (!(middleName is null))
			{
				formattedName = formattedName.Append(" ");
				formattedName = formattedName.Append(middleName);
			}
			if (!(lastName is null))
			{
				formattedName = formattedName.Append(" ");
				formattedName = formattedName.Append(lastName);
			}
			if (!(nameSuffix is null))
			{
				formattedName = formattedName.Append(" ");
				formattedName = formattedName.Append(nameSuffix);
			}
			return formattedName.ToString().Trim();
		}


        /// <summary>
        ///     Gets the formatted phone in (XXX) XXX-XXXX format.
        /// </summary>
        /// <remarks>
        ///     Must be deprecated.
        ///     Use GetDisplayPhone instead
        /// </remarks>
        /// <param name="areaCode">The area code.</param>
        /// <param name="number">The number.</param>
        /// <param name="extension">The extension.</param>
        /// <returns>String in (XXX) XXX-XXXX format</returns>
        [NotNull]
        public static string GetFormattedPhone([CanBeNull] string areaCode, [CanBeNull] string number, [CanBeNull] string extension)
    	{
			if (areaCode is null)
			{
				return "";
			}
			areaCode = areaCode.Trim();
			if (areaCode.Length == 0)
			{
				return "";
			}
			if (number is null)
			{
				return areaCode;
			}
			number = number.Trim();
			if (number.Length == 0)
			{
				return areaCode;
			}
			if (!(extension is null) && extension.Trim().Length > 0)
			{
				return "(" + areaCode + ") " + number.Substring(0, 3)
				       + "-"
				       + number.Substring(3) + " Ext:" + extension;
			}
			return "(" + areaCode + ") " + number.Substring(0, 3)
			       + "-" + number.Substring(3);
		}

		/// <summary>
		///     Gets the formatted sign date.
		/// </summary>
		/// <remarks>
		///     Returns formatted signature date
		///     If the date passed is > 01/01/1901 then date is formatted
		///     and returned else default signature date is returned
		/// </remarks>
		/// <param name="signDate">The sign date.</param>
		/// <returns>String Eg: 4th day of April, 2005 or 23rd day or March, 2004</returns>
		public static string GetFormattedSignDate(DateTime signDate)
		{
			var defaultTime = new DateTime(1901, 01, 01);
			if (DateTime.Compare(signDate, defaultTime) > 0)
			{
				return $"{signDate.Day}{GetDaySuffix(signDate.Day)} day of {signDate.ToString("MMMM", CultureInfo.InvariantCulture)}, {signDate.Year}";
			}
			return GetFormattedSignDate();
		}

		/// <summary>
		///     Gets the default sign date.
		/// </summary>
		/// <remarks>
		///     Call this method to get default signature
		/// </remarks>
		/// <returns>"________ day of __________________ " + Current Year</returns>
		public static string GetFormattedSignDate()
		{
			return "________ day of __________________ " + DateTime.Today.Year.ToString(CultureInfo.InvariantCulture);
		}

		public static string GetOutputFileName([NotNull] string clientName, [NotNull] string fileName, bool includeTimeStamp = true)
		{
			if (string.IsNullOrEmpty(clientName))
			{
				throw new ArgumentNullException(nameof(clientName));
			}
			clientName = clientName.Trim();
			if (string.IsNullOrEmpty(fileName))
			{
				throw new ArgumentNullException(nameof(fileName));
			}
			fileName = fileName.Trim();

			var clientCode = GetClientCode(clientName);

			string outputFileName;

			if (includeTimeStamp)
			{
				var now = $"{DateTime.Now:yyyyMMdd.HHmmss}";
				outputFileName = clientCode + "." + now + "." + fileName;
			}
			else
			{
				outputFileName = clientCode + "." + fileName;
			}

			return outputFileName;
		}

		/// <summary>
		///     Gets the name of the output file.
		/// </summary>
		/// <param name="outputDirectory">The output directory.</param>
		/// <param name="clientName">Name of the client.</param>
		/// <param name="fileName">Name of the file.</param>
		/// <returns></returns>
		public static string GetOutputFileName([NotNull] string outputDirectory, [NotNull] string clientName, [NotNull] string fileName)
		{
            return outputDirectory + GetOutputFileName(clientName, fileName);
		}

		/// <summary>
		///     Gets the random string.
		/// </summary>
		/// <param name="size">Size of the string.</param>
		/// <param name="lowercase">
		///     if set to <c>true</c> generate [lower case] string.
		/// </param>
		/// <returns>
		///     <c>string</c>Random string
		/// </returns>
		public static string GetRandomString(int size, bool lowercase = false)
		{
			var builder = new StringBuilder();
			var random = new Random();
			size.Times(i =>
			{
				var ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
				builder.Append(ch);
			});
			if (lowercase)
			{
				return builder.ToString().ToLower(CultureInfo.InvariantCulture);
			}
			return builder.ToString();
		}

		/// <summary>
		///     Strips the formatting.
		/// </summary>
		/// <param name="input">The input.</param>
		/// <returns></returns>
		[CanBeNull]
		public static string StripFormatting([CanBeNull] string input)
		{
			if (!(input is null))
			{
				return Regex.Replace(input, "[^A-Z0-9]", "");
			}
			return null;
		}

		/// <summary>
		///     Validates the formatting.
		/// </summary>
		/// <param name="input">The input.</param>
		/// <param name="mask">The mask.</param>
		/// <returns></returns>
		public static bool ValidateFormatting([NotNull] string input, [NotNull] string mask)
		{
			if (string.IsNullOrEmpty(input))
			{
				throw new ArgumentNullException(nameof(input));
			}
			if (string.IsNullOrEmpty(mask))
			{
				throw new ArgumentNullException(nameof(mask));
			}
			if (!ValidateMask(mask))
			{
				//"The alphanumeric characters in a mask can only be 'A', 'X', or '9'"
				throw new ArgumentOutOfRangeException(nameof(mask));
			}

			var maskRegex = BuildMaskRegex(mask);

			return Regex.IsMatch(input, maskRegex);
		}

		/// <summary>
		///     Validates the mask.
		/// </summary>
		/// <param name="mask">The mask.</param>
		/// <returns></returns>
		public static bool ValidateMask(string mask)
		{
			if (string.IsNullOrEmpty(mask))
			{
				//Nothing to validate
				return true;
			}
			var parts = Regex.Split(mask, "[^A-Z0-9]+");
			var maxIndex = parts.Length;
			bool isValid;
			var i = 0;
			do
			{
				isValid = !Regex.IsMatch(parts[i].ToUpperInvariant(), "[^AX9]+");
				i++;
			} while (isValid && i < maxIndex);

			return isValid;
		}

		/// <summary>
		///     Builds the mask regex.
		/// </summary>
		/// <param name="mask">The mask.</param>
		/// <returns></returns>
		private static string BuildMaskRegex(string mask)
		{
			var sb = new StringBuilder();
			sb.Append(mask);
			sb.Replace("A", "[A-Z]");
			sb.Replace("9", "[0-9]");
			sb.Replace("X", "[A-Z0-9]");
			return sb.ToString();
		}

		/// <summary>
		///     Finds the 1st comma or blank from end of string
		/// </summary>
		/// <param name="legalDescription"></param>
		/// <returns></returns>
		private static string GetSubLegalDescription([CanBeNull] string legalDescription)
		{
			//if the string is empty, then return an empty string
			if (legalDescription is null)
			{
				return "";
			}
			//legalDescription = legalDescription.Trim();
			if (legalDescription.Length == 0)
			{
				return "";
			}
			const int subStringMaxLen = 35;
			var sublegalDescription = "";

			// if the string is shorter than the max length, return the string
			if (subStringMaxLen >= legalDescription.Length)
			{
				return legalDescription;
			}

			//Check position 35 1st and see if a blank
			if (Equals(legalDescription[subStringMaxLen], ' '))
			{
				sublegalDescription = legalDescription.Substring(0, subStringMaxLen);
			}
			else
			{
				for (var i = subStringMaxLen - 1; i > 0; i--)
				{
					if (Equals(legalDescription[i], ' ') || Equals(legalDescription[i], ','))
					{
						sublegalDescription = legalDescription.Substring(0, i);
						break;
					}
				}
			}
			return sublegalDescription;
		}
	}
}