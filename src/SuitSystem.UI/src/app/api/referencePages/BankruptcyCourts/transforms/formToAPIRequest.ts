import { IBankruptcyCourtFormData } from '../../../../../pages/reference/BankruptcyCourt/Edit/interfaces';
import { Request as CreateRequest } from '../../../../../TypeScript/BankruptcyCourtsController.Create.request';
import { Request as UpdateRequest } from '../../../../../TypeScript/BankruptcyCourtsController.Update.request';


export function formToAPICreate(data: IBankruptcyCourtFormData): CreateRequest {
    return { 
        City: data.City,
        District: data.District,
        Division: data.Division,
        StateKey: data.State,
    }
}

export function formToAPIUpdate(data: IBankruptcyCourtFormData, id: string): UpdateRequest {
    return { 
        ...formToAPICreate(data),
        Inactive: false,
        Id: id
    }
}