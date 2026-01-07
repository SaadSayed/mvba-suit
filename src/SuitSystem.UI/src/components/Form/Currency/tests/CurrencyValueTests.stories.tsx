import type { Meta, StoryObj } from '@storybook/react-vite';
import Form from '../..';
import { Currency } from '..';
import * as yup from 'yup';
import { Text } from "@fluentui/react-components"
import Debug from 'debug';
import { stripDecimalForCurrency } from '../../../../app/utilities/strings/stripDecimalForCurrency';
const log = Debug('components:ReactHookForm:CurrencyInput.stories.tsx');

const Template = (args: { name: string; label: string, value: string }) => {
    const validationSchema = yup
        .object()
        .shape({
            [args.name]: yup.string().required('A currency is required.')
        })
        .required();
    interface FormData extends yup.InferType<typeof validationSchema> {}

    const defaultValues = {
        [args.name]: stripDecimalForCurrency(args.value)
    };

    const onSubmit = (data: FormData) => {
        log('submit: ', data);
    };
    return (<>
        <Text>Initial Value {args.value}</Text>
        <Form.Context<FormData>
            defaultValues={defaultValues}
            validation={validationSchema}
        >
            <Form.InputContainer>
                <Currency {...args} />
                <div style={{ height: '150px' }} />
            </Form.InputContainer>
            <Form.ButtonContainer>
                <Form.SaveButton onSubmit={onSubmit} isLoading={false} />
                <Form.ResetButton />
            </Form.ButtonContainer>
        </Form.Context>
    </>);
};

const meta: Meta<typeof Template> = {
    title: 'Components/Forms/CurrencyInput',
    component: Template,
    tags: ['autodocs']
};
export default meta;
type Story = StoryObj<typeof Template>;

export const ScrubZeros: Story = {
    args: {
        name: 'Currency',
        label: 'Currency',
        value: '100.00'
    }
};

export const ScrubRoundExtraZeros: Story = {
    args: {
        name: 'Currency',
        label: 'Currency',
        value: '1.14000'
    }
};

export const RoundUp: Story = {
    args: {
        name: 'Currency',
        label: 'Currency',
        value: '1.14525'
    }
};

export const RoundDown: Story = {
    args: {
        name: 'Currency',
        label: 'Currency',
        value: '1.14125'
    }
};
