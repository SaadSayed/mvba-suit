using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.EnterpriseData.SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Tests.Core.Infrastructure.Messaging
{
	[UsedImplicitly]
	public class DataloadAccountFilterTests
	{
		public class TestObject : IHaveMvbaAndClientFields, IHaveFieldsThatTheClientDoesNotHave
		{
            private List<PropertyAccountHistory> _history;
            private List<PropertyAccountHold> _holds;
            private Owner _taxRollOwner;
            public string EnterprisePropertyAccountId { get; set; }

			public string Comments { get; set; }
            [NotNull]
            public List<PropertyAccountHistory> History
            {
                get => _history ?? (_history = new List<PropertyAccountHistory>());
                set => _history = value;
            }
            public List<PropertyAccountHold> Holds
            {
                get => _holds ?? (_holds = new List<PropertyAccountHold>());
                set => _holds = value;
            }
            public Owner TaxRollOwner
            {
                get => _taxRollOwner ?? (_taxRollOwner = new Owner());
                set => _taxRollOwner = value;
            }
            public Owner MvbaOwner { get; set; }
			public string BankruptcyInformationSource { get; set; }
			public string ClientBankruptcyCaseNumber { get; set; }
			public DateTime? ClientJudgmentDate { get; set; }

			public LegalInfo LegalInfo { get; set; }
			public Address ClientSitusAddress { get; set; }
			public string ClientSuitCauseNumber { get; set; }

			public string SuitInformationSource { get; set; }
			// ReSharper disable once UnassignedGetOnlyAutoProperty
			public string SitusAddressSource { get; }

			public string LegalInfoSource { get; set; }
			public string MvbaBankruptcyCaseNumber { get; set; }
			public DateTime? MvbaJudgmentDate { get; set; }

			public Address MvbaSitusAddress { get; set; }
			public string MvbaSuitCauseNumber { get; set; }
			public Address SitusAddress { get; set; }
			public string BankruptcyCaseNumber { get; set; }
			public string JudgmentDate { get; set; }
			public string SuitCauseNumber { get; set; }
		}

		[TestFixture]
		public class DataloadChunkFileValidation
		{
            [Test][Retry(2)]
            [Ignore("manual")]
            public void Export()
			{

				var jurisdictionNumbers = new[]
				{
					"102", 
					"102ad", "105", "107", "109", 
					"109ad", "118", "121", "124wd", "133s1",
					"145", "145c4", "145s2", "145s4", "147ad",
					"147c2", "147s1",
					"153ad", "160ad", "161c2", "163", "165ad", 
					"166", "176", "176s1", "193", "193s1",
					"193s2", "195ad", "196wd", "200", "209ad",
					"215", "221ad", "223ad", "240c1", "240c2",
					"241", "244", "246"
				};
				foreach (var jurisdictionNumber in jurisdictionNumbers)
				{
					Export(jurisdictionNumber);
				}
			}

			private static void Export(string jurisdictionNumber)
			{
				const string outputDirBase = @"C:\temp\logs";
				var messages = Directory.GetFiles(@"C:\projects\mvba-suit\src\SuitSystem.Messages\Archive", "*system_l"+jurisdictionNumber+"_dataload_set*.data");
				var files = new HashSet<string>();
				var reduced = new HashSet<string>();

				var accountNumbers = new HashSet<string>();
				var outputDir = Path.Combine(outputDirBase, "L"+jurisdictionNumber);
				Directory.CreateDirectory(outputDir);

				foreach (var message in messages)
				{
					var accounts = JsonReaderWriter.DeserializeFromJsonFile<List<PropertyAccount>>(message);
					foreach (var account in accounts.AsParallel())
					{
						if (account.PrimaryDataLoad?.DataLoadFileName is null)
						{
							continue;
						}

						var filePath = Path.Combine(outputDir, GetValidFileName.CleanFileName(account.AccountNumber)+"_"+account.PrimaryDataLoad.DataLoadFileName +".json");
						files.Add(filePath);
						accountNumbers.Add(account.AccountNumber);
						account.TaxRecords = new List<TaxRecord>();
						Cleanup(account);

						// ReSharper disable once PossibleNullReferenceException
						var itsFiles = files.Where(x => Path.GetFileName(x).StartsWith(account.AccountNumber + "_")).ToList();
						if (itsFiles.Count == 2 && account.MvbaOwner is null)
						{
							var otherPath = itsFiles.Single(x => x != filePath);
							var other = JsonReaderWriter.DeserializeFromJsonFile<PropertyAccount>(otherPath);

							if (account.MessageAction == "Removed" || other.MessageAction == "Removed")
							{
								File.Delete(filePath);
								File.Delete(otherPath);
								continue;
							}

							if (other.MvbaOwner is null)
							{
								// other.TaxRollOwner = null;
								JsonReaderWriter.SerializeToFile(other, otherPath);
								// account.TaxRollOwner = null;
							}

							if (!other.ClientJudgmentDate.HasValue && other.MvbaJudgmentDate.HasValue && !account.MvbaJudgmentDate.HasValue && account.ClientJudgmentDate == other.MvbaJudgmentDate)
							{
								other.ClientJudgmentDate = other.MvbaJudgmentDate;
								other.MvbaJudgmentDate = null;
								JsonReaderWriter.SerializeToFile(other, otherPath);
							}

							// we transferred ownership of cause number field to client
							if (!(other.ClientSuitCauseNumber is null) && account.ClientSuitCauseNumber is null)
							{
								if (!(account.MvbaSuitCauseNumber is null) && (account.MvbaSuitCauseNumber.Replace(",","").Contains(other.ClientSuitCauseNumber.Replace(",","")) ||account.MvbaSuitCauseNumber.Replace("-","").Contains(other.ClientSuitCauseNumber.Replace("-",""))))
								{
									other.ClientSuitCauseNumber = null;
									account.MvbaSuitCauseNumber = null;
									other.SetSuitCauseNumber(null, "mvba");
									account.SetSuitCauseNumber(null, "mvba");
									JsonReaderWriter.SerializeToFile(other, otherPath);
								}
							}
							else if (!(account.ClientSuitCauseNumber is null) && other.ClientSuitCauseNumber is null)
							{
								if (!(other.MvbaSuitCauseNumber is null) && (other.MvbaSuitCauseNumber.Replace(",","").Contains(account.ClientSuitCauseNumber.Replace(",","")) || other.MvbaSuitCauseNumber.Replace("-","").Contains(account.ClientSuitCauseNumber.Replace("-",""))))
								{
									account.ClientSuitCauseNumber = null;
									other.MvbaSuitCauseNumber = null;
									account.SetSuitCauseNumber(null, "mvba");
									other.SetSuitCauseNumber(null, "mvba");
									JsonReaderWriter.SerializeToFile(other, otherPath);
								}
							}
						}

						JsonReaderWriter.SerializeToFile(account, filePath);
						Reduce(account.AccountNumber, itsFiles, reduced);
					}
				}

				foreach (var accountNumber in accountNumbers.Where(x=>!reduced.Contains(x)).OrderBy(x=>x))
				{
					// ReSharper disable once PossibleNullReferenceException
					var itsFiles = files.Where(x => Path.GetFileName(x).StartsWith(accountNumber + "_")).ToList();
					if (itsFiles.Count == 0)
					{
						continue;
					}
					if (itsFiles.Count == 1)
					{
						File.Delete(itsFiles[0]);
						continue;
					}

					Reduce(accountNumber, itsFiles, reduced);
				}
			}

			private static void Reduce(string accountNumber, IReadOnlyList<string> itsFiles, [NotNull] ISet<string> reduced)
			{
				if (itsFiles.Count != 2)
				{
					return;
				}

				if (!reduced.Add(accountNumber))
				{
					return;
				}

                if (!File.Exists(itsFiles[0]) || !File.Exists(itsFiles[1]))
				{
					return;
				}

				var file1 = ReadLines(itsFiles[0]);
				var file2 = ReadLines(itsFiles[1]);
				if (file1.Any(x => x.Contains("\"MessageAction\": \"Removed\"")) ||
				    file2.Any(x => x.Contains("\"MessageAction\": \"Removed\"")))
				{
					File.Delete(itsFiles[0]);
					File.Delete(itsFiles[1]);
					return;
				}

				file1 = file1.Where(x => !x.Contains("MessageAction")).ToList();
				file2 = file2.Where(x => !x.Contains("MessageAction")).ToList();

				if (file1.Count != file2.Count)
				{
					if (file1.Count(x => x.Contains("CancelIndicator")) != file2.Count(x => x.Contains("CancelIndicator")))
					{
						File.Delete(itsFiles[0]);
						File.Delete(itsFiles[1]);
					}
					else
					{
						File.WriteAllLines(itsFiles[0], file1);
						File.WriteAllLines(itsFiles[1], file2);
					}

					return;
				}

				var diff = Enumerable
					.Range(0, file1.Count)
					.Where(i => file1[i] != file2[i])
					.Select(i=>new Tuple<string, string>(file1[i], file2[i]))
					.Where(x=>!x.Item1.Contains("Hash"))
					.Where(x=>!x.Item1.Contains("ClientBankruptcyCaseNumber"))
					.Where(x=>!x.Item1.Contains("MvbaBankruptcyCaseNumber"))
					.Where(x=>!x.Item1.Contains("BankruptcyInformationSource"))
					.Where(x=>!x.Item1.Contains("ClientSuitCauseNumber"))
					.Where(x=>!x.Item1.Contains("MvbaSuitCauseNumber"))
					.Where(x=>!x.Item1.Contains("SuitInformationSource"))
					.Where(x=>!x.Item1.Contains("LegalDescription"))
					.Where(x=>!x.Item1.Contains("ClientJudgmentDate"))
					.Where(x=>!x.Item1.Contains("SuitInformationSource"))
					.Where(x=>!x.Item1.Contains("CreateDate"))
					.Where(x=>!x.Item1.Contains("TransactionDate"))
					.ToList();
				if (diff.Any())
				{
					File.WriteAllLines(itsFiles[0], file1);
					File.WriteAllLines(itsFiles[1], file2);
					return;
				}

				File.Delete(itsFiles[0]);
				File.Delete(itsFiles[1]);
			}

			private static List<string> ReadLines(string filename1)
			{
				var file1 = File.ReadAllLines(filename1)
					.Where(x => !x.Contains("Hash"))
					.Where(x => !x.Contains("EnterpriseId"))
					.Where(x => !x.Contains("DataLoadKey"))
					.Where(x => !x.Contains("DataLoadFileName"))
					.Where(x => !x.Contains("FileDate"))
					.Where(x => !x.Contains("DataLoadDate"))
					.Where(x => !x.Contains("\"Date\":"))
					.Select(x => Regex.IsMatch(x, @"(\.[0-9]+[1-9])0+,", RegexOptions.Compiled) ? Regex.Replace(x, @"(\.[0-9]+[1-9])0+,", "$1,", RegexOptions.Compiled) : x)
					.Select(x => Regex.IsMatch(x, @"\.([0-9])0*,", RegexOptions.Compiled) ? Regex.Replace(x, @"\.(?<amount>[0-9])0*,", ".${amount}0,", RegexOptions.Compiled) : x)
					.Select(x => Regex.IsMatch(x, @"\.(0+),", RegexOptions.Compiled) ? Regex.Replace(x, @"\.(0+),", ".00,", RegexOptions.Compiled) : x)
					.ToList();
				return file1;
			}

			private static void Cleanup(PropertyAccount account)
			{
				if (account.MvbaSitusAddress?.Equals(new Address { AddressType = InformationSource.TaxOffice.Description }) == true)
				{
					account.MvbaSitusAddress = null;
				}

				if (account.ClientSitusAddress is null)
				{
					account.ClientSitusAddress = new Address { AddressType = InformationSource.TaxOfficeKey };
				}

				var propertyAccountType = PropertyAccountType.GetFor(account.PropertyType);
				if (!(propertyAccountType is null))
				{
					account.PropertyType = propertyAccountType.Key;
				}

				// if (!(account.TaxRollOwner is null))
				{
					if (!(account.TaxRollOwner.Name is null))
					{
						account.TaxRollOwner.Name = account.TaxRollOwner.Name.ToUpper();
					}

					if (!(account.TaxRollOwner.Address is null))
					{
						if (!(account.TaxRollOwner.Address.CareOf is null))
						{
							account.TaxRollOwner.Address.CareOf = account.TaxRollOwner.Address.CareOf.ToUpper();
						}
						if (!(account.TaxRollOwner.Address.Street is null))
						{
							account.TaxRollOwner.Address.Street = account.TaxRollOwner.Address.Street.ToUpper();
						}
						if (!(account.TaxRollOwner.Address.City is null))
						{
							account.TaxRollOwner.Address.City = account.TaxRollOwner.Address.City.ToUpper();
						}
						if (!(account.TaxRollOwner.Address.State is null))
						{
							account.TaxRollOwner.Address.State = account.TaxRollOwner.Address.State.ToUpper();
						}
					}
				}

				foreach (var taxRecord in account.TaxRecords.Where(x=>x.TaxYear == 2017 && x.CurrentFeeSource == "suit"))
				{
					taxRecord.CurrentFeeSource = "none";
					taxRecord.CurrentTotalDue -= taxRecord.CurrentFeeDue;
					taxRecord.CurrentFeeDue = 0;
				}

				if (account.Holds.Any())
				{
					account.Holds = account.Holds.OrderBy(x => x.HoldKey).ToList();
				}

				if (account.History.Any())
				{
					account.History = account.History.OrderBy(x => x.CreateDate).ThenBy(x => x.Description).ToList();
				}
			}
		}

		[TestFixture]
		public class When_asked_to_PopulateMvbaAndClientFieldsFromExistingObject_with_overwrite_Client_True_and_overwrite_Mvba_True
		{
			private static PropertyAccount Populate<T>(T existingPropertyAccount, [CanBeNull] PropertyAccount input = null)
				where T : IHaveMvbaAndClientFields
			{
				if (input is null)
				{
					input = new PropertyAccount();
				}

				FilterDataloadAccounts.PopulateMvbaAndClientFieldsFromExistingObject(input, existingPropertyAccount, true, true);
				return input;
			}



			[Test][Retry(2)]
			public void Given_the_destination_property_account_has_null_BankruptcyCaseNumber__should_set_it_to_TaxOffice()
			{
				var existing = new TestObject
				{
					BankruptcyInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.BankruptcyInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
			}


			[Test][Retry(2)]
			public void Given_the_destination_property_account_has_null_JudgmentDate__should_set_it_to_TaxOffice()
			{
				var existing = new TestObject
				{
					SuitInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
			}

			[Test][Retry(2)]
			public void Given_the_destination_property_account_has_null_SuitCauseNumber__should_set_it_to_TaxOffice()
			{
				var existing = new TestObject
				{
					SuitInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
			}


			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_ClientBankruptcyCaseNumber__should_copy_it()
			{
				var existing = new TestObject
				{
					ClientBankruptcyCaseNumber = "abc",
					BankruptcyInformationSource = InformationSource.TaxOfficeKey
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.ClientBankruptcyCaseNumber.ShouldBeEqualTo(existing.ClientBankruptcyCaseNumber);
				result.BankruptcyInformationSource.ShouldBeEqualTo(existing.BankruptcyInformationSource);
			}


			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_ClientJudgmentDate__should_copy_it()
			{
				var existing = new TestObject
				{
					ClientJudgmentDate = new DateTime(2018, 2, 7),
					SuitInformationSource = InformationSource.TaxOfficeKey
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.ClientJudgmentDate.ShouldBeEqualTo(existing.ClientJudgmentDate);
				result.SuitInformationSource.ShouldBeEqualTo(existing.SuitInformationSource);
			}


			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_ClientSitusAddress__should_copy_it()
			{
				var existing = new TestObject
				{
					ClientSitusAddress = new Address { Street = "700 Jeffrey way" },
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.ClientSitusAddress.ShouldBeEqualTo(existing.ClientSitusAddress);
			}


			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_ClientSuitCauseNumber__should_copy_it()
			{
				var existing = new TestObject
				{
					ClientSuitCauseNumber = "abc",
					SuitInformationSource = InformationSource.TaxOfficeKey
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.ClientSuitCauseNumber.ShouldBeEqualTo(existing.ClientSuitCauseNumber);
				result.SuitInformationSource.ShouldBeEqualTo(existing.SuitInformationSource);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaBankruptcyCaseNumber_with_source_MVBA__should_copy_it()
			{
				var existing = new TestObject
				{
					MvbaBankruptcyCaseNumber = "abc",
					BankruptcyInformationSource = InformationSource.MvbaKey
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaBankruptcyCaseNumber.ShouldBeEqualTo(existing.MvbaBankruptcyCaseNumber);
				result.BankruptcyInformationSource.ShouldBeEqualTo(existing.BankruptcyInformationSource);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaBankruptcyCaseNumber_with_source_Return__should_NOT_copy_it()
			{
				var existing = new TestObject
				{
					MvbaBankruptcyCaseNumber = "abc",
					BankruptcyInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaBankruptcyCaseNumber.ShouldBeNull();
				result.BankruptcyInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaJudgmentDate_with_source_MVBA__should_copy_it()
			{
				var existing = new TestObject
				{
					MvbaJudgmentDate = new DateTime(2018, 2, 7),
					SuitInformationSource = InformationSource.MvbaKey
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaJudgmentDate.ShouldBeEqualTo(existing.MvbaJudgmentDate);
				result.SuitInformationSource.ShouldBeEqualTo(existing.SuitInformationSource);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaJudgmentDate_with_source_Return__should_NOT_copy_it()
			{
				var existing = new TestObject
				{
					MvbaJudgmentDate = new DateTime(2018, 2, 7),
					SuitInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaJudgmentDate.ShouldBeNull();
				result.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
			}


			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaSitusAddress_with_no_source__should_NOT_copy_it()
			{
				var existing = new TestObject
				{
					MvbaSitusAddress = new Address { Street = "700 Jeffrey way" },
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaSitusAddress.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaSuitCauseNumber_with_source_MVBA__should_copy_it()
			{
				var existing = new TestObject
				{
					MvbaSuitCauseNumber = "abc",
					SuitInformationSource = InformationSource.MvbaKey
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaSuitCauseNumber.ShouldBeEqualTo(existing.MvbaSuitCauseNumber);
				result.SuitInformationSource.ShouldBeEqualTo(existing.SuitInformationSource);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaSuitCauseNumber_with_source_Return__should_NOT_copy_it()
			{
				var existing = new TestObject
				{
					MvbaSuitCauseNumber = "abc",
					SuitInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaSuitCauseNumber.ShouldBeNull();
				result.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
			}
			
			[Test][Retry(2)]
			public void Given_the_dest_TaxRollOwner_Address_is_invalid__should_overwrite_MvbaOwner_from_existing()
			{
				var existing = new TestObject
				{
					TaxRollOwner = new Owner
					{
						Name = "Bob",
						Address = new Address
						{
							Street = "123 Main st"
						}
					},
					MvbaOwner = new Owner
					{
						Name = "Robert"
					}
				};
				var dest = new PropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							State = "700 Jeffrey way"
						}
					}
				};
				var result = Populate(existing, dest);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaOwner.ShouldBeEqualTo(existing.MvbaOwner);
			}


			[Test][Retry(2)]
			public void Given_the_dest_MvbaOwner_is_null_and_the_existing_property_account_has_MvbaOwner__should_copy_it()
			{
				var existing = new TestObject
				{
					MvbaOwner = new Owner
					{
						Name = "Bob"
					}
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaOwner.Name.ShouldBeEqualTo(existing.MvbaOwner.Name);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_history__should_copy_them()
			{
				var existing = new TestObject
				{
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							Description = "test"
						}
					}
				};
				var result = Populate(existing);
				result.History.ShouldNotBeSameInstanceAs(existing.History);
				result.History.First().Description.ShouldBeEqualTo(existing.History.First().Description);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_holds__should_copy_them()
			{
				var existing = new TestObject
				{
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							HoldKey = "aaa"
						}
					}
				};
				var result = Populate(existing);
				result.Holds.ShouldNotBeSameInstanceAs(existing.Holds);
				result.Holds.First().HoldKey.ShouldBeEqualTo(existing.Holds.First().HoldKey);
			}
		}

		[TestFixture]
		public class When_asked_to_PopulateMvbaAndClientFieldsFromExistingObject_with_overwrite_Client_True_and_overwrite_Mvba_False
		{
			private static PropertyAccount Populate<T>(T existingPropertyAccount, [CanBeNull] PropertyAccount input = null)
				where T : IHaveMvbaAndClientFields, IHaveFieldsThatTheClientDoesNotHave
			{
				if (input is null)
				{
					input = new PropertyAccount();
				}

				FilterDataloadAccounts.PopulateMvbaAndClientFieldsFromExistingObject(input, existingPropertyAccount, true, false);
				return input;
			}


			[Test][Retry(2)]
			public void Given_the_destination_property_account_has_null_BankruptcyInformationSource__should_NOT_copy_it()
			{
				var existing = new TestObject
				{
					BankruptcyInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				result.BankruptcyInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
			}

			[Test][Retry(2)]
			public void Given_the_destination_property_account_has_null_SuitInformationSource__should_NOT_copy_it()
			{
				var existing = new TestObject
				{
					SuitInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				result.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
			}
            
			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_history__should_copy_them()
			{
				var existing = new TestObject
				{
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							Description = "test"
						}
					}
				};
				var result = Populate(existing);
				result.History.ShouldNotBeSameInstanceAs(existing.History);
				result.History.First().Description.ShouldBeEqualTo(existing.History.First().Description);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_holds__should_copy_them()
			{
				var existing = new TestObject
				{
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							HoldKey = "aaa"
						}
					}
				};
				var result = Populate(existing);
				result.Holds.ShouldNotBeSameInstanceAs(existing.Holds);
				result.Holds.First().HoldKey.ShouldBeEqualTo(existing.Holds.First().HoldKey);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaBankruptcyCaseNumber_with_source_MVBA__should_not_overwrite_dest()
			{
				var existing = new TestObject
				{
					MvbaBankruptcyCaseNumber = "abc",
					BankruptcyInformationSource = InformationSource.MvbaKey
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaBankruptcyCaseNumber.ShouldBeNull();
				result.BankruptcyInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaBankruptcyCaseNumber_with_source_Return__should_not_overwrite_dest()
			{
				var existing = new TestObject
				{
					MvbaBankruptcyCaseNumber = "abc",
					BankruptcyInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaBankruptcyCaseNumber.ShouldBeNull();
				result.BankruptcyInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaJudgmentDate_with_source_MVBA__should_not_overwrite_dest()
			{
				var existing = new TestObject
				{
					MvbaJudgmentDate = new DateTime(2018, 2, 7),
					SuitInformationSource = InformationSource.MvbaKey
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaJudgmentDate.ShouldBeNull();
				result.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaJudgmentDate_with_source_Return__should_not_overwrite_dest()
			{
				var existing = new TestObject
				{
					MvbaJudgmentDate = new DateTime(2018, 2, 7),
					SuitInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaJudgmentDate.ShouldBeNull();
				result.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
			}

			[Test][Retry(2)]
			public void Given_the_dest_MvbaOwner_is_null_and_the_existing_property_account_has_MvbaOwner__should_copy_it()
			{
				var existing = new TestObject
				{
					MvbaOwner = new Owner
					{
						Name = "Bob"
					}
				};
				var result = Populate(existing);
				result.MvbaOwner.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaSitusAddress__should_not_overwrite_dest()
			{
				var existing = new TestObject
				{
					MvbaSitusAddress = new Address { Street = "700 Jeffrey way" },
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaSitusAddress.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaSuitCauseNumber_with_source_MVBA__should_not_overwrite_dest()
			{
				var existing = new TestObject
				{
					MvbaSuitCauseNumber = "abc",
					SuitInformationSource = InformationSource.MvbaKey
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaSuitCauseNumber.ShouldBeNull();
				result.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaSuitCauseNumber_with_source_Return__should_not_overwrite_dest()
			{
				var existing = new TestObject
				{
					MvbaSuitCauseNumber = "abc",
					SuitInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaSuitCauseNumber.ShouldBeNull();
				result.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
			}
			
			[Test][Retry(2)]
			public void Given_the_dest_TaxRollOwner_Address_is_invalid__should_not_overwrite_MvbaOwner_from_existing()
			{
				var existing = new TestObject
				{
					TaxRollOwner = new Owner
					{
						Name = "Bob",
						Address = new Address
						{
							Street = "123 Main st"
						}
					},
					MvbaOwner = new Owner
					{
						Name = "Robert"
					}
				};
				var dest = new PropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							State = "700 Jeffrey way"
						}
					}
				};
				var result = Populate(existing, dest);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaOwner.ShouldNotBeEqualTo(existing.MvbaOwner);
			}


			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_ClientBankruptcyCaseNumber__should_copy_it()
			{
				var existing = new TestObject
				{
					ClientBankruptcyCaseNumber = "abc",
					BankruptcyInformationSource = InformationSource.TaxOfficeKey
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.ClientBankruptcyCaseNumber.ShouldBeEqualTo(existing.ClientBankruptcyCaseNumber);
				result.BankruptcyInformationSource.ShouldBeEqualTo(existing.BankruptcyInformationSource);
			}


			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_ClientJudgmentDate__should_copy_it()
			{
				var existing = new TestObject
				{
					ClientJudgmentDate = new DateTime(2018, 2, 7),
					SuitInformationSource = InformationSource.TaxOfficeKey
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.ClientJudgmentDate.ShouldBeEqualTo(existing.ClientJudgmentDate);
				result.SuitInformationSource.ShouldBeEqualTo(existing.SuitInformationSource);
			}



			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_ClientSitusAddress__should_copy_it()
			{
				var existing = new TestObject
				{
					ClientSitusAddress = new Address { Street = "700 Jeffrey way" },
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.ClientSitusAddress.ShouldBeEqualTo(existing.ClientSitusAddress);
			}


			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_ClientSuitCauseNumber__should_copy_it()
			{
				var existing = new TestObject
				{
					ClientSuitCauseNumber = "abc",
					SuitInformationSource = InformationSource.TaxOfficeKey
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.ClientSuitCauseNumber.ShouldBeEqualTo(existing.ClientSuitCauseNumber);
				result.SuitInformationSource.ShouldBeEqualTo(existing.SuitInformationSource);
			}
		}
		[TestFixture]
		public class When_asked_to_PopulateMvbaAndClientFieldsFromExistingObject_with_overwrite_Client_False_and_overwrite_Mvba_False
		{
			private static PropertyAccount Populate<T>(T existingPropertyAccount, [CanBeNull] PropertyAccount input = null)
				where T : IHaveMvbaAndClientFields, IHaveFieldsThatTheClientDoesNotHave
			{
				if (input is null)
				{
					input = new PropertyAccount();
				}

				FilterDataloadAccounts.PopulateMvbaAndClientFieldsFromExistingObject(input, existingPropertyAccount, false, false);
				return input;
			}

			[Test][Retry(2)]
			public void Given_the_destination_property_account_has_null_BankruptcyInformationSource__should_NOT_copy_it()
			{
				var existing = new TestObject
				{
					BankruptcyInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.BankruptcyInformationSource.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_destination_property_account_has_null_LegalInfoSource__should_NOT_copy_it()
			{
				var existing = new TestObject
				{
					LegalInfoSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				result.LegalInfoSource.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_destination_property_account_has_null_SuitInformationSource__should_NOT_copy_it()
			{
				var existing = new TestObject
				{
					SuitInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.SuitInformationSource.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_history__should_copy_them()
			{
				var existing = new TestObject
				{
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							Description = "test"
						}
					}
				};
				var result = Populate(existing);
				result.History.ShouldNotBeSameInstanceAs(existing.History);
				result.History.First().Description.ShouldBeEqualTo(existing.History.First().Description);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_holds__should_copy_them()
			{
				var existing = new TestObject
				{
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							HoldKey = "aaa"
						}
					}
				};
				var result = Populate(existing);
				result.Holds.ShouldNotBeSameInstanceAs(existing.Holds);
				result.Holds.First().HoldKey.ShouldBeEqualTo(existing.Holds.First().HoldKey);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaBankruptcyCaseNumber_with_source_MVBA__should_not_overwrite_dest()
			{
				var existing = new TestObject
				{
					MvbaBankruptcyCaseNumber = "abc",
					BankruptcyInformationSource = InformationSource.MvbaKey
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaBankruptcyCaseNumber.ShouldBeNull();
				result.BankruptcyInformationSource.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaBankruptcyCaseNumber_with_source_Return__should_not_overwrite_dest()
			{
				var existing = new TestObject
				{
					MvbaBankruptcyCaseNumber = "abc",
					BankruptcyInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaBankruptcyCaseNumber.ShouldBeNull();
				result.BankruptcyInformationSource.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaJudgmentDate_with_source_MVBA__should_not_overwrite_dest()
			{
				var existing = new TestObject
				{
					MvbaJudgmentDate = new DateTime(2018, 2, 7),
					SuitInformationSource = InformationSource.MvbaKey
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaJudgmentDate.ShouldBeNull();
				result.SuitInformationSource.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaJudgmentDate_with_source_Return__should_not_overwrite_dest()
			{
				var existing = new TestObject
				{
					MvbaJudgmentDate = new DateTime(2018, 2, 7),
					SuitInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaJudgmentDate.ShouldBeNull();
				result.SuitInformationSource.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_dest_TaxRollOwner_Address_is_invalid__should_not_overwrite_MvbaOwner_from_existing()
			{
				var existing = new TestObject
				{
					TaxRollOwner = new Owner
					{
						Name = "Bob",
						Address = new Address
						{
							Street = "123 Main st"
						}
					},
					MvbaOwner = new Owner
					{
						Name = "Robert"
					}
				};
				var dest = new PropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							State = "700 Jeffrey way"
						}
					}
				};
				var result = Populate(existing, dest);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaOwner.ShouldNotBeEqualTo(existing.MvbaOwner);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaSitusAddress__should_not_overwrite_dest()
			{
				var existing = new TestObject
				{
					MvbaSitusAddress = new Address { Street = "700 Jeffrey way" },
				};

				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaSitusAddress.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaSuitCauseNumber_with_source_MVBA__should_not_overwrite_dest()
			{
				var existing = new TestObject
				{
					MvbaSuitCauseNumber = "abc",
					SuitInformationSource = InformationSource.MvbaKey
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaSuitCauseNumber.ShouldBeNull();
				result.SuitInformationSource.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaSuitCauseNumber_with_source_Return__should_not_overwrite_dest()
			{
				var existing = new TestObject
				{
					MvbaSuitCauseNumber = "abc",
					SuitInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaSuitCauseNumber.ShouldBeNull();
				result.SuitInformationSource.ShouldBeNull();
			}
		}
		[TestFixture]
		public class When_asked_to_PopulateMvbaAndClientFieldsFromExistingObject_with_overwrite_Client_False_and_overwrite_Mvba_True
		{
			private static PropertyAccount Populate<T>(T existingPropertyAccount, [CanBeNull] PropertyAccount input = null)
				where T : IHaveMvbaAndClientFields, IHaveFieldsThatTheClientDoesNotHave
			{
				if (input is null)
				{
					input = new PropertyAccount();
				}

				FilterDataloadAccounts.PopulateMvbaAndClientFieldsFromExistingObject(input, existingPropertyAccount, false, true);
				return input;
			}

			[Test][Retry(2)]
			public void Given_the_destination_property_account_has_null_BankruptcyInformationSource__should_NOT_copy_it()
			{
				var existing = new TestObject
				{
					BankruptcyInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.BankruptcyInformationSource.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_destination_property_account_has_null_SuitInformationSource__should_NOT_copy_it()
			{
				var existing = new TestObject
				{
					SuitInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.SuitInformationSource.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_destination_property_account_has_null_LegalInfoSource__should_NOT_copy_it()
			{
				var existing = new TestObject
				{
					LegalInfoSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				result.LegalInfoSource.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_history__should_copy_them()
			{
				var existing = new TestObject
				{
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							Description = "test"
						}
					}
				};
				var result = Populate(existing);
				result.History.ShouldNotBeSameInstanceAs(existing.History);
                result.History.Count.ShouldBeEqualTo(existing.History.Count);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_holds__should_copy_them()
			{
				var existing = new TestObject
				{
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							HoldKey = "aaa"
						}
					}
				};
				var result = Populate(existing);
				result.Holds.ShouldNotBeSameInstanceAs(existing.Holds);
				result.Holds.First().HoldKey.ShouldBeEqualTo(existing.Holds.First().HoldKey);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaBankruptcyCaseNumber_with_source_MVBA__should_copy_it()
			{
				var existing = new TestObject
				{
					MvbaBankruptcyCaseNumber = "abc",
					BankruptcyInformationSource = InformationSource.MvbaKey
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaBankruptcyCaseNumber.ShouldBeEqualTo(existing.MvbaBankruptcyCaseNumber);
				result.BankruptcyInformationSource.ShouldBeEqualTo(existing.BankruptcyInformationSource);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaBankruptcyCaseNumber_with_source_Return__should_NOT_copy_it()
			{
				var existing = new TestObject
				{
					MvbaBankruptcyCaseNumber = "abc",
					BankruptcyInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaBankruptcyCaseNumber.ShouldBeNull();
				result.BankruptcyInformationSource.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaJudgmentDate_with_source_MVBA__should_copy_it()
			{
				var existing = new TestObject
				{
					MvbaJudgmentDate = new DateTime(2018, 2, 7),
					SuitInformationSource = InformationSource.MvbaKey
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaJudgmentDate.ShouldBeEqualTo(existing.MvbaJudgmentDate);
				result.SuitInformationSource.ShouldBeEqualTo(existing.SuitInformationSource);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaJudgmentDate_with_source_Return__should_NOT_copy_it()
			{
				var existing = new TestObject
				{
					MvbaJudgmentDate = new DateTime(2018, 2, 7),
					SuitInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaJudgmentDate.ShouldBeNull();
				result.SuitInformationSource.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaSitusAddress_with_no_source__should_not_copy_it()
			{
				var existing = new TestObject
				{
					MvbaSitusAddress = new Address { Street = "700 Jeffrey way" },
				};
				var result = Populate(existing);
				result.MvbaSitusAddress.ShouldBeNull();
				result.SitusAddressSource.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaSuitCauseNumber_with_source_MVBA__should_copy_it()
			{
				var existing = new TestObject
				{
					MvbaSuitCauseNumber = "abc",
					SuitInformationSource = InformationSource.MvbaKey
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaSuitCauseNumber.ShouldBeEqualTo(existing.MvbaSuitCauseNumber);
				result.SuitInformationSource.ShouldBeEqualTo(existing.SuitInformationSource);
			}

			[Test][Retry(2)]
			public void Given_the_existing_property_account_has_MvbaSuitCauseNumber_with_source_Return__should_NOT_copy_it()
			{
				var existing = new TestObject
				{
					MvbaSuitCauseNumber = "abc",
					SuitInformationSource = AddressType.Return.Key
				};
				var result = Populate(existing);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaSuitCauseNumber.ShouldBeNull();
				result.SuitInformationSource.ShouldBeNull();
			}
			
			[Test][Retry(2)]
			public void Given_the_dest_TaxRollOwner_Address_is_invalid__should_overwrite_MvbaOwner_from_existing()
			{
				var existing = new TestObject
				{
					TaxRollOwner = new Owner
					{
						Name = "Bob",
						Address = new Address
						{
							Street = "123 Main st"
						}
					},
					MvbaOwner = new Owner
					{
						Name = "Robert"
					}
				};
				var dest = new PropertyAccount
				{
					TaxRollOwner = new Owner
					{
						Address = new Address
						{
							State = "700 Jeffrey way"
						}
					}
				};
				var result = Populate(existing, dest);
				// ReSharper disable once PossibleNullReferenceException
				result.MvbaOwner.ShouldBeEqualTo(existing.MvbaOwner);
			}
		}
	}
}