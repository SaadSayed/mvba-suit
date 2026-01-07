using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;

using Case = SuitSystem.Core.Domain.Case;
using Tract = SuitSystem.Core.Domain.Tract;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class JurisdictionTaxSummaryConverterTests
	{
		[TestFixture]
		public class When_asked_to_sum_up_taxes_grouped_by_jurisdiction : IntegrationTestBase
		{
			private const int TaxYearToBeExcluded = 2008;
			private ConvertToJurisdictionTaxSummaryModelForTemplatesList _converter;
			private string _jurisdictionName;
			private Address _mailingAddress;
			private IList<string> _partyNames;
			private List<JurisdictionTaxSummaryModelForTemplates> _result;
			private string _subjurisdictionName1;
			private string _subjurisdictionName2;
			private TractPropertyAccount _tractPropertyAccount1;
			private TractPropertyAccount _tractPropertyAccount2;
			private IList<Tract> _tracts;
			private TaxRecordSource _taxRecordSource;
			private int _expectedNumberOfJurisdictions;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_converter = IoCUtility.GetInstance<ConvertToJurisdictionTaxSummaryModelForTemplatesList>();
				_taxRecordSource = TaxRecordSource.TractTaxRecordsSourceOnly;
			}

			[Test][Retry(2)]
			public void Given_a_list_of_tracts_for_jurisdiction_where_subjurisdictions_are_plaintiffs()
			{
				Test.Given(_converter)
					.When(Asked_to_get_taxes_by_jurisdictions)
					.With(List_of_tracts_with_Jurisdiction_with_SAP)
					.Expect(Call_to_convert_address_to_contact_details)
					.Expect(Call_to_convert_accounts_to_parties)
					.Should(Return_jurisdiction_with_SAP_tax_summary_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_list_to_tracts()
			{
				Test.Given(_converter)
					.When(Asked_to_get_taxes_by_jurisdictions)
					.With(List_of_tracts)
					.Expect(Call_to_convert_address_to_contact_details)
					.Should(Return_jurisdiction_tax_summary_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_list_to_tracts_where_nothing_is_due__Should_not_include_zero_due_jurisdictions_in_the_result()
			{
				Test.Given(_converter)
					.When(Asked_to_get_taxes_by_jurisdictions)
					.With(List_of_tracts)
					.With(Zero_total_due)
					.Should(Return_jurisdiction_tax_summary_list)
					.Verify();
			}

			private void Zero_total_due()
			{
				foreach (var tract in _tracts)
				{
					foreach (var tpa in tract.TractPropertyAccounts)
					{
						foreach (var tr in tpa.TractTaxRecords)
						{
							tr.CalculatedAmounts.CurrentMonth.TotalDue = 0;
						}
					}
				}
				_expectedNumberOfJurisdictions = 0;
			}

			private void Asked_to_get_taxes_by_jurisdictions()
			{
				_result = _converter.Convert(_tracts, TaxYearToBeExcluded, _taxRecordSource, null).ToList();
			}

			private void Call_to_convert_accounts_to_parties()
			{
				_partyNames.Add(_subjurisdictionName1);
				_partyNames.Add(_subjurisdictionName2);
				_jurisdictionName = _partyNames.CombineAsEnglishSentence();
			}

			private static void Call_to_convert_address_to_contact_details()
			{
			}

			private void List_of_tracts()
			{
				var tract = new Tract
					{
						Id = 1,
						AccountNumber = "A1"
					};

				_mailingAddress = new Address
					{
						Street = "700 Jeffrey Way"
					};
				_jurisdictionName = "J1";
				_tractPropertyAccount1 = new TractPropertyAccount
					{
						Id = 2,
						AccountNumber = "A2",
						Jurisdiction = new Jurisdiction
							{
								Id = 1,
								ContractLongName = _jurisdictionName,
								MailingAddress = _mailingAddress
							}
					};
				var tractTaxRecord = new TractTaxRecord
				                     {
					                     Id = 1,
					                     TaxYear = 2010,
					                     BaseTax = 20.0m
				                     };
				tractTaxRecord.CalculatedAmounts.CurrentMonth.TotalDue = 20.0m;
				tractTaxRecord.Subjurisdiction = new Subjurisdiction
				                                 {
					                                 Id = 2,
					                                 ContractStatus = ContractStatus.Active,
													 Jurisdiction = _tractPropertyAccount1.Jurisdiction
				                                 };
				_tractPropertyAccount1.TractTaxRecords.Add(tractTaxRecord);
				tract.TractPropertyAccounts.Add(_tractPropertyAccount1);
				_tractPropertyAccount2 = new TractPropertyAccount
					{
						Id = 3,
						AccountNumber = "A3",
						Jurisdiction = new Jurisdiction
							{
								Id = 1,
								ContractLongName = _jurisdictionName,
								MailingAddress = _mailingAddress
							}
					};
				var taxRecord2 = new TractTaxRecord
				                {
					                Id = 2,
					                TaxYear = 2010,
					                BaseTax = 10.0m,
					                Subjurisdiction = new Subjurisdiction
					                                  {
						                                  Id = 2,
						                                  ContractStatus = ContractStatus.Active,
														  Jurisdiction = _tractPropertyAccount2.Jurisdiction,
														  SuitName = "Subj2"
					                                  }
				                };
				taxRecord2.CalculatedAmounts.CurrentMonth.TotalDue = 10.0m;
				_tractPropertyAccount2.TractTaxRecords.Add(taxRecord2);
				tract.TractPropertyAccounts.Add(_tractPropertyAccount2);
				var inactiveTractPropertyAccount1 = new TractPropertyAccount
					{
						Id = 2,
						AccountNumber = "A2",
						Jurisdiction = new Jurisdiction
							{
								Id = 1,
								ContractLongName = _jurisdictionName,
								MailingAddress = _mailingAddress
							}
					};
				var taxRecord1 = new TractTaxRecord
				                {
					                Id = 1,
					                TaxYear = 2010,
					                BaseTax = 20.0m,
					                Subjurisdiction = new Subjurisdiction
					                                  {
						                                  Id = 2,
						                                  ContractStatus = ContractStatus.Active,
						                                  Jurisdiction = _tractPropertyAccount2.Jurisdiction,
						                                  SuitName = "Subj2"
					                                  }
				                };
				taxRecord1.CalculatedAmounts.CurrentMonth.TotalDue = 20.0m;
				inactiveTractPropertyAccount1.TractTaxRecords.Add(taxRecord1);
				tract.TractPropertyAccounts.Add(inactiveTractPropertyAccount1);
				var inactiveTractPropertyAccount2 = new TractPropertyAccount
					{
						Id = 3,
						AccountNumber = "A3",
						Jurisdiction = new Jurisdiction
							{
								Id = 1,
								ContractLongName = _jurisdictionName,
								MailingAddress = _mailingAddress
							}
					};
				var inactiveTaxRecord2 = new TractTaxRecord
				                {
					                Id = 2,
					                TaxYear = 2010,
					                BaseTax = 10.0m,
					                Subjurisdiction = new Subjurisdiction
					                                  {
						                                  Id = 2,
						                                  ContractStatus = ContractStatus.Active,
						                                  Jurisdiction = _tractPropertyAccount2.Jurisdiction,
						                                  SuitName = "Subj2"
					                                  }
				                };
				inactiveTaxRecord2.CalculatedAmounts.CurrentMonth.TotalDue = 10.0m;
				inactiveTractPropertyAccount2.TractTaxRecords.Add(inactiveTaxRecord2);
				tract.TractPropertyAccounts.Add(inactiveTractPropertyAccount2);

				_tracts = new List<Tract>
					{
						tract
					};
				_expectedNumberOfJurisdictions = 1;
			}

			private void List_of_tracts_with_Jurisdiction_with_SAP()
			{
				_partyNames = new List<string>();

				var tract = new Tract
					{
						Id = 1,
						AccountNumber = "A1",
						Case = new Case
							{
								SuitType = SuitType.Suit
							}
					};

				_mailingAddress = new Address
					{
						Street = "700 Jeffrey Way"
					};
				_jurisdictionName = _partyNames.CombineAsEnglishSentence();
				_subjurisdictionName1 = "S1";
				_subjurisdictionName2 = "S2";
				_tractPropertyAccount1 = new TractPropertyAccount
					{
						Id = 2,
						AccountNumber = "A2",
						Jurisdiction = new Jurisdiction
							{
								Id = 1,
								ContractLongName = _jurisdictionName,
								MailingAddress = _mailingAddress,
								SubjurisdictionsArePlaintiffs = true
							}
					};
				var tractTaxRecord1 = new TractTaxRecord
				                     {
					                     Id = 1,
					                     TaxYear = 2010,
					                     BaseTax = 20.0m,
					                     Subjurisdiction = new Subjurisdiction
					                                       {
						                                       Id = 2,
						                                       SuitName = _subjurisdictionName1,
						                                       ContractStatus = ContractStatus.Active,
															   Jurisdiction = _tractPropertyAccount1.Jurisdiction
					                                       }
				                     };
				tractTaxRecord1.CalculatedAmounts.CurrentMonth.TotalDue = 20.0m;
				_tractPropertyAccount1.TractTaxRecords.Add(tractTaxRecord1);
				var tractTaxRecord = new TractTaxRecord
				                     {
					                     Id = 2,
					                     TaxYear = 2010,
					                     BaseTax = 25.0m,
					                     Subjurisdiction = new Subjurisdiction
					                                       {
						                                       Id = 3,
						                                       SuitName = _subjurisdictionName2,
						                                       ContractStatus = ContractStatus.Active,
						                                       Jurisdiction = _tractPropertyAccount1.Jurisdiction
					                                       }
				                     };
				tractTaxRecord.CalculatedAmounts.CurrentMonth.TotalDue = 25.0m;
				_tractPropertyAccount1.TractTaxRecords.Add(tractTaxRecord);
				tract.TractPropertyAccounts.Add(_tractPropertyAccount1);

				_tractPropertyAccount2 = new TractPropertyAccount
					{
						Id = 3,
						AccountNumber = "A3",
						Jurisdiction = new Jurisdiction
							{
								Id = 1,
								ContractLongName = _jurisdictionName,
								MailingAddress = _mailingAddress,
								SubjurisdictionsArePlaintiffs = true
							}
					};
				var taxRecord2 = new TractTaxRecord
				                {
					                Id = 2,
					                TaxYear = 2010,
					                BaseTax = 10.0m,
					                Subjurisdiction = new Subjurisdiction
					                                  {
						                                  Id = 2,
						                                  SuitName = _subjurisdictionName1,
						                                  ContractStatus = ContractStatus.Active,
						                                  Jurisdiction = _tractPropertyAccount2.Jurisdiction
					                                  }
				                };
				taxRecord2.CalculatedAmounts.CurrentMonth.TotalDue = 10.0m;
				_tractPropertyAccount2.TractTaxRecords.Add(taxRecord2);
				var taxRecord2B = new TractTaxRecord
				                {
					                Id = 3,
					                TaxYear = 2010,
					                BaseTax = 10.0m,
					                Subjurisdiction = new Subjurisdiction
					                                  {
						                                  Id = 3,
						                                  SuitName = _subjurisdictionName2,
						                                  ContractStatus = ContractStatus.Active,
						                                  Jurisdiction = _tractPropertyAccount2.Jurisdiction
					                                  }
				                };
				taxRecord2B.CalculatedAmounts.CurrentMonth.TotalDue = 10.0m;
				_tractPropertyAccount2.TractTaxRecords.Add(taxRecord2B);
				tract.TractPropertyAccounts.Add(_tractPropertyAccount2);
				var inactiveTractPropertyAccount1 = new TractPropertyAccount
					{
						Id = 2,
						AccountNumber = "A2",
						Jurisdiction = new Jurisdiction
							{
								Id = 1,
								ContractLongName = _jurisdictionName,
								MailingAddress = _mailingAddress,
								SubjurisdictionsArePlaintiffs = true
							}
					};
				var taxRecord1A = new TractTaxRecord
				                {
					                Id = 1,
					                TaxYear = 2010,
					                BaseTax = 20.0m,
					                Subjurisdiction = new Subjurisdiction
					                                  {
						                                  Id = 2,
						                                  SuitName = _subjurisdictionName1,
						                                  ContractStatus = ContractStatus.Active,
														  Jurisdiction = inactiveTractPropertyAccount1.Jurisdiction
					                                  }
				                };
				taxRecord1A.CalculatedAmounts.CurrentMonth.TotalDue = 20.0m;
				inactiveTractPropertyAccount1.TractTaxRecords.Add(taxRecord1A);
				var taxRecord1B = new TractTaxRecord
				                {
					                Id = 2,
					                TaxYear = 2010,
					                BaseTax = 25.0m,
					                Subjurisdiction = new Subjurisdiction
					                                  {
						                                  Id = 3,
						                                  SuitName = _subjurisdictionName2,
						                                  ContractStatus = ContractStatus.Active,
														  Jurisdiction = inactiveTractPropertyAccount1.Jurisdiction
					                                  }
				                };
				taxRecord1B.CalculatedAmounts.CurrentMonth.TotalDue = 25.0m;
				inactiveTractPropertyAccount1.TractTaxRecords.Add(taxRecord1B);
				tract.TractPropertyAccounts.Add(inactiveTractPropertyAccount1);

				var inactiveTractPropertyAccount2 = new TractPropertyAccount
					{
						Id = 3,
						AccountNumber = "A3",
						Jurisdiction = new Jurisdiction
							{
								Id = 1,
								ContractLongName = _jurisdictionName,
								MailingAddress = _mailingAddress,
								SubjurisdictionsArePlaintiffs = true
							}
					};
				var taxRecord2A = new TractTaxRecord
				                {
					                Id = 2,
					                TaxYear = 2010,
					                BaseTax = 10.0m,
					                Subjurisdiction = new Subjurisdiction
					                                  {
						                                  Id = 2,
						                                  SuitName = _subjurisdictionName1,
						                                  ContractStatus = ContractStatus.Active,
														  Jurisdiction = inactiveTractPropertyAccount2.Jurisdiction
					                                  }
				                };
				taxRecord2A.CalculatedAmounts.CurrentMonth.TotalDue = 10.0m;
				inactiveTractPropertyAccount2.TractTaxRecords.Add(taxRecord2A);
				var inactiveTaxRecord2B = new TractTaxRecord
				                {
					                Id = 3,
					                TaxYear = 2010,
					                BaseTax = 10.0m,
					                Subjurisdiction = new Subjurisdiction
					                                  {
						                                  Id = 3,
						                                  SuitName = _subjurisdictionName2,
						                                  ContractStatus = ContractStatus.Active,
														  Jurisdiction = inactiveTractPropertyAccount2.Jurisdiction
					                                  }
				                };
				inactiveTaxRecord2B.CalculatedAmounts.CurrentMonth.TotalDue = 10.0m;
				inactiveTractPropertyAccount2.TractTaxRecords.Add(inactiveTaxRecord2B);
				tract.TractPropertyAccounts.Add(inactiveTractPropertyAccount2);

				_tracts = new List<Tract>
					{
						tract
					};
				_expectedNumberOfJurisdictions = 1;
			}

			private void Return_jurisdiction_tax_summary_list()
			{
				_result.Count.ShouldBeEqualTo(_expectedNumberOfJurisdictions);
				if (_result.Count == 1)
				{
					_result[0].Name.ShouldBeEqualTo(_jurisdictionName);
					_result[0].MailingAddress.ShouldBeEqualTo(_mailingAddress.ToLetterAddress());
					_result[0].TotalAmountDue.ShouldBeEqualTo(30.0m);
				}
			}

			private void Return_jurisdiction_with_SAP_tax_summary_list()
			{
				_result.Count.ShouldBeEqualTo(_expectedNumberOfJurisdictions);
				if (_result.Count == 1)
				{
					_result[0].Name.ShouldBeEqualTo(_jurisdictionName);
					_result[0].MailingAddress.ShouldBeEqualTo(_mailingAddress.ToLetterAddress());
					_result[0].TotalAmountDue.ShouldBeEqualTo(65.0m);
				}
			}
		}
	}
}