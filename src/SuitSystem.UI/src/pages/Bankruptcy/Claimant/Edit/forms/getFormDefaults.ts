import { IBankruptcyClaimant, IBankruptcyClaimantFormData } from "../../interfaces";


export function getFormDefaults(claimant?: IBankruptcyClaimant): IBankruptcyClaimantFormData {
    return {
        Jurisidiction: claimant?.jurisdiction.label ?? '',
        IsFullClaimant: claimant?.isFullClaimant ?? false,
        ClientNoticeStatus: claimant?.clientNoticeStatus?.value ?? '',
        Comment:  '', // https://github.com/mvbalaw/mvba-suit/issues/583#issuecomment-2767389927
    }
}