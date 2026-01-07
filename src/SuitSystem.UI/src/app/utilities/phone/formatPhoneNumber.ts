import parsePhoneNumber, { Extension } from 'libphonenumber-js'

export function formatPhoneNumber(phone?: string, extension?: string) {
    if (!phone) return '';
    const phoneNumber =  parsePhoneNumber(phone, 'US');
    // NOTE: Do not check for 'isValid' here. 
    // We do not care if the number has valid area code number compinations.
    // We only care if the number is formatted correctly.
    
    if (phoneNumber) {
        if (extension) {
            phoneNumber.setExt(extension as Extension)
        }
        return phoneNumber.formatNational();
    } else {
        return '';
    }
}

export function getPhoneNumberURI(phone?: string, extension?: string) {
    if (!phone) return '';

    const phoneNumber = parsePhoneNumber(phone, 'US')
    if (phoneNumber && phoneNumber.isValid() ) {
        if (extension) {
            phoneNumber.setExt(extension as Extension)
        }
        return phoneNumber.getURI();
    } else {
        return '';
    }
}

export function getInternationalPhoneNumber(phone: string, extension?: string) {
    const phoneNumber = parsePhoneNumber(phone)
    if (phoneNumber && phoneNumber.isValid() ) {
        if (extension) {
            phoneNumber.setExt(extension as Extension)
        }
        return phoneNumber.formatInternational();
    } else  {
        return '';
    }
}