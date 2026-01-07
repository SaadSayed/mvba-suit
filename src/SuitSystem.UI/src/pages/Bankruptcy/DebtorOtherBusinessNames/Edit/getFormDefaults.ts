import { IDebtorOtherBusinessNames, IDebtorOtherBusinessNamesFormData } from "../interfaces";

export function getFormDefaults(debtor: IDebtorOtherBusinessNames): IDebtorOtherBusinessNamesFormData {
    return {
        DBAs: debtor.dBAs.join('\n'),
        FDBAs: debtor.fDBAs.join('\n'),
    };
}