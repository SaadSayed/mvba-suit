using System;
using System.Collections.Generic;
using System.Linq;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Tests.Core.Fakes;

using Address = SuitSystem.Core.Common.Messaging.SuitSystem.Messages.Address;
using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Web.Tests.Service.SubstantialAccountService
{
	public class SubstantialListAccountData
	{
		internal const string JurisdictionKey = "L10070";
		private readonly Random _rand = new Random();
		private int _enterpriseId = 1;

        public EnterprisePropertyAccount[] CreateRandomData()
		{
			var cachingRepository = new RepositoryFake();
			var repository = (IRepository)cachingRepository;
			var jurisdiction = new Jurisdiction
			{
				JurisdictionCode = JurisdictionKey
			};
			repository.Save(jurisdiction);

			var subjurisdiction = new Subjurisdiction
			{
				SubjurisdictionCode = "X1",
				Jurisdiction = jurisdiction,
				IsClient = true,
				IsSelectForProcessing = true
			};
			repository.Save(subjurisdiction);

			var jurisdictionBTotalsBucketPriorities = BTotalsBucketType.GetAll().Select(x => new JurisdictionBTotalsBucketPriority
			{
				BTotalsBucketType = x
			});
			var mediator = IoCUtility.GetInstance<IMediator>();
			var subjurisdictionCache = mediator.GetSubjurisdictionCache();
			subjurisdictionCache.Add(subjurisdiction);			
			var accounts = Enumerable.Range(0, 100)
				.Select(x => CreateRandomPropertyAccount(subjurisdictionCache))
				.ToList();

			var converter = IoCUtility.GetInstance<ConvertToEnterprisePropertyAccount>();
			var unsortedData = accounts
				.Select(x => converter.Convert(x, jurisdictionBTotalsBucketPriorities, subjurisdictionCache).Item1)
				.ToArray();
			var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
			using (var session = ravenDbRepository.OpenSessionForUpdate)
			{
				foreach (var propertyAccount in unsortedData)
				{
					session.Store(propertyAccount);
				}
				session.SaveChanges("set up substantial list account data for test");
			}
			return unsortedData.ToArray();
		}

		public static EnterprisePropertyAccount GetFirstPropertyAccount()
		{
			var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
			using (var session = ravenDbRepository.OpenSessionForQuery)
			{
				return session.Query<PropertyAccountRow, PropertyAccountIndex>()
					.Customize(x => x.WaitForNonStaleResults(TimeSpan.FromMinutes(15)))
					.OfType<EnterprisePropertyAccount>()
					// ReSharper disable once ReturnValueOfPureMethodIsNotUsed
					.FirstOrDefault();
			}
		} 

		private PropertyAccount CreateRandomPropertyAccount(SubjurisdictionCache subjurisdictionCache)
		{
			var names = new[] { "bob", "mary", "john" };
			const string accountNumbers = "abcdefghijk";
			var propertyTypes = PropertyAccountType.GetAll().Select(x => x.Key).ToArray();
			var propertyAccount = CreateDefaultPropertyAccount();
			var jurisdiction = new Jurisdiction
			{ 
				JurisdictionCode = propertyAccount.JurisdictionKey
			};
			foreach (var subjurisdictionKey in propertyAccount.TaxRecords.Select(x => x.SubjurisdictionKey).Where(x => !subjurisdictionCache.ContainsKey(key:x)).Distinct().ToList())
			{
				var subjurisdiction = new Subjurisdiction
				{
					Jurisdiction = jurisdiction,
					SubjurisdictionCode = new SubjurisdictionKey(subjurisdictionKey).SubjurisdictionCode
				};
				subjurisdictionCache.Add(subjurisdiction);
			}
			propertyAccount.TaxRollOwner.Name = names[_rand.Next(0, names.Length)];
			propertyAccount.AccountNumber = accountNumbers.Substring(_rand.Next(0, accountNumbers.Length), 1) + _enterpriseId++;
			propertyAccount.PropertyType = propertyTypes[_rand.Next(0, propertyTypes.Length)];

			var decimalProperties = typeof(PropertyAccount).GetProperties().Where(x => x.PropertyType == typeof(decimal)).ToArray();
			foreach (var property in decimalProperties)
			{
				decimal value = _rand.Next(100, 1000);
				property.SetValue(propertyAccount, value);
			}
			return propertyAccount;
		}

		public SubstantialListQueryModel CreateRandomQueryModel()
		{
            var boolProperties = typeof(SubstantialListQueryModel).GetProperties().Where(x => x.PropertyType == typeof(bool)).ToArray();
			var queryModel = new SubstantialListQueryModel();
			foreach (var property in boolProperties.Where(x => GetRandomBool()).Where(x=>x.CanWrite))
			{
				property.SetValue(queryModel, true);
			}
			queryModel.SelectSubjurisdictions = false;
			queryModel.PropertyTypes = PropertyAccountType.GetAll().Select(x => x.Key).ToList();
			return queryModel;
            bool GetRandomBool() => (_rand.Next() & 1) == 1;
        }

		private static PropertyAccount CreateDefaultPropertyAccount()
		{
			const string jurisdictionKey = JurisdictionKey;
			var defaultPropertyAccount = new PropertyAccount
			{
				AccountNumber = "R22767",
				PrimaryDataLoad = new DataLoad {
					FileDate = "2016-01-11T00:00:00.0000000".GetDate(),
					DataLoadFileName = "L018006A",
				},
//				Id = 274314,
				GeoNumber = "",
				History = new List<PropertyAccountHistory>
				{
					new PropertyAccountHistory
					{
						CreateDate = DateTime.Parse("2008-01-24T13:59:20.0000000"),
						DeletedDate = null,
						DeletingUser = null,
						Description = "1-24-2008 DL/VL",
						EventDate = DateTime.Parse("2008-01-24T00:00:00.0000000"),
						TypeCode = PropertyAccountHistoryType.Comment.Description,
						User = "69"
					},
                    new PropertyAccountHistory
                    {
                        CreateDate = DateTime.Parse("2009-12-11T11:12:25.0000000"),
                        DeletedDate = null,
                        DeletingUser = null,
                        Description = "12/11/2009 Ellen Talkington, lienholder checking to see if taxes paid. Call tax office. (214) 559-9102 plh",
                        EventDate = DateTime.Parse("2009-12-11T00:00:00.0000000"),
                        TypeCode = PropertyAccountHistoryType.Comment.Description,
                        User = "phooper"
                    }
                },
				Holds = new List<PropertyAccountHold>(),
				JurisdictionKey = jurisdictionKey,
				LegalDescription = "THE HIGHLANDS LTS 27-31 ACRES 2.49",
				MvbaOwner = null,
				TaxRollOwner = new Owner
				{
					Name = "TALKINGTON, CLEMENT M",
					Address = new Address
					{
						AddressType = "Tax Office",
						CareOf = null,
						City = "Clifton",
						EffectiveDate = DateTime.Parse("2007-04-22T00:00:00.0000000"),
						ReturnDate = null,
						State = "TX",
						Street = "124 Private Road 1610b",
						ZipCode = "76634",
						ZipPlus = "4710"
					}
				},
				PropertyType = "Real",
				TaxRecords = new List<TaxRecord>
				{
					new TaxRecord
					{
						BaseTax = 1720.58m,
						CancelIndicator = CancelIndicatorType.No.Key,
						DelinquencyDate = DateTime.Parse("2010-02-01T00:00:00.0000000"),
						InterestSinkingTax = 0.0m,
						MaintenanceOperationsTax = 0.0m,
						CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
						CurrentPenaltyDue = 206.47m,
						CurrentInterestDue = 1256.02m,
						CurrentFeeSource = "3307 Fee",
						CurrentFeeDue = 477.46m,
						CurrentTotalDue = 3660.53m,
						NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
						NextPenaltyDue = 206.47m,
						NextInterestDue = 1273.23m,
						NextFeeSource = "3307 Fee",
						NextFeeDue = 480.04m,
						NextTotalDue = 3680.32m,
						PaidIndicator = "No",
						RollbackIndicator = "N",
						SubjurisdictionKey = Subjurisdiction.CreateKey(JurisdictionKey, "147"),
						TaxYear = 2009,
					},
					new TaxRecord
					{
						BaseTax = 720.58m,
						CancelIndicator = CancelIndicatorType.No.Key,
						DelinquencyDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
						InterestSinkingTax = 0.0m,
						MaintenanceOperationsTax = 0.0m,
						CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
						CurrentPenaltyDue = 106.47m,
						CurrentInterestDue = 256.02m,
						CurrentFeeSource = null,
						CurrentFeeDue = 0,
						CurrentTotalDue = 1083.07m,
						NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
						NextPenaltyDue = 156.47m,
						NextInterestDue = 356.02m,
						NextFeeSource = null,
						NextFeeDue = 0,
						NextTotalDue = 1233.07m,
						PaidIndicator = "No",
						RollbackIndicator = "N",
						SubjurisdictionKey = Subjurisdiction.CreateKey(JurisdictionKey, "147"),
						TaxYear = 2014,
					},
					new TaxRecord
					{
						BaseTax = 720.58m,
						CancelIndicator = CancelIndicatorType.No.Key,
						DelinquencyDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
						InterestSinkingTax = 0.0m,
						MaintenanceOperationsTax = 0.0m,
						CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
						CurrentPenaltyDue = 106.47m,
						CurrentInterestDue = 256.02m,
						CurrentFeeSource = "3307 Fee",
						CurrentFeeDue = 177.46m,
						CurrentTotalDue = 1260.53m,
						NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
						NextPenaltyDue = 156.47m,
						NextInterestDue = 356.02m,
						NextFeeSource = "3307 Fee",
						NextFeeDue = 277.46m,
						NextTotalDue = 1510.53m,
						PaidIndicator = "No",
						RollbackIndicator = "N",
						SubjurisdictionKey = Subjurisdiction.CreateKey(JurisdictionKey, "147"),
						TaxYear = 2015,
					},
					new TaxRecord
					{
						BaseTax = 2460.53m,
						CancelIndicator = CancelIndicatorType.No.Key,
						DelinquencyDate = DateTime.Parse("2017-02-01T00:00:00.0000000"),
						InterestSinkingTax = 0.0m,
						MaintenanceOperationsTax = 0.0m,
						CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
						CurrentPenaltyDue = 0,
						CurrentInterestDue = 0,
						CurrentFeeSource = null,
						CurrentFeeDue = 0,
						CurrentTotalDue = 2460.53m,
						NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
						NextPenaltyDue = 0,
						NextInterestDue = 0,
						NextFeeSource = null,
						NextFeeDue = 0,
						NextTotalDue = 2460.53m,
						PaidIndicator = "No",
						RollbackIndicator = "N",
						SubjurisdictionKey = Subjurisdiction.CreateKey(JurisdictionKey, "147"),
						TaxYear = 2016,
					}
				}
			};
			defaultPropertyAccount.SetBankruptcyCaseNumber("", defaultPropertyAccount.LegalInfoSource);
			defaultPropertyAccount.SetJudgmentDate(null, defaultPropertyAccount.LegalInfoSource);
			defaultPropertyAccount.SetJudgmentFromYear(0, defaultPropertyAccount.LegalInfoSource);
			defaultPropertyAccount.SetJudgmentToYear(0, defaultPropertyAccount.LegalInfoSource);
			defaultPropertyAccount.SetSuitCauseNumber("", defaultPropertyAccount.LegalInfoSource);
			defaultPropertyAccount.SetSitusAddress(new Address
			{
				CareOf = null,
				City = null,
				EffectiveDate = null,
				ReturnDate = null,
				State = null,
				Street = "124 PR 1610B",
				ZipCode = null,
				ZipPlus = null
			}, InformationSource.TaxOffice);
			return defaultPropertyAccount;

		}

	}
}