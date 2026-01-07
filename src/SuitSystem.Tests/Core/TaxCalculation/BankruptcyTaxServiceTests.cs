using System;
using System.Collections.Generic;
using System.Linq;

using MediatR;

using MvbaCore.FileSystem;
using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;

namespace SuitSystem.Tests.Core.TaxCalculation
{
    [TestFixture]
    [Explicit]
    public class BankruptcyTaxServiceTests
	{
		private IRepository _repository;
		private IFileSystemService _fileSystemService;
		private IMediator _mediator;

		[SetUp]
		public void BeforeEachTest()
		{
		
			_repository = IoCUtility.GetInstance<IRepository>();
			_fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
			_mediator = IoCUtility.GetInstance<IMediator>();
		}


		[Test][Retry(2)]
		public void CalculateTaxForCase()
		{
			
			//var inputs = GetAFewCaseIds();
			var inputs = GetCasesFromFile("BankruptcyCasesToFix.csv");

			const string outputFileName = "BankruptcyTaxCalculations.csv";
			const string outputDetailFileName = "BankruptcyTaxCalculationsDetail.csv";

			_mediator.DeleteFile(outputFileName);
			_mediator.DeleteFile(outputDetailFileName);

			_fileSystemService.AppendAllText(outputFileName, "BankruptcyCase_id,PropertyAccount_id,Subjurisdiction_id,CalcDate,BaseTax,TotalDue\r\n");
			_fileSystemService.AppendAllText(outputDetailFileName, "BankruptcyCase_id,PropertyAccount_id,Subjurisdiction_id,CalcDate,TaxYear,BaseTax,TotalDue\r\n");

			var count = 0;
			var caseCount = 0;
			foreach (var caseDate in inputs.Select(x => new{ Case = _repository.TryGet<BankruptcyCase>(x.CaseId),
			                                                 x.CalcDate}))
			{								

				caseCount++;
				if (caseCount % 100 == 0)
				{
					Console.WriteLine("Starting case {0}", caseCount);
				}

				var @case = caseDate.Case;
				
				if (@case is null)
				{
					return;
				}
				CalculationDate calculationDate = caseDate.CalcDate;

				_mediator.Send(new UpdateBankruptcyTaxRecordCurrentTotalDues.Request(@case, calculationDate)).Wait();
				foreach (var taxRecord in from tract in @case.BankruptcyTracts
				                          from propertyAccount in tract.BankruptcyPropertyAccounts
				                          from taxRecord in propertyAccount.BankruptcyTaxRecords
				                          select taxRecord)
				{
					_fileSystemService.AppendAllText(outputDetailFileName, $"{@case.Id}, {taxRecord.BankruptcyPropertyAccount.Id}, {taxRecord.Subjurisdiction.Id}, {calculationDate}, {taxRecord.TaxYear}, {taxRecord.BaseTax}, {taxRecord.CurrentTotalDue}\r\n");
				}

				var taxRecords = @case.BankruptcyTracts.SelectMany(x => x.BankruptcyPropertyAccounts).SelectMany(propertyAccount => propertyAccount.BankruptcyClaimTaxRecords.Count != 0
									? propertyAccount.BankruptcyClaimTaxRecords : propertyAccount.BankruptcyTaxRecords.Cast<IBankruptcyTaxRecord>());

				var propertyAccountSubjurisdictionTaxRecords = taxRecords.GroupBy(x => x.BankruptcyPropertyAccount.Id + "," + x.Subjurisdiction.Id).ToList();

				var output = from propertyAccountSubjurisdictionTaxRecordList in propertyAccountSubjurisdictionTaxRecords
					let subjurisdiction = propertyAccountSubjurisdictionTaxRecordList.First().Subjurisdiction
					let propertyAccount = propertyAccountSubjurisdictionTaxRecordList.First().BankruptcyPropertyAccount
					let baseTax = propertyAccountSubjurisdictionTaxRecordList.Sum(x => x.BaseTax)
					let totalDue = propertyAccountSubjurisdictionTaxRecordList.Sum(x => x.CurrentTotalDue)
					select $"{@case.Id}, {propertyAccount.Id}, {subjurisdiction.Id}, {calculationDate}, {baseTax}, {totalDue}\r\n";

				foreach (var line in output)
				{
					count++;
					if (count % 1000 == 0)
					{
						Console.WriteLine("Output Line Count: {0}", count);
					}
					_fileSystemService.AppendAllText(outputFileName, line);
				}
			}
		}
		
		[Test][Retry(2)]
		public void TestGetCasesFromFile()
		{
			var inputs = GetCasesFromFile("BankruptcyCasesToFix.csv");
			foreach (var input in inputs)
			{
				Console.WriteLine("BankruptcyCase_id: {0}, CalcDate: {1}", input.CaseId, input.CalcDate);
			}
		}


		private IEnumerable<InputRecord> GetCasesFromFile(string inputFileName)
		{
			ICommaDelimitedDataConverter converter = new CommaDelimitedDataConverter();
			string[] inputLines;
			try
			{
				inputLines = _fileSystemService.ReadAllLines(inputFileName);
			}
			catch (Exception e)
			{
				throw new ArgumentException("Unable to parse file '" + inputFileName + "'", e);
			}

			var rawRecords = converter.Convert(inputLines);

			var result = rawRecords
                .Select(rawRecord => new InputRecord
				{
					CaseId = rawRecord["BankruptcyCaseId"].ToInt32(),
					CalcDate = rawRecord["CalcDate"].ToDateTime()
				})
                .ToList();

			return result;
		}

		private class InputRecord
		{
			public int CaseId;
			public DateTime CalcDate;
		}
	}
}