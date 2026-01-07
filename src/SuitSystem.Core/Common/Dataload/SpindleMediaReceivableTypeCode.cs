using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
	public class SpindleMediaReceivableTypeCode : NamedConstant<SpindleMediaReceivableTypeCode>
	{
		[DefaultKey]
		public static readonly SpindleMediaReceivableTypeCode Levy = new SpindleMediaReceivableTypeCode("001", "Levy", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode OmittedPropertyInterest = new SpindleMediaReceivableTypeCode("002", "Omitted Property Interest", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode Court = new SpindleMediaReceivableTypeCode("003", "Court", HowToHandleAmount.Fee);
		public static readonly SpindleMediaReceivableTypeCode Abstract = new SpindleMediaReceivableTypeCode("004", "Abstract", HowToHandleAmount.Abstract);
		public static readonly SpindleMediaReceivableTypeCode Fee2525d = new SpindleMediaReceivableTypeCode("005", "25.25(d)", HowToHandleAmount.Levy);

		public static readonly SpindleMediaReceivableTypeCode LateAg = new SpindleMediaReceivableTypeCode("007", "LateAg", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode BankruptcyInterest = new SpindleMediaReceivableTypeCode("008", "Bankruptcy Interest", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode Fee3301d = new SpindleMediaReceivableTypeCode("009", "33.01(d)", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode Fee3206b = new SpindleMediaReceivableTypeCode("010", "32.06(b)", HowToHandleAmount.Levy);

		public static readonly SpindleMediaReceivableTypeCode VitEscrow = new SpindleMediaReceivableTypeCode("012", "VIT Escrow", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode VitFilePenalty = new SpindleMediaReceivableTypeCode("013", "VIT File Penalty", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode VitFileFine = new SpindleMediaReceivableTypeCode("014", "VIT File Fine", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode EscrowAmount = new SpindleMediaReceivableTypeCode("015", "Escrow Amount", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode NonSufficientFunds = new SpindleMediaReceivableTypeCode("016", "Non-sufficient Funds", HowToHandleAmount.Fee);
		public static readonly SpindleMediaReceivableTypeCode OverpayRefund = new SpindleMediaReceivableTypeCode("017", "Overpay Refund", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode Certificate = new SpindleMediaReceivableTypeCode("018", "Certificate", HowToHandleAmount.Fee);
		public static readonly SpindleMediaReceivableTypeCode RecalcRefund = new SpindleMediaReceivableTypeCode("019", "Recalc Refund", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode DeferredAmountOver5Percent = new SpindleMediaReceivableTypeCode("020", "Deferred Amount Over 5%", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode NA = new SpindleMediaReceivableTypeCode("021", "NA", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode OverridePenalty = new SpindleMediaReceivableTypeCode("022", "Override Penalty", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode OverrideInterest = new SpindleMediaReceivableTypeCode("023", "Override Interest", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode OverrideCollectionFees = new SpindleMediaReceivableTypeCode("024", "Override Collection Fees", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode AgLevy = new SpindleMediaReceivableTypeCode("025", "Ag Levy", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode AgInterest = new SpindleMediaReceivableTypeCode("026", "Ag Interest", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode VitPaymentPenalty = new SpindleMediaReceivableTypeCode("027", "VIT Payment Penalty", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode VitPaymentFine = new SpindleMediaReceivableTypeCode("028", "VIT Payment Fine", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode VitPaymentEscrow = new SpindleMediaReceivableTypeCode("029", "VIT Payment Escrow", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode CertificateSearchVoid = new SpindleMediaReceivableTypeCode("030", "Certificate/Search VOID", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode AbstractRecordingFee = new SpindleMediaReceivableTypeCode("031", "Abstract Recording Fee", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode AdditionalService = new SpindleMediaReceivableTypeCode("032", "Additional Service", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode CertifiedMail = new SpindleMediaReceivableTypeCode("033", "Certified Mail", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode DeedRecording = new SpindleMediaReceivableTypeCode("034", "Deed Recording", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode Execution = new SpindleMediaReceivableTypeCode("035", "Execution", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode ExecutionService = new SpindleMediaReceivableTypeCode("036", "Execution Service", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode FilingFee = new SpindleMediaReceivableTypeCode("037", "Filing Fee", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode InterventionFee = new SpindleMediaReceivableTypeCode("038", "Intervention Fee", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode OrderOfSale = new SpindleMediaReceivableTypeCode("039", "Order of Sale", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode Postage = new SpindleMediaReceivableTypeCode("040", "Postage", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode Publication = new SpindleMediaReceivableTypeCode("041", "Publication", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode RefundedInError = new SpindleMediaReceivableTypeCode("042", "Refunded In Error", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode Research = new SpindleMediaReceivableTypeCode("043", "Research", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode SecretaryOfState = new SpindleMediaReceivableTypeCode("044", "Secretary of State", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode ConstablesFees = new SpindleMediaReceivableTypeCode("045", "Constable's Fees", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode TaxMaster = new SpindleMediaReceivableTypeCode("046", "Tax Master", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode TitleSearch = new SpindleMediaReceivableTypeCode("047", "Title Search", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode LegalFees = new SpindleMediaReceivableTypeCode("048", "Legal Fees", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode Levee = new SpindleMediaReceivableTypeCode("049", "Levee", HowToHandleAmount.Levy);
		// ReSharper disable once IdentifierTypo
		public static readonly SpindleMediaReceivableTypeCode LateFreeport = new SpindleMediaReceivableTypeCode("050", "Late Freeport", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode TaxCommission = new SpindleMediaReceivableTypeCode("051", "Tax Commission", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode BeerTax = new SpindleMediaReceivableTypeCode("052", "Beer Tax", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode ReceiptFee = new SpindleMediaReceivableTypeCode("053", "Receipt Fee", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode RenditionPenalty = new SpindleMediaReceivableTypeCode("054", "Rendition Penalty", HowToHandleAmount.Bpp);
		public static readonly SpindleMediaReceivableTypeCode RenditionFraud = new SpindleMediaReceivableTypeCode("055", "Rendition Fraud", HowToHandleAmount.Bpp);
		public static readonly SpindleMediaReceivableTypeCode ExcessProceeds = new SpindleMediaReceivableTypeCode("056", "Excess Proceeds", HowToHandleAmount.Levy);
		public static readonly SpindleMediaReceivableTypeCode PidAssessment = new SpindleMediaReceivableTypeCode("118", "PID assessment", HowToHandleAmount.Levy);

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Description { get; }
		public HowToHandleAmount Handling { get; }

		private SpindleMediaReceivableTypeCode(string key, string description, HowToHandleAmount handling)
		{
			Description = description;
			Handling = handling;
			Add(key, this);
		}

		public enum HowToHandleAmount
		{
			Ignore,
			Levy,
			Abstract,
			Fee,
			Bpp
		}
	}
}