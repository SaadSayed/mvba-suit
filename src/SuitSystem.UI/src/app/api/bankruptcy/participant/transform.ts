import {
    IBankruptcyDebtorFormData,
    IBankruptcyParticipant,
    IBankruptcyParticipantFormData,
    ParticipantType,
    ServiceType
} from '../../../../pages/Bankruptcy/Participant/interfaces';
import { BankruptcyParticipantReactModel } from '../../../../TypeScript/BankruptcyParticipantReactModel';
import { APIToAddress } from '../../../utilities/address/conversionUtils';
import { APIToPhone } from '../../../utilities/phone/conversionUtils';

// Create Requests
import { Request as CreateRequest } from '../../../../TypeScript/BankruptcyParticipantsReactController.Create.request';
import{ Request as CreateCustomRequest } from '../../../../TypeScript/BankruptcyCustomParticipantsReactController.Create.request';
import { Request as TrusteeCreateRequest } from '../../../../TypeScript/BankruptcyTrusteesReactController.Create.request';
import { Request as USTrusteeCreateRequest } from '../../../../TypeScript/BankruptcyUSTrusteesReactController.Create.request';
import { Request as ClaimsAgentCreateRequest } from '../../../../TypeScript/BankruptcyClaimsAgentsReactController.Create.request';


// Update Requests 
import { Request as UpdateRequest } from '../../../../TypeScript/BankruptcyParticipantsReactController.Update.request';
import { Request as UpdateCustomRequest } from '../../../../TypeScript/BankruptcyCustomParticipantsReactController.Update.request';
import { Request as TrusteeUpdateRequest } from '../../../../TypeScript/BankruptcyTrusteesReactController.Update.request';
import { Request as USTrusteeUpdateRequest } from '../../../../TypeScript/BankruptcyUSTrusteesReactController.Update.request';
import { Request as ClaimsAgentUpdateRequest } from '../../../../TypeScript/BankruptcyClaimsAgentsReactController.Update.request';

// Debtors are special cases
import { Request as DebtorUpdateRequest } from '../../../../TypeScript/BankruptcyDebtorsReactController.Update.request';
import { Request as DebtorCreateRequest } from '../../../../TypeScript/BankruptcyDebtorsReactController.Create.request';

import { phoneFormToAPIPhone } from '../../../../components/Form/PhoneWithExtension/phoneFormToAPIPhone';
import { faxFormToAPIFax } from '../../../../components/Form/FaxWithExtension/faxFormToAPIFax';
import { addressFormToAPIAddress, addressFormToAPIRequest } from '../../../utilities/address/addressFormToAPIAddress';
import { APIKeyAndDescriptionToListOption } from '../../../utilities/listOption/APIKeyAndDescriptionToListOption';

export function APIToParticipantType(type: string): ParticipantType {
    switch (type) {
        case 'debtor':
            return 'debtor';
        case 'trustee':
            return 'trustee';
        case 'ustrustee':
            return 'ustrustee';
        default:
            return 'custom';
    }
}

export function APIToParticipant(
    participant: BankruptcyParticipantReactModel
): IBankruptcyParticipant {
    return {
        id: participant.Id,
        bankruptcyCaseId: participant.BankruptcyCaseId,
        name: participant.Name,
        email: participant.Email,
        ssn: participant.Ssn,
        corporateTaxId: participant.CorporateTaxId,
        akas: participant.AKAs,
        fkas: participant.FKAs,
        address: APIToAddress(participant.Address),
        participantType: APIKeyAndDescriptionToListOption(
            participant.ParticipantType
        ),
        serviceType: APIKeyAndDescriptionToListOption(participant.ServiceType),
        linkedAttorneys: participant.LinkedAttorneys ?? [],
        fax: APIToPhone(participant.Fax),
        phone: APIToPhone(participant.Phone),
        isProSe: participant.IsProSe
    };
}

export function formDataToAPICustomUpdate(
    data: IBankruptcyParticipantFormData,
    id: string
): UpdateCustomRequest {
    return {
        Id: id,
        Name: data.Name,
        CustomParticipantType: data.CustomParticipantType,
        Email: data.Email,
        ServiceTypeKey: data.ServiceType,
        ...addressFormToAPIRequest(data),
        Phone: phoneFormToAPIPhone<IBankruptcyParticipantFormData>(data),
        Fax: faxFormToAPIFax<IBankruptcyParticipantFormData>(data),
        LinkedAttorneys: data.LinkedAttorneys,
    }
}


export function formDataToAPICreate(
    data: IBankruptcyParticipantFormData,
    bankruptcyCaseId: string
): CreateRequest {
    return {
        BankruptcyCaseId: bankruptcyCaseId,
        Name: data.Name,
        Ssn: '',
        CorporateTaxId: '',
        Email: data.Email,
        AKAs: [],
        FKAs: [],
        IsProSe: data.ProsSe,
        ...addressFormToAPIRequest(data),
        ParticipantType: data.ParticipantType, // 'custom' | 'debtor' | 'trustee' | 'ustrustee';
        ServiceTypeKey: data.ServiceType, // 'electronic' | 'fax' | 'mail';
        LinkedAttorneys: data.LinkedAttorneys,
        Phone: phoneFormToAPIPhone<IBankruptcyParticipantFormData>(data),
        Fax: faxFormToAPIFax<IBankruptcyParticipantFormData>(data)
    };
}

