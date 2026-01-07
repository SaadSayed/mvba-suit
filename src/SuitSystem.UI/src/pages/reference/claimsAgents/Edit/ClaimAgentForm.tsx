import { STATE_LIST } from '../../../../app/constants/STATE_LIST';
import Form from '../../../../components/Form';
import { IClaimAgentFormNames } from './interfaces';

const ClaimAgentForm = () => {
    return (
        <>
            <Form.Input<IClaimAgentFormNames>
                name="AgentName"
                label="Agent Name"
            />
            <Form.Spacer />
            <Form.SubHeading text="Mailing Address" />
            <Form.Address
                addressViewLabel='Mailing Address'
                CareOfName="MailAddressCareOf"
                StreetName="MailAddressStreet"
                CityName="MailAddressCity"
                StateName="MailAddressState"
                ZipCodeName="MailAddressZipCode"
                ZipPlusName="MailAddressZipPlus"
            />
            <Form.Spacer />
            <Form.SubHeading text="Shipping Address" />
            <Form.Address
                addressViewLabel='Shipping Address'
                CareOfName="ShippingAddressCareOf"
                StreetName="ShippingAddressStreet"
                CityName="ShippingAddressCity"
                StateName="ShippingAddressState"
                ZipCodeName="ShippingAddressZipCode"
                ZipPlusName="ShippingAddressZipPlus"
            />
            <Form.Spacer />
            <Form.PhoneWithExtension />
            <Form.Website<IClaimAgentFormNames> name="Website" label="Website" />
        </>
    );
};
export default ClaimAgentForm;
