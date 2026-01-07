import { MassMailPropertyAccountModel } from "../../../../../TypeScript/MassMailPropertyAccountModel";
import { IMassMailPropertyAccount } from "../../../../../pages/Mailouts/WorkOrders/RunHistory/interface";
import { validateAndAlert } from "./validateAndAlert";

export function APIToMassMailPropertyAccount(account: MassMailPropertyAccountModel): IMassMailPropertyAccount {
    //validateAndAlert(account ?? {}, "Work Order Property Account");
    
    return {
        id: account.AccountNumber,
        accountNumber: account.AccountNumber,
        geoNumber: account.GeoNumber,
        assessedName: account.AssessedName
    }
}