import type { Meta, StoryObj } from '@storybook/react-vite';
import { validateFileUpload } from '../../validateSchema';
import * as yup from 'yup';
import Form from '../..';
import { WORD, EXCEL, POWER_POINT, PDF, JPEG, PNG, GIF } from './constants';
import Debug from 'debug';
const log = Debug('stories:FileUpload');

function setDefaults(name: string): File[] {
    if (name === 'FileList') {
        return [WORD, EXCEL, POWER_POINT, PDF, JPEG, PNG, GIF];
    } else {
        return [];
    }
}

const Template = (args: { name: string }) => {
    const validation = yup
        .object()
        .shape({
            [args.name]: validateFileUpload
        })
        .required();

    interface FormData extends yup.InferType<typeof validation> {}

    const defaultValues = {
        [args.name]: setDefaults(args.name)
    };

    const onSubmit = (data: FormData) => {
        log('submit: ', data);
    };

    return (
        <Form.Context<FormData>
            defaultValues={defaultValues}
            validation={validation}
        >
            <Form.InputContainer>
                <Form.FileUpload name={args.name} />
            </Form.InputContainer>
            <Form.ButtonContainer>
                <Form.SaveButton onSubmit={onSubmit} text="Upload" />
                <Form.ResetButton />
            </Form.ButtonContainer>
        </Form.Context>
    );
};

const meta: Meta<typeof Template> = {
    title: 'Components/Forms/UploadFile',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const Default: Story = {
    args: {
        name: 'litigationCaseFile'
    }
};
export const FileList: Story = {
    args: {
        name: 'FileList'
    }
};