export function formDataToAPIUpdate(
    data: IBankruptcyParticipantFormData,
    id: string
): UpdateRequest {
    return {
        Id: id,
        Name: data.Name,
        Ssn: data.Ssn,
        CorporateTaxId: data.CorporateTaxId,
        Email: data.Email,
        AKAs: data.AKAs.split('\n'),
        FKAs: data.FKAs.split('\n'),
        IsProSe: data.ProsSe,
        ...addressFormToAPIRequest(data),
        ParticipantType: data.ParticipantType, // 'custom' | 'debtor' | 'trustee' | 'ustrustee | 'claims-agent';
        // https://github.com/mvbalaw/mvba-suit/issues/582#issuecomment-2711591572
        CustomParticipantType: data.CustomParticipantType,
        ServiceTypeKey: data.ServiceType, // 'electronic' | 'fax' | 'mail';
        LinkedAttorneys: data.LinkedAttorneys,
        Phone: phoneFormToAPIPhone<IBankruptcyParticipantFormData>(data),
        Fax: faxFormToAPIFax<IBankruptcyParticipantFormData>(data)
    };
}

/**
 * We are futrue proofing these create fuctions. 
 */
export function formDataToAPICreateTrustee(
    data: IBankruptcyParticipantFormData,
    bankruptcyCaseId: string
): TrusteeCreateRequest {
    return formDataToAPICreate(data, bankruptcyCaseId)
}

export function formDataToAPICreateUSTrustee(
    data: IBankruptcyParticipantFormData,
    bankruptcyCaseId: string
): USTrusteeCreateRequest {
    return formDataToAPICreate(data, bankruptcyCaseId)
}

export function formDataToAPICreateClaimsAgent(
    data: IBankruptcyParticipantFormData,
    bankruptcyCaseId: string
): ClaimsAgentCreateRequest {
    return formDataToAPICreate(data, bankruptcyCaseId)
}

export function formDataToAPICreateCustom(
    data: IBankruptcyParticipantFormData,
    bankruptcyCaseId: string
): CreateCustomRequest {
    return {
        BankruptcyCaseId: bankruptcyCaseId,
        Name: data.Name,
        CustomParticipantType: data.CustomParticipantType,
        Email: data.Email,
        ...addressFormToAPIRequest(data),
        ServiceTypeKey: data.ServiceType, // 'electronic' | 'fax' | 'mail';
        LinkedAttorneys: data.LinkedAttorneys,
        Phone: phoneFormToAPIPhone<IBankruptcyParticipantFormData>(data),
        Fax: faxFormToAPIFax<IBankruptcyParticipantFormData>(data)
    };
}


/**
 * We are future proofing this function to allow for the possibility of
 * additional fields in the future.
 * @param data 
 * @param id 
 * @returns 
 */
export function formDataToAPIUpdateTrustee(
    data: IBankruptcyParticipantFormData,
    id: string
): TrusteeUpdateRequest {
    return formDataToAPIUpdate(data, id)
}

export function formDataToAPIUpdateUSTrustee(
    data: IBankruptcyParticipantFormData,
    id: string
): USTrusteeUpdateRequest {
    return formDataToAPIUpdate(data, id)
}

export function formDataToAPIUpdateClaimsAgent(
    data: IBankruptcyParticipantFormData,
    id: string
): ClaimsAgentUpdateRequest {
    return formDataToAPIUpdate(data, id)
}


export function formDataToAPIUpdateDebtor(
    data: IBankruptcyDebtorFormData,
    id: string
): DebtorUpdateRequest {
    return {
        Id: id,
        Name: data.Name,
        Ssn: data.Ssn,
        CorporateTaxId: data.CorporateTaxId,
        AKAs: data.AKAs.split('\n'),
        FKAs: data.FKAs.split('\n'),
        IsProSe: data.ProsSe,
        ...addressFormToAPIRequest(data),
        LinkedAttorneys: data.LinkedAttorneys
    };
}

export function formDataToAPICreateDebtor(
    data: IBankruptcyDebtorFormData,
    bankruptcyCaseId: string
): DebtorCreateRequest {
    return {
        BankruptcyCaseId: bankruptcyCaseId,
        Name: data.Name,
        Ssn: data.Ssn,
        CorporateTaxId: data.CorporateTaxId,
        AKAs: data.AKAs.split('\n'),
        FKAs: data.FKAs.split('\n'),
        IsProSe: data.ProsSe,
        ...addressFormToAPIRequest(data),
        LinkedAttorneys: data.LinkedAttorneys
    };
}
