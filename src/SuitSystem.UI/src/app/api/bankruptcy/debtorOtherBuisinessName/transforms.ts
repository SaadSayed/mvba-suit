import { IDebtorOtherBusinessNames } from '../../../../pages/Bankruptcy/DebtorOtherBusinessNames/interfaces';
import { DebtorOtherBusinessNamesReactModel } from '../../../../TypeScript/DebtorOtherBusinessNamesReactModel';

export function APIToOtherBusinessNames(
    data: DebtorOtherBusinessNamesReactModel
): IDebtorOtherBusinessNames {
    return {
        id: data.BankruptcyCaseId,
        dBAs: data.DBAs,
        fDBAs: data.FDBAs
    };
}
 