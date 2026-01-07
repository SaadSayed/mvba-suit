using System;

using MvbaCore;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class Capacity : NamedConstant<Capacity>
	{
		public static readonly Capacity JudgmentLienholder = new Capacity(
			"judgmentlienholder",
			"Judgment Lienholder",
			"Judgment Lienholder",
			4,
			CapacityType.NoPersonalLiability,
			SuitCaseEntityType.JudgmentLienholder,
			true, x => true);
		public static readonly Capacity Lienholder = new Capacity(
			"lienholder",
			"Lienholder",
			"Lienholder",
			1,
			CapacityType.NoPersonalLiability,
			SuitCaseEntityType.Lienholder,
			true, x => true);
		public static readonly Capacity NoPersonalLiability = new Capacity(
			// ReSharper disable once StringLiteralTypo
			"nopersonalliablity",
			"No Personal Liability",
			"",
			3,
			CapacityType.NoPersonalLiability,
			SuitCaseEntityType.NoPersonalLiability,
			false, x => true);
		[DefaultKey]
		public static readonly Capacity PersonalLiability = new Capacity(
			// ReSharper disable once StringLiteralTypo
			"personalliablity",
			"Personal Liability",
			"",
			2,
			CapacityType.PersonalLiability,
			SuitCaseEntityType.Defendant,
			false, x => true);
		public static readonly Capacity Purchaser = new Capacity(
			"purchaser",
			"Purchaser",
			"",
			5,
			CapacityType.NoPersonalLiability,
			SuitCaseEntityType.Purchaser,
			true, x => x.SuitType == SuitType.TaxWarrant.Key);

		private readonly string _templateText;

		private Capacity(string key, string description, string templateText, int statisticsDisplayOrderNumber, 
			CapacityType type, SuitCaseEntityType caseEntityType, bool textShouldBeAddedToDefendantDescription, 
			Func<RavenSuitCase, bool> shouldBeAvailableForThisCase)
		{
			Description = description;
			_templateText = templateText;
			Type = type;
			CaseEntityType = caseEntityType;
			StatisticsDisplayOrderNumber = statisticsDisplayOrderNumber;
			CapacityValueShouldBeAddedToDefendantDescription = textShouldBeAddedToDefendantDescription;
			ShouldBeAvailableForThisCase = shouldBeAvailableForThisCase;
			Add(key, this);
		}

		public bool CapacityValueShouldBeAddedToDefendantDescription { get; }
		public string Description { get; }
		public Func<RavenSuitCase, bool> ShouldBeAvailableForThisCase { get; }
		public int StatisticsDisplayOrderNumber { get; }
		public string TemplateText => ((CapacityValueShouldBeAddedToDefendantDescription ? _templateText : "") + " " + Type.TemplateText).TrimStart();
		public CapacityType Type { get; }
		public SuitCaseEntityType CaseEntityType { get; }
	}
}