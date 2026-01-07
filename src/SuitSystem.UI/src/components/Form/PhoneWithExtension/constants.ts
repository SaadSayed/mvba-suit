
export const PHONE_NAMES = {
    name: "PhoneNumber",
    label: "Phone",
    extensionName: "PhoneExtension"
}

export const FAX_NAMES = {
    name: "FaxNumber",
    label: "Fax",
    extensionName: "FaxExtension"
}

export const PHONE_WITH_EXTENSION_FORM_NAMES = {
    PhoneNumber: PHONE_NAMES.name, 
    PhoneExtension: PHONE_NAMES.extensionName
}

export const FAX_WITH_EXTENSION_FORM_NAMES = {
    FaxName: FAX_NAMES.name,
    FaxExtension: FAX_NAMES.extensionName
}