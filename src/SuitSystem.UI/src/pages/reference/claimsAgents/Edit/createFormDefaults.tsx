import { createPhoneFormDefaults } from "../../../../components/Form/PhoneWithExtension/createPhoneFormDefaults";
import { IClaimAgent } from "../interfaces";
import { IClaimAgentFormData } from "./interfaces";

export function createFormDefaults(agent: IClaimAgent | undefined): IClaimAgentFormData {
    return {
        AgentName: agent?.agentName ?? '',
        MailAddressCareOf: agent?.mailingAddress?.careOf ?? '',
        MailAddressStreet: agent?.mailingAddress?.street ?? '',
        MailAddressCity: agent?.mailingAddress?.city ?? '',
        MailAddressState: agent?.mailingAddress?.state?.value ?? '',
        MailAddressZipCode: agent?.mailingAddress?.zipCode ?? '',
        MailAddressZipPlus: agent?.mailingAddress?.zipPlus ?? '',
        ShippingAddressCareOf: agent?.shippingAddress?.careOf ?? '',
        ShippingAddressStreet: agent?.shippingAddress?.street ?? '',
        ShippingAddressCity: agent?.shippingAddress?.city ?? '',
        ShippingAddressState: agent?.shippingAddress?.state?.value ?? '',
        ShippingAddressZipCode: agent?.shippingAddress?.zipCode ?? '',
        ShippingAddressZipPlus: agent?.shippingAddress?.zipPlus ?? '',
        ...createPhoneFormDefaults(agent?.phone),
        Website: agent?.website ?? ''
    }
}