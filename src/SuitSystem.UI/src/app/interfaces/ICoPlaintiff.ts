import { IAddress } from "./IAddress";
import { IListOption } from "./IListOption";

// Type Guard.
export function isICoPlaintiff(coPlaintiff: ICoPlaintiff | ICoPlaintiffListItem): coPlaintiff is ICoPlaintiff {
    return (coPlaintiff as ICoPlaintiff).amountTypes !== undefined;
}

export interface ICoPlaintiffListItem {
    address: IAddress;
    contactPersonName: string;
    contactPersonTitle: string;
    name: string;
    id: string;
    isListCoPlaintiff: boolean;
    coPlaintiffType: IListOption;
    counties: IListOption[];
}

// This maps from API CommonCoPlaintiffModel
export interface ICoPlaintiff extends ICoPlaintiffListItem {
    includeInJudgment: boolean;
    includeInLetters: boolean;
    includeInPetition: boolean;
    judgmentLanguage: string;
    petitionLanguage: string;
    canDownloadLabel: boolean;
    amountTypes: ICoPlaintiffAmountType[];
    scheduleDisplayType: IListOption;
}

// This maps from API CoPlaintiffAmountTypeModel
export interface ICoPlaintiffAmountType {
    id: string;
    coPlaintiffId: string;
    description: string;
    fee: string;
    inactive: boolean;
}


