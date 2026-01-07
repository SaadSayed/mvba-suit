import * as yup from "yup";
import { FORM_NAMES } from "./constants";
import { validateRadio } from "../../../../../../../components/Form/validateSchema";



export const accountsAndTaxRecordsValidation = {
    HalfPayType: validateRadio("Half Pay Type is required"),
    HalfPayInclude: validateRadio("Half Pay Include is required"),
    QuarterPayType: validateRadio("Quarter Pay Type is required"),
    QuarterPayInclude: validateRadio("Quarter Pay Include is required"),
    NonDeliquentTaxRecords: yup.array(),
    NotSubjectToAttorneyFees: yup.array(),
}

export const accountsAndTaxRecordsValidationSchema = yup.object(accountsAndTaxRecordsValidation);