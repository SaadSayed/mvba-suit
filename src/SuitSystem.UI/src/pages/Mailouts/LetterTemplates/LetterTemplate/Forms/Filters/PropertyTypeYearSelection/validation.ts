import * as yup from 'yup';
import { validateYear } from '../../../../../../../components/Form/validateSchema';

export const contraintsValidation = {
    RealTaxBefore: validateYear(),
    RealTaxAfter: validateYear(),
    PersonalTaxBefore: validateYear(),
    PersonalTaxAfter: validateYear(),
    OilTaxBefore: validateYear(),
    OilTaxAfter: validateYear(),
    MobileHomeTaxBefore: validateYear(),
    MobileHomeTaxAfter: validateYear(),
    OtherTaxBefore: validateYear(),
    OtherTaxAfter: validateYear(),
    UnknownTaxBefore: validateYear(),
    UnknownTaxAfter: validateYear()
};

export const constraintsValidationSchema = yup.object(contraintsValidation);    
