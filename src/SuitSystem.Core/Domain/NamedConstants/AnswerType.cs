using System;
using System.Collections.Generic;
using System.Linq;

using MvbaCore;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class AnswerType : NamedConstant<AnswerType>
	{
		[DefaultKey]
		public static readonly AnswerType AdLitem = new AnswerType("adlitem", "Ad Litem", "AD", true, true,
		                                                           defendants => defendants.Where(x => x.ServiceType == ServiceType.CitationByPosting || x.ServiceType == ServiceType.CitationByPublication));
		public static readonly AnswerType Disclaimer = new AnswerType("disclaimer", "Disclaimer", "DC", false, false,
		                                                              defendants => defendants.Where(x => x.ServiceType != ServiceType.CitationByPosting && x.ServiceType != ServiceType.CitationByPublication));
		public static readonly AnswerType GeneralDenial = new AnswerType("denial", "General Denial", "GD", true, true,
		                                                                 defendants => defendants.Where(x => x.ServiceType != ServiceType.CitationByPosting && x.ServiceType != ServiceType.CitationByPublication));
		public static readonly AnswerType Prose = new AnswerType("prose", "Pro Se", "PS", true, false,
		                                                         defendants => defendants.Where(x => x.ServiceType != ServiceType.CitationByPosting && x.ServiceType != ServiceType.CitationByPublication));
		public static readonly AnswerType WaiverOfService = new AnswerType("waiverofservice", "Waiver of Service", "WS", true, false,
		                                                                   defendants => defendants.Where(x => x.ServiceType != ServiceType.CitationByPosting && x.ServiceType != ServiceType.CitationByPublication));

		private AnswerType(string key, string description, string symbol, bool hasAnswer, bool needsAttorney, Func<IEnumerable<RavenSuitCaseDefendant>, IEnumerable<RavenSuitCaseDefendant>> defendantsForTheAnswerType)
		{
			Description = description;
			Symbol = symbol;
			HasAnswer = hasAnswer;
			NeedsAttorney = needsAttorney;
			DefendantsForTheAnswerType = defendantsForTheAnswerType;
			Add(key, this);
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public Func<IEnumerable<RavenSuitCaseDefendant>, IEnumerable<RavenSuitCaseDefendant>> DefendantsForTheAnswerType { get; }

		public string Description { get; }
		public bool HasAnswer { get; }
		public bool NeedsAttorney { get; }
		public string Symbol { get; }
	}
}