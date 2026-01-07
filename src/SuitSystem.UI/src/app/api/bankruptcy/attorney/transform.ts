import { ServiceType } from '../../../../pages/Bankruptcy/Participant/interfaces';
import { APIToAddress } from '../../../utilities/address/conversionUtils';
import { APIToPhone } from '../../../utilities/phone/conversionUtils';
import { Request as CreateRequest  } from '../../../../TypeScript/BankruptcyAttorneysReactController.Create.request';
import { Request as UpdateRequest  } from '../../../../TypeScript/BankruptcyAttorneysReactController.Update.request';
import { phoneFormToAPIPhone } from '../../../../components/Form/PhoneWithExtension/phoneFormToAPIPhone';
import { faxFormToAPIFax } from '../../../../components/Form/FaxWithExtension/faxFormToAPIFax';
import { addressFormToAPIAddress, addressFormToAPIRequest } from '../../../utilities/address/addressFormToAPIAddress';
import { BankruptcyAttorneyReactModel } from '../../../../TypeScript/BankruptcyAttorneyReactModel';
import { IBankruptcyAttorney, IBankruptcyAttorneyFormData } from '../../../../pages/Bankruptcy/Attorney/interfaces';
import { APIKeyAndDescriptionToListOption } from '../../../utilities/listOption/APIKeyAndDescriptionToListOption';

export function APIToAttorney(
    attorney: BankruptcyAttorneyReactModel
): IBankruptcyAttorney {
    const { FirmName, Name, Phone, Fax, Email, Address } = attorney.ContactDetails;
    return {
        id: attorney.Id,
        bankruptcyCaseId: attorney.BankruptcyCaseId,
        name: Name,
        firmName: FirmName,
        phone: APIToPhone(Phone),
        fax: APIToPhone(Fax),
        email: Email,
        address: APIToAddress(Address),
        isProSe: attorney.IsProSe,
        serviceType: APIKeyAndDescriptionToListOption(attorney.ServiceType),
        linkedParticipants: attorney.LinkedParticipants,
        inactive: attorney.Inactive ?? false
    };
}

export function formDataToAPICreate(
    data: IBankruptcyAttorneyFormData,
    bankruptcyCaseId: string
): CreateRequest {
    return {
        BankruptcyCaseId: bankruptcyCaseId,
        Name: data.Name,
        FirmName: data.FirmName,
        Email: data.Email,
        Phone: phoneFormToAPIPhone<IBankruptcyAttorneyFormData>(data),
        Fax: faxFormToAPIFax<IBankruptcyAttorneyFormData>(data),
        ...addressFormToAPIRequest(data),
        ServiceTypeKey: data.ServiceType,
        LinkedParticipants: data.LinkedParticipants
    };
}


export function formDataToAPIUpdate(
    data: IBankruptcyAttorneyFormData,
    id: string
): UpdateRequest {
    return {
        Id: id,
        Name: data.Name,
        FirmName: data.FirmName,
        Email: data.Email,
        Phone: phoneFormToAPIPhone<IBankruptcyAttorneyFormData>(data),
        Fax: faxFormToAPIFax<IBankruptcyAttorneyFormData>(data),
        ...addressFormToAPIRequest(data),
        ServiceTypeKey: data.ServiceType,
        Inactive: data.Inactive,
        LinkedParticipants: data.LinkedParticipants
    };
}
