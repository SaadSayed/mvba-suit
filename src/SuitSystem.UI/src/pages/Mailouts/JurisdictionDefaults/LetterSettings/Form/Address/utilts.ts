import { IRadioListOption } from "../../../../../../app/interfaces/IRadioListOption";
import { IOfficePhoneNumber, IOfficeTypeAddress } from "../../interfaces";

export function getOfficeHeader(officeType: string): string {
    switch (officeType) {
        case "jurisdiction":
            return "Jurisdiction";
        case "branchoffice":
            return "Branch Office";
        case "fieldoffice":
            return "Field Office";
        case "alternate":
            return "Alternate";
        case "alternatereturn":
            return "Alternate Return";
        default:
            return officeType;
    }
}

export function getPhoneHeader(phoneType: string): string {
    switch (phoneType) {
        case "jurisdiction":
            return "Jurisdiction";
        case "branchoffice":
            return "Branch Office";
        case "fieldoffice":
            return "Field Office";
        case "alternate":
            return "Alternate";
        case "alternatereturn":
            return "Alternate Return";
        default:
            return phoneType;
    }
}

export function createAddressList(officeAddress: IOfficeTypeAddress[]): IRadioListOption[] {
    return officeAddress.map((address) => {
        return {
            label: address.address.singleLineAddress,
            header: getOfficeHeader(address.officeType),
            value: address.officeType,
        }
    })
}

export function createPhoneList(officePhone: IOfficePhoneNumber[]): IRadioListOption[] {
    return officePhone.map((phone) => {
        return {
            label: phone.phone,
            header: getPhoneHeader(phone.phoneType),
            value: phone.phoneType,
        }
    })
}