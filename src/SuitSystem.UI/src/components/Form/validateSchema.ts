import { filesize } from 'filesize';
import * as yup from 'yup';
import 'yup-phone-lite';

import { MAX_FILE_SIZE } from './FileUpload/constants';
import { isSupportedFileSizes, isSupportedFileTypes } from './FileUpload/utils';

// yup validation list option object.
export const listOption = {
    value: yup.string().defined().strict(true),
    label: yup.string().defined().strict(true)
};
export const numberField = yup.string()
    .test('len', 'This field may only contain numeric digits.', val => {
        if (val && val?.length > 0) {
            return isDigit(val)
        }
        else return true;
    })
    export const yearField = yup
    .string()
    .typeError('Year must be a number.')
    .test('len', 'Year must be between 1939 and 2100.', val => {
        if(val && val?.length > 0 ) {
            const isDigits =  /^\d+$/.test(val);
            const isValidYear = parseFloat(val) >= 1939 && parseFloat(val) <= 2100;
            return isDigits && isValidYear;
        }
        else return true;
    });

export const currencyField = yup
    .string()
    .test('len', 'Currency must be a valid number.', val => {
        if(val && val?.length > 0 ) {
            return isCurrency(val)
        }
        else return true;
    });


export const fileNameField = yup
    .string()
    .defined()
    .strict(true)
    .test('len', 'File name may not exceed 155 characters.', val => {
        if (val && val?.length > 0) {
            return val.length <= 155; // This gives room for the API to add an additional 100 characters.
        } else return true;
    })
    .test('invalidChars', 'File name may not contain any of the following invalid characters < > : " / \ * ? |', val => {
        if (val && val?.length > 0) {
            // Invalid characters: < > : " / \ * ? | 
            return !/[<>:"/\\|?*]/.test(val);
        } else return true;
    });

export const validateListOption = yup.object().shape(listOption).nullable();
export const validateListOptionArray = yup.array().of(validateListOption);
export const validateCheckGroup = yup.array();

export function validateCheckbox(msg: string = 'Check an option.') {
    return yup.boolean().typeError(msg).required(msg);
}

export function validateRadio(msg: string = 'Select an option.') {
    return yup.string().typeError(msg).required(msg);
}

export function validateCurrency(msg?: string) {
    if (msg) {
        return currencyField.required(msg)
    }
    return currencyField.defined().strict(true);
}



export function validateInput(msg?: string) {
    if (msg) {
        return yup.string().trim().typeError(msg).required(msg)
    }
    return yup.string().defined().strict(true);
}

export function validateNumber(msg?: string) {
    if (msg) {
        return numberField.defined().strict(true).required(msg)
    }
    return numberField.defined().strict(true);
}

export function validateYear(msg?: string) {
    if (msg) {
        return yearField.defined().strict(true).required(msg)
    }
    return yearField.defined().strict(true);
}
 
export function validateSelect(msg?: string) {
    if (msg) {
        return yup.string().defined().strict(true).required(msg)
    }
    return yup.string().defined().strict(true);
}

export function validateMultiSelect(msg?: string) {
    if (msg) {
        return yup.array().of(yup.string().required()).min(1, msg).required(msg)
    }
    return yup.array().of(yup.string().required()).defined().strict(true);
}

export function validateDate(msg?: string) {
    if (msg) {
        return yup.date().required(msg).typeError('Enter a valid date.')
    }
    return yup.date().nullable().typeError('Enter a valid date.');
}


function hasRepeatedDecimal(str: string): boolean {
    const decimalCount = str.split('.').length - 1;
    return decimalCount > 1;
}

function isUSAZipCode(str: string): boolean {
  return /^\d{5}$/.test(str);
}

function isUSAZipPlus(str: string): boolean {
    return /^\d{4}$/.test(str);
}

function isDigit(str: string): boolean {
    return /^\d+$/.test(str);
}

function isCurrency(str: string): boolean {
    const numberString = str.replace(/[$,]/g, "");
    if (hasRepeatedDecimal(numberString)) return false;
    else if (str.match(/[^$,.\d]/)) return false;
    else {
        const number = parseFloat(numberString);
        return !isNaN(number);
    }
}

export const validateZipCode = yup
    .string()
    .defined()
    .strict(true)
    .test('len', 'Zip code must be a five digit number.', val => {
        if(val && val?.length > 0 ) {
            return isUSAZipCode(val)
        }
        else return true;
    });

export const validateZipPlus = yup    
.string()
.defined()
.strict(true)
.test('len', 'Zip plus must be a four digit number', val => {
    if(val && val?.length > 0 ) {
        return isUSAZipPlus(val)
    }
    else return true;
});

// TODO: add international postal code validation.
export const validatePostalCode = yup.string()


export enum FileUploadErrors {
    FileRequired = 'A file is required.',
    MultipleFiles = 'You may only upload one file at a time. \n Remove the extra file(s), or reset the form.',
    UnsupportedFileType = 'Unsupported file type. \n Reset the form and try again.'
}

/**
 * FileUpload Validation Schema.
 * - File is required
 * - Max file size is 50 mb
 * - Muiltiple Files are not allowed
 * - File types are restricted to the SupportedTypes list.
 */
export const validateFileUpload = yup
    .mixed()
    .test('fileRequired', FileUploadErrors.FileRequired, (files: File[]) => {
        if (files.length > 0) return true;
        return false;
    })
    .test('fileRequired', FileUploadErrors.MultipleFiles, (files: File[]) => {
        if (files.length > 1) return false;
        return true;
    })
    .test(
        'fileSize',
        `Files may not exceend ${filesize(
            MAX_FILE_SIZE
        )}. \n Remove large file(s), or reset the form.`,
        (files: File[]) => {
            return isSupportedFileSizes(files);
        }
    )
    .test('fileFormat', FileUploadErrors.UnsupportedFileType, (files: File[]) => {
        return isSupportedFileTypes(files);
    });

/**
 * Phone Number Validation Schema  'US', 'CA',
 */
export function validatePhoneNumber(msg?: string){
    if (msg) {
        return yup
        .string()
        .phone(['US', 'CA'], 'Enter a valid US or Canadian phone number.')
        .required(msg);
    }
    return yup
    .string()
    .phone(['US', 'CA'], 'Enter a valid US or Canadian phone number.').defined().strict(true);
}


export const validatePhoneExtension = yup
    .string().defined().strict(true)
    .test('len', 'Extension must be a number', val => {
        if(val && val?.length > 0 ) {
            return /^[0-9]+$/.test(val)
        }
        else return true;
    })
    
export function validateEmail(msg?: string ) {
    if (msg) {
        return yup.string().email('Enter a valid email.').defined().strict(true).required(msg);
    }
    return yup.string().email('Enter a valid email.').defined().strict(true);
} 
