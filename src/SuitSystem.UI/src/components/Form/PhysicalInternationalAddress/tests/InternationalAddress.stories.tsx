import type { Meta, StoryObj } from '@storybook/react-vite';
import * as yup from 'yup';
import Form from '../..';
import { internationalAddressValidation } from '../../InternationalAddress/validation';
import Debug from 'debug';
import { IInternationalPhysicalAddressFormData } from '../interfaces';
import { IInternationalAddressFormData } from '../../InternationalAddress/interfaces';
const log = Debug('PhysicalInternationalAddress.stories');

interface ITemplate
    extends IInternationalPhysicalAddressFormData,
        IInternationalAddressFormData {}

const Template = (args: { defaultValues: ITemplate }) => {
    const onSubmit = (data: ITemplate) => {
        log('submit: ', data);
    };

    const validationSchema = yup.object().shape(internationalAddressValidation);

    return (
        <Form.Context
            defaultValues={args.defaultValues}
            validation={validationSchema}
        >
            <Form.InputContainer>
                <Form.InternationalAddress />
                <Form.PhysicalInternationalAddress />
            </Form.InputContainer>
            <Form.ButtonContainer>
                <Form.SaveButton onSubmit={onSubmit} />
                <Form.ResetButton />
            </Form.ButtonContainer>
        </Form.Context>
    );
};

const meta: Meta<typeof Template> = {
    title: 'Components/Forms/Address/PhysicalInternationalAddress',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

const internationalAddressDefaultValues: IInternationalAddressFormData = {
    CareOf: '',
    Street: '',
    City: '',
    State: null,
    ZipCode: '',
    ZipPlus: '',
    Country: null,
    PostalCode: ''
};

export const Primary: Story = {
    args: {
        defaultValues: {
            ...internationalAddressDefaultValues,
            PhysicalCareOf: '',
            PhysicalStreet: '',
            PhysicalCity: '',
            PhysicalState: null,
            PhysicalZipCode: '',
            PhysicalZipPlus: '',
            PhysicalCounty: '',
            PhysicalCountry: null,
            PhysicalPostalCode: ''
        }
    }
};

export const DefaultValues: Story = {
    args: {
        defaultValues: {
            ...internationalAddressDefaultValues,
            PhysicalCareOf: 'Mr. Rock',
            PhysicalStreet: '123 Main St.',
            PhysicalCity: 'Any Town',
            PhysicalState: { value: 'CA', label: 'California' },
            PhysicalZipCode: '12345',
            PhysicalZipPlus: '0987',
            PhysicalCounty: 'Travis',
            PhysicalCountry: {
                value: 'us',
                label: 'United States'
            },
            PhysicalPostalCode: ''
        }
    }
};
