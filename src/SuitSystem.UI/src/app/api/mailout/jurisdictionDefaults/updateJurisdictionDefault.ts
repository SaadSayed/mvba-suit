import Debug from 'debug';
import { JurisdictionDefaultModel } from '../../../../TypeScript/JurisdictionDefaultModel';
import { IJurisdictionDefaultFormData } from "../../../../pages/Mailouts/JurisdictionDefaults/DefaultSettings/interfaces";
import { IJurisdictionDefault } from '../../../../pages/Mailouts/JurisdictionDefaults/interfaces';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseModel } from '../../utils';
import { JurisdictionDefaultAPI } from './constants';
import { APIToJurisdictionDefault } from './transforms';
import { ReactResponseModel } from '../../../../TypeScript/JurisdictionDefaultsController.Update.response';
import { Request } from '../../../../TypeScript/JurisdictionDefaultsController.Update.request';
const log = Debug('api:mailouts:updateJursidictionDefault');

export const updateJurisdictionDefault = async (
    id: string,
   data: IJurisdictionDefaultFormData
): Promise<IJurisdictionDefault> => { 
    const request: Request = {
        Id: id,
        ContactType: data.ContactType ?? '',
        ContactName: data.ContactName,
        ContactPhone: data.ContactPhone ?? '',
        ContactFax: data.ContactFax ?? '',
        ContactEmail: data.Email ?? '',
        LetterName: data.LetterName ?? '',
        PayName: data.PayName ?? '',
        PaymentInformation: data.PaymentInformation ?? '',
        ElectronicPayment: data.ElectronicPayment ?? '',
        PayInPerson: data.PayInPerson ?? '',
        SpecialParagraph1: data.SpecialParagraph1 ?? '',
        SpecialParagraph2: data.SpecialParagraph2 ?? '', 
        Holds: data.Holds ?? [],
        SpecialInstructions: data.SpecialInstructions ?? '',

        // Spanish Versions
        LetterNameSpanish: data.LetterNameSpanish ?? '',
        PaymentInformationSpanish: data.PaymentInformationSpanish ?? '',
        ElectronicPaymentSpanish: data.ElectronicPaymentSpanish ?? '',
        PayInPersonSpanish: data.PayInPersonSpanish ?? '',
        SpecialParagraph1Spanish: data.SpecialParagraph1Spanish ?? '',
        SpecialParagraph2Spanish: data.SpecialParagraph2Spanish ?? '',
    }
    try {
        const response = await putAPI(JurisdictionDefaultAPI.Update, request);
        log(`get by id: ${id} `, response.data);
        const responseData: ReactResponseModel<JurisdictionDefaultModel> = response.data;
        checkResponseModel<JurisdictionDefaultModel>(responseData);
        const Item = responseData.Item;
        return APIToJurisdictionDefault(Item);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
