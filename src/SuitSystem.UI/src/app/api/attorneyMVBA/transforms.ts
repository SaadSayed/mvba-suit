import { AttorneyReactModel } from '../../../TypeScript/AttorneyReactModel';
import { BankruptcyAttorneyReactModel } from '../../../TypeScript/BankruptcyAttorneyReactModel';
import { IMVBAAttorney } from '../../stores/attorneyMVBA/interfaces';
import { APIToAddress } from '../../utilities/address/conversionUtils';
import { APIKeyAndDescriptionToListOption } from '../../utilities/listOption/APIKeyAndDescriptionToListOption';

export function APIToMVBAAttorney(api: AttorneyReactModel): IMVBAAttorney {
    return {
        barNumber: api.BarNumber,
        signatureEmail: api.SignatureEmail,
        gender: APIKeyAndDescriptionToListOption(api.Gender),
        email: api.Email,
        name: api.Name,
        eFileTexasServiceContactGuid: api.EFileTexasServiceContactGuid,
        eFileTexasGuid: api.EFileTexasGuid,
        id: api.Key,
        eFileTexasServiceContactEmail: api.EFileTexasServiceContactEmail,
        isDefaultBankruptcyAttorney: api.IsDefaultBankruptcyAttorney,
        mailingAddress: APIToAddress(api.MailingAddress)
    };
}
