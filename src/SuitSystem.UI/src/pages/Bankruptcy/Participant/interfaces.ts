import * as yup from 'yup';
import { bankruptcyParticipantValidation } from './Edit/validation';
import { IAddress } from '../../../app/interfaces/IAddress';
import { IPhone } from '../../../app/interfaces/IPhone';
import { IListOption } from '../../../app/interfaces/IListOption';
import { bankruptcyDebtorValidation } from './EditDebtor/validation';

// TODO: https://github.com/mvbalaw/mvba-suit/issues/582#issuecomment-2711560456
export type ParticipantType = 'custom' | 'debtor' | 'trustee' | 'ustrustee';
export type ServiceType = 'electronic' | 'fax' | 'mail'; 

interface IBaseParticipant {
    id: string;
    bankruptcyCaseId: string;
    name: string;
    participantType: IListOption;
    address: IAddress;
    linkedAttorneys: string[];
    isProSe: boolean;
}

export interface IDebtor extends IBaseParticipant {
    ssn: string;
    corporateTaxId: string;
    akas: string[];
    fkas: string[];
}

export interface ITrustee extends IBaseParticipant {
    email: string;
    fax: IPhone;
    phone: IPhone;
    serviceType: IListOption;
}

/**
 * API property clarifications 
 * TODO: https://github.com/mvbalaw/mvba-suit/issues/582#issuecomment-2711553889
 */
export interface IBankruptcyParticipant extends IDebtor, ITrustee {
}

export type IBankruptcyParticipantFormData = yup.Asserts<typeof bankruptcyParticipantValidation>
export type IBankruptcyParticipantFormNames = keyof IBankruptcyParticipantFormData;

export type IBankruptcyDebtorFormData = yup.Asserts<typeof bankruptcyDebtorValidation>
export type IBankruptcyDebtorFormNames = keyof IBankruptcyDebtorFormData;