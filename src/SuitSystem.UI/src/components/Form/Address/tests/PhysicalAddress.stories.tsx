import { Meta, StoryObj } from '@storybook/react-vite';
import Debug from 'debug';
import * as yup from 'yup';
import Form from '../..';
import { PHYSICAL_ADDRESS_WITH_COUNTY_FORM_NAMES } from '../interface';
import { physicalAddressValidationRequired } from '../validation';
import { phoneValidation } from '../../PhoneWithExtension/validation';
const log = Debug('PhysicalAddressWithPhone.stories');
const address = {
    PhoneNumber: 'PhoneNumber',
    PhoneExtension: 'PhoneExtension'
};

const PhysicalAddress = (args: { defaultValues: any }) => {
    const onSubmit = (data: any) => {
        log('submit: ', data);
    };

    const validationSchema = yup
        .object({
            ...physicalAddressValidationRequired,
            ...phoneValidation
        })
        .required();

    return (
        <Form.Context
            defaultValues={args.defaultValues}
            validation={validationSchema}
        >
            <Form.InputContainer>
                <Form.PhysicalAddress formEscapeField={address.PhoneNumber} />
                <Form.PhoneWithExtension
                    name={address.PhoneNumber}
                    label={'Phone:'}
                    extensionName="PhoneExtension"
                />
            </Form.InputContainer>
            <Form.ButtonContainer>
                <Form.SaveButton onSubmit={onSubmit} />
                <Form.ResetButton />
            </Form.ButtonContainer>
        </Form.Context>
    );
};

const meta: Meta<typeof PhysicalAddress> = {
    title: 'Components/Forms/Address/PhysicalAddressWithPhone',
    component: PhysicalAddress
};
export default meta;
type Story = StoryObj<typeof PhysicalAddress>;

export const Primary: Story = {
    args: {
        defaultValues: {
            [PHYSICAL_ADDRESS_WITH_COUNTY_FORM_NAMES.PhysicalCareOf]: '',
            [PHYSICAL_ADDRESS_WITH_COUNTY_FORM_NAMES.PhysicalStreet]: '',
            [PHYSICAL_ADDRESS_WITH_COUNTY_FORM_NAMES.PhysicalCity]: '',
            [PHYSICAL_ADDRESS_WITH_COUNTY_FORM_NAMES.PhysicalState]: null,
            [PHYSICAL_ADDRESS_WITH_COUNTY_FORM_NAMES.PhysicalZipCode]: '',
            [PHYSICAL_ADDRESS_WITH_COUNTY_FORM_NAMES.PhysicalZipPlus]: '',
            [PHYSICAL_ADDRESS_WITH_COUNTY_FORM_NAMES.PhysicalCounty]: '',
            [address.PhoneNumber]: '',
            [address.PhoneExtension]: ''
        }
    }
};

export const DefaultValues: Story = {
    args: {
        defaultValues: {
            PhysicalCareOf: 'Mr. Rock',
            PhysicalStreet: '123 Main St.',
            PhysicalCity: 'Any Town',
            PhysicalState: { value: 'CA', label: 'California' },
            PhysicalZipCode: '12345',
            PhysicalZipPlus: '0987',
            PhysicalCounty: 'Travis',
            [address.PhoneNumber]: '5125554444',
            [address.PhoneExtension]: '5'
        }
    }
};
