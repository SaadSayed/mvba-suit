using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.Converters;

namespace SuitSystem.Web.Tests.Core.Domain.Converters.ConvertToEnterprisePropertyAccountTests
{
    [TestFixture]
	public class When_asked_to_ConvertTimeZonesToUTC
	{
		private static PropertyAccount Convert(PropertyAccount input)
		{
			ConvertToEnterprisePropertyAccount.ConvertTimeZonesToUTC(input);
			return input;
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_a_History_CreateDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
			{
                TaxRollOwner = new Owner(),
				History = new List<PropertyAccountHistory>
				{
					new PropertyAccountHistory
					{
						CreateDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
					}
				}
			};
			var result = Convert(input);
			result.History.First().CreateDate.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_a_History_CreateDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
			{
                TaxRollOwner = new Owner(),
                History = new List<PropertyAccountHistory>
				{
					new PropertyAccountHistory
					{
						CreateDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
					}
				}
			};
			var result = Convert(input);
			result.History.First().CreateDate.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_a_History_CreateDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
		{
			var input = new PropertyAccount
			{
                TaxRollOwner = new Owner(),
                History = new List<PropertyAccountHistory>
				{
					new PropertyAccountHistory
					{
						CreateDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
					}
				}
			};
			var result = Convert(input);
			result.History.First().CreateDate.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_a_History_DeletedDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
			{
                TaxRollOwner = new Owner(),
                History = new List<PropertyAccountHistory>
				{
					new PropertyAccountHistory
					{
						DeletedDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
					}
				}
			};
			var result = Convert(input);
            var propertyAccountHistory = result.History.First();
            Debug.Assert(!(propertyAccountHistory.DeletedDate is null));
            propertyAccountHistory.DeletedDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_a_History_DeletedDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
			{
                TaxRollOwner = new Owner(),
                History = new List<PropertyAccountHistory>
				{
					new PropertyAccountHistory
					{
						DeletedDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
					}
				}
			};
			var result = Convert(input);
            var propertyAccountHistory = result.History.First();
            Debug.Assert(!(propertyAccountHistory.DeletedDate is null));
            propertyAccountHistory.DeletedDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_a_History_DeletedDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
		{
			var input = new PropertyAccount
			{
                TaxRollOwner = new Owner(),
                History = new List<PropertyAccountHistory>
				{
					new PropertyAccountHistory
					{
						DeletedDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
					}
				}
			};
			var result = Convert(input);
            var propertyAccountHistory = result.History.First();
            Debug.Assert(!(propertyAccountHistory.DeletedDate is null));
            propertyAccountHistory.DeletedDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_a_History_TransactionDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
			{
                TaxRollOwner = new Owner(),
                History = new List<PropertyAccountHistory>
				{
					new PropertyAccountHistory
					{
						EventDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
					}
				}
			};
			var result = Convert(input);
            var propertyAccountHistory = result.History.First();
            Debug.Assert(!(propertyAccountHistory.EventDate is null));
            propertyAccountHistory.EventDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_a_History_TransactionDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner(),
                History = new List<PropertyAccountHistory>
				{
					new PropertyAccountHistory
					{
						EventDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
					}
				}
			};
			var result = Convert(input);
            var propertyAccountHistory = result.History.First();
            Debug.Assert(!(propertyAccountHistory.EventDate is null));
            propertyAccountHistory.EventDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_a_History_TransactionDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner(),
                History = new List<PropertyAccountHistory>
				{
					new PropertyAccountHistory
					{
						EventDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
					}
				}
			};
			var result = Convert(input);
            var propertyAccountHistory = result.History.First();
            Debug.Assert(!(propertyAccountHistory.EventDate is null));
            propertyAccountHistory.EventDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_a_TaxRecord_CurrentDueDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
			input.TaxRecords.Add(new TaxRecord());
			input.TaxRecords.First().CurrentDueDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
			var result = Convert(input);
			var taxRecord = result.TaxRecords.First();
            Debug.Assert(!(taxRecord.CurrentDueDate is null));
            taxRecord.CurrentDueDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_a_TaxRecord_CurrentDueDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.TaxRecords.Add(new TaxRecord());
			input.TaxRecords.First().CurrentDueDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
			var result = Convert(input);
            var taxRecord = result.TaxRecords.First();
            Debug.Assert(!(taxRecord.CurrentDueDate is null));
            taxRecord.CurrentDueDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_a_TaxRecord_CurrentDueDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.TaxRecords.Add(new TaxRecord());
			input.TaxRecords.First().CurrentDueDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
			var result = Convert(input);
			// ReSharper disable once PossibleInvalidOperationException
			result.TaxRecords.First().CurrentDueDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_a_TaxRecord_DelinquencyDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.TaxRecords.Add(new TaxRecord());
			input.TaxRecords.First().DelinquencyDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
			var result = Convert(input);
            var taxRecord = result.TaxRecords.First();
            Debug.Assert(!(taxRecord.DelinquencyDate is null));
            taxRecord.DelinquencyDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_a_TaxRecord_DelinquencyDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.TaxRecords.Add(new TaxRecord());
			input.TaxRecords.First().DelinquencyDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
			var result = Convert(input);
            var taxRecord = result.TaxRecords.First();
            Debug.Assert(!(taxRecord.DelinquencyDate is null));
            taxRecord.DelinquencyDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_a_TaxRecord_DelinquencyDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.TaxRecords.Add(new TaxRecord());
			input.TaxRecords.First().DelinquencyDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
			var result = Convert(input);
            var taxRecord = result.TaxRecords.First();
            Debug.Assert(!(taxRecord.DelinquencyDate is null));
            taxRecord.DelinquencyDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_a_TaxRecord_NextDueDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.TaxRecords.Add(new TaxRecord());
			input.TaxRecords.First().NextDueDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
			var result = Convert(input);
            var taxRecord = result.TaxRecords.First();
            Debug.Assert(!(taxRecord.NextDueDate is null));
            taxRecord.NextDueDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_a_TaxRecord_NextDueDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.TaxRecords.Add(new TaxRecord());
			input.TaxRecords.First().NextDueDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
			var result = Convert(input);
            var taxRecord = result.TaxRecords.First();
            Debug.Assert(!(taxRecord.NextDueDate is null));
            taxRecord.NextDueDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_a_TaxRecord_NextDueDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.TaxRecords.Add(new TaxRecord());
			input.TaxRecords.First().NextDueDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
			var result = Convert(input);
            var taxRecord = result.TaxRecords.First();
            Debug.Assert(!(taxRecord.NextDueDate is null));
            taxRecord.NextDueDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_ClientJudgmentDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local), InformationSource.TaxOffice);
			var result = Convert(input);
            Debug.Assert(!(result.ClientJudgmentDate is null));
            result.ClientJudgmentDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_ClientJudgmentDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified), InformationSource.TaxOffice);
			var result = Convert(input);
            Debug.Assert(!(result.ClientJudgmentDate is null));
            result.ClientJudgmentDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_ClientJudgmentDate_Kind_set_to__Utc__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc), InformationSource.TaxOffice);
			var result = Convert(input);
            Debug.Assert(!(result.ClientJudgmentDate is null));
            result.ClientJudgmentDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_ClientSitusAddress_EffectiveDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.SetSitusAddress(new Address
				{
					EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
				},
				InformationSource.TaxOffice);
			var result = Convert(input);
            Debug.Assert(result.ClientSitusAddress != null, "input.ClientSitusAddress != null");
            Debug.Assert(!(result.ClientSitusAddress.EffectiveDate is null));
            result.ClientSitusAddress.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_ClientSitusAddress_EffectiveDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.SetSitusAddress(new Address
				{
					EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
				},
				InformationSource.TaxOffice);
			var result = Convert(input);
            Debug.Assert(result.ClientSitusAddress != null, "input.ClientSitusAddress != null");
            Debug.Assert(!(result.ClientSitusAddress.EffectiveDate is null));
            result.ClientSitusAddress.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_ClientSitusAddress_EffectiveDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.SetSitusAddress(new Address
				{
					EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
				},
				InformationSource.TaxOffice);
			var result = Convert(input);
            Debug.Assert(result.ClientSitusAddress != null, "input.ClientSitusAddress != null");
            Debug.Assert(!(result.ClientSitusAddress.EffectiveDate is null));
            result.ClientSitusAddress.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_ClientSitusAddress_ReturnDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.SetSitusAddress(new Address
				{
					ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
				},
				InformationSource.TaxOffice);
			var result = Convert(input);
            Debug.Assert(result.ClientSitusAddress != null, "input.ClientSitusAddress != null");
            Debug.Assert(!(result.ClientSitusAddress.ReturnDate is null));
            result.ClientSitusAddress.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_ClientSitusAddress_ReturnDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.SetSitusAddress(new Address
				{
					ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
				},
				InformationSource.TaxOffice);
			var result = Convert(input);
            Debug.Assert(result.ClientSitusAddress != null, "input.ClientSitusAddress != null");
            Debug.Assert(!(result.ClientSitusAddress.ReturnDate is null));
            result.ClientSitusAddress.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_ClientSitusAddress_ReturnDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.SetSitusAddress(new Address
				{
					ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
				},
				InformationSource.TaxOffice);
			var result = Convert(input);
            Debug.Assert(result.ClientSitusAddress != null, "input.ClientSitusAddress != null");
            Debug.Assert(!(result.ClientSitusAddress.ReturnDate is null));
            result.ClientSitusAddress.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_MvbaJudgmentDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local), InformationSource.MVBA);
			var result = Convert(input);
            Debug.Assert(!(result.MvbaJudgmentDate is null));
            result.MvbaJudgmentDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_MvbaJudgmentDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified), InformationSource.MVBA);
			var result = Convert(input);
            Debug.Assert(!(result.MvbaJudgmentDate is null));
            result.MvbaJudgmentDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_MvbaJudgmentDate_Kind_set_to__Utc__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc), InformationSource.MVBA);
			var result = Convert(input);
            Debug.Assert(!(result.MvbaJudgmentDate is null));
            result.MvbaJudgmentDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_MvbaOwner_Address_EffectiveDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner(),
                MvbaOwner = new Owner
				{
					Address = new Address
					{
						EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local),
						AddressType = InformationSource.MVBA.DatabaseKey
					}
				}
			};
			var result = Convert(input);
            Debug.Assert(!(result.MvbaOwner is null));
            Debug.Assert(!(result.MvbaOwner.Address is null));
            Debug.Assert(!(result.MvbaOwner.Address.EffectiveDate is null));
            result.MvbaOwner.Address.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_MvbaOwner_Address_EffectiveDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
			{
                TaxRollOwner = new Owner(),
                MvbaOwner = new Owner
				{
					Address = new Address
					{
						EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified),
						AddressType = InformationSource.MVBA.DatabaseKey
					}
				}
			};
			var result = Convert(input);
            Debug.Assert(!(result.MvbaOwner is null));
            Debug.Assert(!(result.MvbaOwner.Address is null));
            Debug.Assert(!(result.MvbaOwner.Address.EffectiveDate is null));
            result.MvbaOwner.Address.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_MvbaOwner_Address_EffectiveDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
		{
			var input = new PropertyAccount
			{
                TaxRollOwner = new Owner(),
                MvbaOwner = new Owner
				{
					Address = new Address
					{
						EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc),
						AddressType = InformationSource.MVBA.DatabaseKey
					}
				}
			};
			var result = Convert(input);
            Debug.Assert(!(result.MvbaOwner is null));
            Debug.Assert(!(result.MvbaOwner.Address is null));
            Debug.Assert(!(result.MvbaOwner.Address.EffectiveDate is null));
            result.MvbaOwner.Address.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_MvbaOwner_Address_ReturnDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
			{
                TaxRollOwner = new Owner(),
                MvbaOwner = new Owner
				{
					Address = new Address
					{
						ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local),
						AddressType = InformationSource.MVBA.DatabaseKey
					}
				}
			};
			var result = Convert(input);
            Debug.Assert(!(result.MvbaOwner is null));
            Debug.Assert(!(result.MvbaOwner.Address is null));
            Debug.Assert(!(result.MvbaOwner.Address.ReturnDate is null));
            result.MvbaOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_MvbaOwner_Address_ReturnDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
			{
                TaxRollOwner = new Owner(),
                MvbaOwner = new Owner
				{
					Address = new Address
					{
						ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified),
						AddressType = InformationSource.MVBA.DatabaseKey
					}
				}
			};
			var result = Convert(input);
            Debug.Assert(!(result.MvbaOwner is null));
            Debug.Assert(!(result.MvbaOwner.Address is null));
            Debug.Assert(!(result.MvbaOwner.Address.ReturnDate is null));
            result.MvbaOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_MvbaOwner_Address_ReturnDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
		{
			var input = new PropertyAccount
			{
                TaxRollOwner = new Owner(),
                MvbaOwner = new Owner
				{
					Address = new Address
					{
						ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc),
						AddressType = InformationSource.MVBA.DatabaseKey
					}
				}
			};
			var result = Convert(input);
            Debug.Assert(!(result.MvbaOwner is null));
            Debug.Assert(!(result.MvbaOwner.Address is null));
            Debug.Assert(!(result.MvbaOwner.Address.ReturnDate is null));
            result.MvbaOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_MvbaOwner_ReturnDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
			{
                TaxRollOwner = new Owner(),
                MvbaOwner = new Owner
				{
					Address = new Address
					{
						AddressType = InformationSource.MVBA.DatabaseKey,
						ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
					}
				}
			};
			var result = Convert(input);
            Debug.Assert(!(result.MvbaOwner is null));
            Debug.Assert(!(result.MvbaOwner.Address is null));
            Debug.Assert(!(result.MvbaOwner.Address.ReturnDate is null));
            result.MvbaOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_MvbaOwner_ReturnDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
			{
                TaxRollOwner = new Owner(),
                MvbaOwner = new Owner
				{
					Address = new Address
					{
						AddressType = InformationSource.MVBA.DatabaseKey,
						ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
					}
				}
			};
			var result = Convert(input);
            Debug.Assert(!(result.MvbaOwner is null));
            Debug.Assert(!(result.MvbaOwner.Address is null));
            Debug.Assert(!(result.MvbaOwner.Address.ReturnDate is null));
            result.MvbaOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_MvbaOwner_ReturnDate_Kind_set_to__Utc__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
			{
                TaxRollOwner = new Owner(),
                MvbaOwner = new Owner
				{
					Address = new Address
					{
						AddressType = InformationSource.MVBA.DatabaseKey,
						ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
					}
				}
			};
			var result = Convert(input);
            Debug.Assert(!(result.MvbaOwner is null));
            Debug.Assert(!(result.MvbaOwner.Address is null));
            Debug.Assert(!(result.MvbaOwner.Address.ReturnDate is null));
            result.MvbaOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_MvbaSitusAddress_EffectiveDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
			input.SetSitusAddress(new Address
				{
					EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
				},
				InformationSource.MVBA);
			var result = Convert(input);
            Debug.Assert(!(result.MvbaSitusAddress is null));
            Debug.Assert(!(result.MvbaSitusAddress.EffectiveDate is null));
            result.MvbaSitusAddress.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_MvbaSitusAddress_EffectiveDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.SetSitusAddress(new Address
				{
					EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
				},
				InformationSource.MVBA);
			var result = Convert(input);
            Debug.Assert(!(result.MvbaSitusAddress is null));
            Debug.Assert(!(result.MvbaSitusAddress.EffectiveDate is null));
            result.MvbaSitusAddress.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_MvbaSitusAddress_EffectiveDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.SetSitusAddress(new Address
				{
					EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
				},
				InformationSource.MVBA);
			var result = Convert(input);
            Debug.Assert(!(result.MvbaSitusAddress is null));
            Debug.Assert(!(result.MvbaSitusAddress.EffectiveDate is null));
            result.MvbaSitusAddress.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_MvbaSitusAddress_ReturnDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.SetSitusAddress(new Address
				{
					ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
				},
				InformationSource.MVBA);
			var result = Convert(input);
            Debug.Assert(!(result.MvbaSitusAddress is null));
            Debug.Assert(!(result.MvbaSitusAddress.ReturnDate is null));
            result.MvbaSitusAddress.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_MvbaSitusAddress_ReturnDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.SetSitusAddress(new Address
				{
					ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
				},
				InformationSource.MVBA);
			var result = Convert(input);
            Debug.Assert(!(result.MvbaSitusAddress is null));
            Debug.Assert(!(result.MvbaSitusAddress.ReturnDate is null));
            result.MvbaSitusAddress.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_MvbaSitusAddress_ReturnDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            input.SetSitusAddress(new Address
				{
					ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
				},
				InformationSource.MVBA);
			var result = Convert(input);
            Debug.Assert(!(result.MvbaSitusAddress is null));
            Debug.Assert(!(result.MvbaSitusAddress.ReturnDate is null));
            result.MvbaSitusAddress.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_Primary_DataLoadDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            if (input.PrimaryDataLoad is null)
			{
				input.PrimaryDataLoad = new DataLoad();
			}

			input.PrimaryDataLoad.FileDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified);
			var result = Convert(input);
            Debug.Assert(!(result.PrimaryDataLoad is null));
            result.PrimaryDataLoad.FileDate.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_Primary_DataLoadDate_Kind_set_to__Utc__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            if (input.PrimaryDataLoad is null)
			{
				input.PrimaryDataLoad = new DataLoad();
			}

			input.PrimaryDataLoad.FileDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
			var result = Convert(input);
            Debug.Assert(!(result.PrimaryDataLoad is null));
            result.PrimaryDataLoad.FileDate.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_Secondary_DataLoadDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            if (input.OneOffDataLoad is null)
			{
				input.OneOffDataLoad = new DataLoad();
			}

			input.OneOffDataLoad.FileDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local);
			var result = Convert(input);
            Debug.Assert(!(result.OneOffDataLoad is null));
            result.OneOffDataLoad.FileDate.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_Secondary_DataLoadDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            if (input.PrimaryDataLoad is null)
			{
				input.OneOffDataLoad = new DataLoad();
			}

            Debug.Assert(input.OneOffDataLoad != null, "input.OneOffDataLoad != null");
            input.OneOffDataLoad.FileDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified);
			var result = Convert(input);
            Debug.Assert(!(result.OneOffDataLoad is null));
            result.OneOffDataLoad.FileDate.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_Secondary_DataLoadDate_Kind_set_to__Utc__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
            {
                TaxRollOwner = new Owner()
            };
            if (input.OneOffDataLoad is null)
			{
				input.OneOffDataLoad = new DataLoad();
			}

			input.OneOffDataLoad.FileDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
			var result = Convert(input);
            Debug.Assert(!(result.OneOffDataLoad is null));
            result.OneOffDataLoad.FileDate.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_TaxRollOwner_Address_EffectiveDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
			{
				TaxRollOwner = new Owner
				{
					Address = new Address
					{
						EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local),
						AddressType = InformationSource.TaxOffice.DatabaseKey
					}
				}
			};
			var result = Convert(input);
            Debug.Assert(!(result.TaxRollOwner.Address is null));
            Debug.Assert(!(result.TaxRollOwner.Address.EffectiveDate is null));
            result.TaxRollOwner.Address.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_TaxRollOwner_Address_EffectiveDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
			{
				TaxRollOwner = new Owner
				{
					Address = new Address
					{
						EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified),
						AddressType = InformationSource.TaxOffice.DatabaseKey
					}
				}
			};
			var result = Convert(input);
            Debug.Assert(!(result.TaxRollOwner.Address is null));
            Debug.Assert(!(result.TaxRollOwner.Address.EffectiveDate is null));
            result.TaxRollOwner.Address.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_TaxRollOwner_Address_EffectiveDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
		{
			var input = new PropertyAccount
			{
				TaxRollOwner = new Owner
				{
					Address = new Address
					{
						EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc),
						AddressType = InformationSource.TaxOffice.DatabaseKey
					}
				}
			};
			var result = Convert(input);
            Debug.Assert(!(result.TaxRollOwner.Address is null));
            Debug.Assert(!(result.TaxRollOwner.Address.EffectiveDate is null));
            result.TaxRollOwner.Address.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_TaxRollOwner_Address_ReturnDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
			{
				TaxRollOwner = new Owner
				{
					Address = new Address
					{
						ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local),
						AddressType = InformationSource.TaxOffice.DatabaseKey
					}
				}
			};
			var result = Convert(input);
            Debug.Assert(!(result.TaxRollOwner.Address is null));
            Debug.Assert(!(result.TaxRollOwner.Address.ReturnDate is null));
            result.TaxRollOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_TaxRollOwner_Address_ReturnDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
			{
				TaxRollOwner = new Owner
				{
					Address = new Address
					{
						ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified),
						AddressType = InformationSource.TaxOffice.DatabaseKey
					}
				}
			};
			var result = Convert(input);
            Debug.Assert(!(result.TaxRollOwner.Address is null));
            Debug.Assert(!(result.TaxRollOwner.Address.ReturnDate is null));
            result.TaxRollOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_TaxRollOwner_Address_ReturnDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
		{
			var input = new PropertyAccount
			{
				TaxRollOwner = new Owner
				{
					Address = new Address
					{
						ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc),
						AddressType = InformationSource.TaxOffice.DatabaseKey
					}
				}
			};
			var result = Convert(input);
            Debug.Assert(!(result.TaxRollOwner.Address is null));
            Debug.Assert(!(result.TaxRollOwner.Address.ReturnDate is null));
            result.TaxRollOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_TaxRollOwner_ReturnDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
			{
				TaxRollOwner = new Owner
				{
					Address = new Address
					{
						ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
					}
				}
			};
			var result = Convert(input);
            Debug.Assert(!(result.TaxRollOwner.Address is null));
            Debug.Assert(!(result.TaxRollOwner.Address.ReturnDate is null));
            result.TaxRollOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_TaxRollOwner_ReturnDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
			{
				TaxRollOwner = new Owner
				{
					Address = new Address
					{
						ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
					}
				}
			};
			var result = Convert(input);
            Debug.Assert(!(result.TaxRollOwner.Address is null));
            Debug.Assert(!(result.TaxRollOwner.Address.ReturnDate is null));
            result.TaxRollOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}

		[Test][Retry(2)]
		public void Given_a_PropertyAccount_with_TaxRollOwner_ReturnDate_Kind_set_to__Utc__Should_convert_that_field_to_UTC()
		{
			var input = new PropertyAccount
			{
				TaxRollOwner = new Owner
				{
					Address = new Address
					{
						ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
					}
				}
			};
			var result = Convert(input);
            Debug.Assert(!(result.TaxRollOwner.Address is null));
            Debug.Assert(!(result.TaxRollOwner.Address.ReturnDate is null));
            result.TaxRollOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
		}
	}
}
