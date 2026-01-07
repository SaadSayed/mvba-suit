import Debug from 'debug';
import * as yup from 'yup';
import Form from '../..';
import {
    addressValidation,
    physicalAddressValidation
} from '../../Address/validation';

import { Meta, StoryObj } from '@storybook/react-vite';
import {
    ADDRESS_FORM_NAMES,
    PHYSICAL_ADDRESS_FORM_NAMES
} from '../../Address/interface';
const log = Debug('PhysicalAddress.stories');

const PhysicalAddress = (args: { defaultValues: any }) => {
    const onSubmit = (data: any) => {
        log('submit: ', data);
    };

    const validationSchema = yup.object().shape({
        ...addressValidation,
        ...physicalAddressValidation
    });

    return (
        <Form.Context
            defaultValues={args.defaultValues}
            validation={validationSchema}
        >
            <Form.InputContainer>
                <Form.Address />
                <Form.PhysicalAddress />
            </Form.InputContainer>
            <Form.ButtonContainer>
                <Form.SaveButton onSubmit={onSubmit} />
                <Form.ResetButton />
            </Form.ButtonContainer>
        </Form.Context>
    );
};

const meta: Meta<typeof PhysicalAddress> = {
    title: 'Components/Forms/Address/PhysicalAddress',
    component: PhysicalAddress
};
export default meta;
type Story = StoryObj<typeof PhysicalAddress>;

export const Primary: Story = {
    args: {
        defaultValues: {
            [ADDRESS_FORM_NAMES.CareOf]: '',
            [ADDRESS_FORM_NAMES.Street]: '',
            [ADDRESS_FORM_NAMES.City]: '',
            [ADDRESS_FORM_NAMES.State]: null,
            [ADDRESS_FORM_NAMES.ZipCode]: '',
            [ADDRESS_FORM_NAMES.ZipPlus]: '',
            [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalCareOf]: '',
            [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalStreet]: '',
            [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalCity]: '',
            [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalState]: null,
            [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalZipCode]: '',
            [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalZipPlus]: ''
        }
    }
};
export const DefaultValues: Story = {
    args: {
        defaultValues: {
            [ADDRESS_FORM_NAMES.CareOf]: '',
            [ADDRESS_FORM_NAMES.Street]: '',
            [ADDRESS_FORM_NAMES.City]: '',
            [ADDRESS_FORM_NAMES.State]: null,
            [ADDRESS_FORM_NAMES.ZipCode]: '',
            [ADDRESS_FORM_NAMES.ZipPlus]: '',
            PhysicalCareOf: 'Mr. Rock',
            PhysicalStreet: '123 Main St.',
            PhysicalCity: 'Any Town',
            PhysicalState: { value: 'CA', label: 'California' },
            PhysicalZipCode: '12345',
            PhysicalZipPlus: '0987',
            PhysicalCounty: 'Travis'
        }
    }
};
