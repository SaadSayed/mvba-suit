import { Meta, StoryObj } from '@storybook/react-vite';
import * as yup from 'yup';
import Debug from 'debug';
import Form from '../..';
import { COUNTY_LIST } from '../../../../app/constants/COUNTY_LIST';

const log = Debug('stories:DropDown');

interface ITemplate {
    name: string;
    label: string;
    defaultValue: string | null;
    isView: boolean;
}

const Template = (args: ITemplate) => {
    const onSubmit = (data: any) => {
        log('submit: ', data);
    };

    const validationSchema = yup
        .object()
        .shape({
            [args.name]: yup.string().required('A county is required.')
        })
        .required();

    const defaultValues = {
        [args.name]: args.defaultValue
    };
    return (
        <Form.Context
            defaultValues={defaultValues}
            validation={validationSchema}
            isView={args.isView}
        >
            <Form.InputContainer>
                <Form.Select
                    name={args.name}
                    label={args.label}
                    list={COUNTY_LIST}
                />
            </Form.InputContainer>
            <Form.ButtonContainer>
                <Form.SaveButton onSubmit={onSubmit} isLoading={false} />
                <Form.ResetButton />
            </Form.ButtonContainer>
        </Form.Context>
    );
};

const meta: Meta<typeof Template> = {
    title: 'Components/Forms/Select',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const County: Story = {
    args: {
        name: 'County',
        label: 'County:',
        defaultValue: 'Travis',
        isView: false
    }
};

export const NoDefault: Story = {
    args: {
        name: 'County',
        label: 'County:',
        defaultValue: null,
        isView: false
    }
};
export const View: Story = {
    args: {
        name: 'County',
        label: 'County:',
        defaultValue: 'Travis',
        isView: true
    }
};
