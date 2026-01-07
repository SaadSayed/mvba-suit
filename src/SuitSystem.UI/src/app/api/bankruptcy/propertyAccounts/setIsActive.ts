import { putAPI } from '../../configuration/axiosMethodCalls';
import { IBankruptcyTract } from '../../../../pages/Bankruptcy/Tract/interfaces';
import { Request } from "../../../../TypeScript/BankruptcyPropertyAccountsReactController.SetIsActive.request"
import { Alert } from "../../../../TypeScript/BankruptcyPropertyAccountsReactController.SetIsActive.response"
import { BankruptcyPropertyAccountAPI } from './constants';
import { IBankruptcyPropertyAccount } from '../../../../pages/Bankruptcy/PropertyAccount/interfaces';

export const setIsActive = async ({
    id,
   isActive,
  account
}: {
    id: string,
    isActive:boolean,
    account: IBankruptcyPropertyAccount
   
}): Promise<IBankruptcyPropertyAccount> => { 
    
    const request: Request = {
        IsActive: isActive,
        Id: id
    }
    try {
        await putAPI(BankruptcyPropertyAccountAPI.SetIsActive, request);
        return {
            ...account,
            isActive
        }

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
