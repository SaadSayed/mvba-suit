import * as yup from 'yup';
import Form from '../..';
import { internationalAddressValidation } from '../validation';
import { INTERNATIONAL_ADDRESS_FORM_NAMES } from '../constants';
import Debug from 'debug';
import { Meta, StoryObj } from '@storybook/react-vite';
const log = Debug('InternationalAddress.stories');

const InternationalAddress = (args: { defaultValues: any }) => {
    const validationSchema = yup
        .object()
        .shape(internationalAddressValidation)
        .required();
    interface FormData extends yup.InferType<typeof validationSchema> {}

    const onSubmit = (data: FormData) => {
        log('submit: ', data);
    };

    return (
        <Form.Context<FormData>
            defaultValues={args.defaultValues}
            validation={validationSchema}
        >
            <Form.InputContainer>
                <Form.InternationalAddress />
            </Form.InputContainer>
            <Form.ButtonContainer>
                <Form.SaveButton onSubmit={onSubmit} />
                <Form.ResetButton />
            </Form.ButtonContainer>
        </Form.Context>
    );
};

const meta: Meta<typeof InternationalAddress> = {
    title: 'Components/Forms/Address/InternationalAddress',
    component: InternationalAddress
};
export default meta;
type Story = StoryObj<typeof InternationalAddress>;

export const Primary: Story = {
    args: {
        defaultValues: {
            [INTERNATIONAL_ADDRESS_FORM_NAMES.CareOf]: '',
            [INTERNATIONAL_ADDRESS_FORM_NAMES.Street]: '',
            [INTERNATIONAL_ADDRESS_FORM_NAMES.City]: '',
            [INTERNATIONAL_ADDRESS_FORM_NAMES.State]: null,
            [INTERNATIONAL_ADDRESS_FORM_NAMES.ZipCode]: '',
            [INTERNATIONAL_ADDRESS_FORM_NAMES.ZipPlus]: '',
            [INTERNATIONAL_ADDRESS_FORM_NAMES.Country]: null,
            [INTERNATIONAL_ADDRESS_FORM_NAMES.PostalCode]: ''
        }
    }
};

export const DefaultValues: Story = {
    args: {
        defaultValues: {
            [INTERNATIONAL_ADDRESS_FORM_NAMES.CareOf]: '',
            [INTERNATIONAL_ADDRESS_FORM_NAMES.Street]: '123 Main St.',
            [INTERNATIONAL_ADDRESS_FORM_NAMES.City]: 'Any Town',
            [INTERNATIONAL_ADDRESS_FORM_NAMES.State]: {
                value: 'CA',
                label: 'California'
            },
            [INTERNATIONAL_ADDRESS_FORM_NAMES.ZipCode]: '12345',
            [INTERNATIONAL_ADDRESS_FORM_NAMES.ZipPlus]: '0987',
            [INTERNATIONAL_ADDRESS_FORM_NAMES.Country]: {
                value: 'us',
                label: 'United States'
            },
            [INTERNATIONAL_ADDRESS_FORM_NAMES.PostalCode]: ''
        }
    }
};
