using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class RetainReason : NamedConstant<RetainReason>
	{
		[DefaultKey]
		public static readonly RetainReason ActivelyProsecuting = new RetainReason("activelyprosecuting", "Actively Prosecuting",
			"{0} are still actively prosecuting this case");
		public static readonly RetainReason WillReissue = new RetainReason("willreissue", "Service: Will Reissue",
			"{0} will reissue a citation to {1} and anticipate service within 60 days. Upon completion of all service, {0} will seek a hearing at the earliest possible date");

		public static readonly RetainReason HaveReissued = new RetainReason("havereissued", "Service: Have Reissued",
			"{0} {2} issued citation to {1} and anticipate service within 60 days. Upon completion of all service, {0} will seek a hearing at the earliest possible date");

		public static readonly RetainReason CiteByPost = new RetainReason("citebypost", "Service: Cite by Post",
			"Service on some of the defendants in this cause will be had by posting of citation, in accordance with Rule 117a of the Texas Rules of Civil Procedure. Sufficient time for any defendant so cited to make an answer will not have elapsed by the set date for dismissal for want of prosecution");
		
		public static readonly RetainReason BadService = new RetainReason("badservice", "Service: Bad Service",
			"{0} have caused a citation to be issued for {1} and return of citation was defective. Citation will be reissued within 60 days. Upon completion of all service, {0} will seek a hearing at the earliest possible date");

		public static readonly RetainReason AdditionalDefendantsFound = new RetainReason("additionaldefendantsfound", "Additional Defendants Found",
			"{0} have recently discovered that additional defendants should be made party to this lawsuit. Therefore, {0} find it necessary to issue a citation to such defendants. Upon completion of all service, {0} will seek a hearing at the earliest possible date");

		public static readonly RetainReason NewOwners = new RetainReason("newowners", "New Owners",
			"Property involved in this lawsuit has been recently conveyed and the new owners must be served with citation. Upon completion of all service, {0} will seek a hearing at the earliest possible date");

		public static readonly RetainReason CurrentPayoutAgreement = new RetainReason("currentpayoutagreement", "Current Payout Agreement",
			"An installment agreement for payment of the delinquent taxes, appended hereto as “Exhibit A,” has been executed and is current by its terms at this time. {0} {3} that this cause be retained until a satisfactory payment history has been established and all costs of court have been paid");

		public static readonly RetainReason Bankruptcy = new RetainReason("bankruptcy", "Bankruptcy",
			"The property involved in this lawsuit is part of a bankruptcy estate, and as such is subject to the automatic stay of the Bankruptcy Court. Under such automatic stay, any proceeding, even dismissal by the Court, constitutes a violation of the automatic stay");

		private RetainReason(string key, string description, string documentText)
		{
			Add(key, this);
			Description = description;
			DocumentText = documentText;
		}

		public string GetMessage(string parties, string defendants, string hasHaveParties, string requestString)
		{
			return string.Format(DocumentText, parties, defendants, hasHaveParties, requestString);
		}

		public string Description { get; }
		// ReSharper disable once MemberCanBePrivate.Global
		public string DocumentText { get; }
	}
}