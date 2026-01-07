import { putAPI } from '../../configuration/axiosMethodCalls';
import { IBankruptcyTract } from '../../../../pages/Bankruptcy/Tract/interfaces';
import { Request } from "../../../../TypeScript/BankruptcyTractsReactController.SetIsActive.request"
import { Alert } from "../../../../TypeScript/BankruptcyTractsReactController.SetIsActive.response"
import { BankruptcyTractAPI } from './constants';

export const setIsActive = async ({
    id,
   isActive,
  tract
}: {
    id: string,
    isActive:boolean,
    tract: IBankruptcyTract
   
}): Promise<IBankruptcyTract> => { 
    
    const request: Request = {
        IsActive: isActive,
        Id: id
    }
    try {
        await putAPI(BankruptcyTractAPI.SetIsActive, request);
        return {
            ...tract,
            isActive
        }

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
