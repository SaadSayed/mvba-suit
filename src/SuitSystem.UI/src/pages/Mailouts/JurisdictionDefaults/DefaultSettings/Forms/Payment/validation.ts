import { validateInput } from "../../../../../../components/Form/validateSchema";
import { PAYMENT_FORM_NAMES } from "./PAYMENT_FORM_NAMES";
import * as yup from 'yup';

export const paymentValidation = {
    LetterName: validateInput(),
    PayName: validateInput("Pay Name is required"),
    PaymentInformation: validateInput(),
    ElectronicPayment: validateInput (),
    PayInPerson: validateInput   (),
    SpecialParagraph1: validateInput (),
    SpecialParagraph2: validateInput ()
}

export const spanishPaymentValidation = {
    LetterNameSpanish: validateInput(),
    PaymentInformationSpanish: validateInput(),
    ElectronicPaymentSpanish: validateInput(),
    PayInPersonSpanish: validateInput(),
    SpecialParagraph1Spanish: validateInput(),
    SpecialParagraph2Spanish: validateInput()
}