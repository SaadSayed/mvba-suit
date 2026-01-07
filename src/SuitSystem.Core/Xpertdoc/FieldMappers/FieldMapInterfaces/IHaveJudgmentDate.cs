using System;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveJudgmentDate
	{
		DateTime? JudgmentDate { get; set; }
	}

	public interface IHaveTaxCalculationMonthYear
	{
		string TaxCalculationMonthYear { get; set; }
	}

	public interface IHaveLetterDate
	{
		DateTime? LetterDate { get; set; }
	}

	public interface IHaveSetDateTime
	{
		DateTime? SetDate { get; set; }
		string SetTime { get; set; }
	}

	public interface IHaveCreateDate
	{
		DateTime CreateDate { get; set; }
	}

	public interface IHaveReferenceField
	{
		string Reference { get; set; }
	}

	public interface IHaveUserInitials
	{
		string UserInitials { get; set; }
	}

	public interface IHaveFileDate
	{
		DateTime? FileDate { get; set; }
	}

	public interface IHaveReturnDate
	{
		string ReturnDate { get; set; }
	}

	public interface IHaveSaleReturnDate
	{
		string ReturnDate { get; set; }
	}

	public interface IHaveNewspaper
	{
		string NewspaperName { get; set; }
	}

	public interface IHaveSaleNewspaperDetails
	{
		string NewspaperName { get; set; }
		DateTime? PublicationDate1 { get; set; }
		DateTime? PublicationDate2 { get; set; }
		DateTime? PublicationDate3 { get; set; }
	}

	public interface IHaveTaxDue
	{
		decimal TotalBaseTaxDue { get; set; }
		decimal TotalTaxDue { get; set; }
		decimal TotalTaxDueNext { get; set; }
		decimal TotalTaxDueThirdMonth { get; set; }
	}

	public interface IHaveCommonCoPlaintiffPetitionLanguage
	{
		bool HasPetitionLanguage { get; set; }
		string PetitionLanguage { get; set; }
		bool HasMunicipalLienCoPlaintiffAmount { get; set; }
	}

	public interface IHaveCommonCoPlaintiffJudgmentLanguage
	{
		bool HasJudgmentLanguage { get; set; }
		string JudgmentLanguage { get; set; }
	}
}