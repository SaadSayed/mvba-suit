import { Request as UpdateRequest } from '../../../../../TypeScript/CommonClaimsAgentsReactController.Update.request';
import { Request as CreateRequest } from '../../../../../TypeScript/CommonClaimsAgentsReactController.Create.request';
import { phoneFormToAPIPhone } from '../../../../../components/Form/PhoneWithExtension/phoneFormToAPIPhone';
import { IClaimAgentFormData } from '../../../../../pages/reference/claimsAgents/Edit/interfaces';

export function formDataToAPICreate(data: IClaimAgentFormData): CreateRequest {
    return {
        AgentName: data.AgentName,
        MailingAddress: {
            CareOf: data.MailAddressCareOf,
            City: data.MailAddressCity,
            StateKey: data.MailAddressState,
            Street: data.MailAddressStreet,
            ZipCode: data.MailAddressZipCode,
            ZipPlus: data.MailAddressZipPlus
        },
        ShippingAddress: {
            CareOf: data.ShippingAddressCareOf,
            City: data.ShippingAddressCity,
            StateKey: data.ShippingAddressState,
            Street: data.ShippingAddressStreet,
            ZipCode: data.ShippingAddressZipCode,
            ZipPlus: data.ShippingAddressZipPlus
        },
        Phone: phoneFormToAPIPhone(data),
        Website: data.Website ?? ''
    };
}

export function formDataToAPIUpdate(data: any, id: string): UpdateRequest {
    return {
        Id: id,
        Inactive: false,
        ...formDataToAPICreate(data)
    };
}
