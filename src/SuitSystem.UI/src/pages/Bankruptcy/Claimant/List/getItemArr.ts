import { formatDate } from '../../../../app/utilities/date/formatDate';
import { formatCurrency } from '../../../../components/Form/Currency/CurrencyInput';
import { IBankruptcyClaimant } from '../interfaces';

export function getItemArr(claimant: IBankruptcyClaimant): string[] {
    
    // Extracting jurisdiction and notice of appearance date
    // Assuming claimant.jurisdiction is an object with a label property
    const noticeOfAppearance =
        claimant.summaries.length > 0
            ? claimant.summaries.find((s) => s.label === 'Notice of Appearance')
            : undefined;
    const noticeOfAppearanceDate = noticeOfAppearance
        ? formatDate(noticeOfAppearance.eventDate)
        : '';

    // Extracting proof of claim and admin expense claim details
    // Assuming claimant.summaries contains these details
    // Adjust the logic if the structure is different
    const proofOfClaim =
        claimant.summaries.length > 0
            ? claimant.summaries.find((s) => s.label === 'Proof of Claim')
            : undefined;
    const proofOfClaimDate = proofOfClaim
        ? formatDate(proofOfClaim.eventDate)
        : '';
    const proofOfClaimBaseTax = proofOfClaim
        ? formatCurrency(proofOfClaim.baseTax)
        : '';
    const proofOfClaimAmount = proofOfClaim
        ? formatCurrency(proofOfClaim.totalAmountClaimed)
        : '';

    // Assuming admin expense claim is also part of claimant.summaries
    // Adjust the logic if the structure is different       
    const AdminExpenseClaim =
        claimant.summaries.length > 0
            ? claimant.summaries.find((s) => s.label === 'Admin Expense Claim')
            : undefined;
    const adminExpenseClaimDate = AdminExpenseClaim
        ? formatDate(AdminExpenseClaim.eventDate)
        : '';
    const adminExpenseClaimBaseTax = AdminExpenseClaim
        ? formatCurrency(AdminExpenseClaim.baseTax)
        : '';
    
    // Assuming totalAmountClaimed is the total tax for admin expense claim
    const adminExpenseClaimTotalTax = AdminExpenseClaim
        ? formatCurrency(AdminExpenseClaim.totalAmountClaimed)
        : '';
    return [
        claimant.jurisdiction?.label,
        noticeOfAppearanceDate,
        proofOfClaimDate,
        proofOfClaimBaseTax,
        proofOfClaimAmount,
        adminExpenseClaimDate,
        adminExpenseClaimBaseTax,
        adminExpenseClaimTotalTax,
        claimant.clientNoticeStatus.label
    ];
}
