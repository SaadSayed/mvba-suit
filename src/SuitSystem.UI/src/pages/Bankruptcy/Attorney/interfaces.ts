import * as yup from 'yup';
import { bankruptcyAttorneyValidation } from './Edit/Forms/validation';
import { IAddress } from "../../../app/interfaces/IAddress";
import { IPhone } from "../../../app/interfaces/IPhone";
import { IListOption } from '../../../app/interfaces/IListOption';

export interface IBankruptcyAttorney {
    id: string;
    bankruptcyCaseId: string;
    name: string;
    firmName: string;
    phone: IPhone;
    fax: IPhone;
    email: string;
    address: IAddress;
    isProSe: boolean;
    serviceType: IListOption;
    inactive: boolean;
    linkedParticipants: string[];
}

export type IBankruptcyAttorneyFormData = yup.Asserts<typeof bankruptcyAttorneyValidation>
export type IBankruptcyAttorneyFormNames = keyof IBankruptcyAttorneyFormData;