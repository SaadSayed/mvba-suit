import Form from '../../../../../../components/Form';
import { validationSchema } from '../validation';
import FileForm from '../UploadForm';
import { StoryObj } from '@storybook/react-vite';
import { fileURLToPath } from 'url';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import { RoutePath } from '../../../../routes';

const FileUploadForm = (args: { Description: string; File: File[] }) => {
    return (
        <>
            <Form.Context
                validation={validationSchema}
                defaultValues={{
                    Description: args.Description,
                    File: args.File
                }}
            >
                <FileForm />
                <Form.ButtonContainer>
                    <Form.SaveButton onSubmit={() => {}} />
                    <Form.ResetButton />
                </Form.ButtonContainer>
            </Form.Context>
        </>
    );
};

const file = new File(['file'], 'myFile.docx', {
    type: 'application/vnd.openxmlformats-officedocument.wordprocessingml.document'
});

const meta = {
    title: 'Pages/Mailouts/WorkOrders/Files/FileUploadForm',
    component: FileUploadForm
};
export default meta;
type Story = StoryObj<typeof FileUploadForm>;

export const Primary: Story = {
    args: {
        Description: '',
        File: []
    },
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: 'L027AD_20240520_1244' }
            },
            routing: { path: RoutePath.WorkOrderFileList }
        })
    }
};

export const FileValidation: Story = {
    args: {
        Description: '',
        File: []
    },
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: 'L027AD_20240520_1244' }
            },
            routing: { path: RoutePath.WorkOrderFileList }
        })
    },
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Fill in a description.', async () => {
            const description: HTMLInputElement = canvas.getByRole('textbox', {
                name: /description/i
            });
            await userEvent.type(description, 'file description');
            expect(description).toHaveValue('file description');
        });

        await step('Click Save', async () => {
            const saveButton = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(saveButton);
        });
        await step('Expect validation error message', async () => {
            const validationError = canvas.getAllByText(/File is required/i);
            expect(validationError.length).toBeGreaterThan(0);
        });
    }
};
export const DiscriptionValidation: Story = {
    args: {
        Description: 'Test',
        File: [file]
    },
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: 'L027AD_20240520_1244' }
            },
            routing: { path: RoutePath.WorkOrderFileList }
        })
    },
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Delete the description.', async () => {
            const description: HTMLInputElement = canvas.getByRole('textbox', {
                name: /description/i
            });
            await userEvent.type(
                description,
                `{backspace}{backspace}{backspace}{backspace}`
            );
            expect(description.value).toHaveLength(0);
        });

        await step('Click Save', async () => {
            const saveButton = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(saveButton);
        });
        await step('Expect validation error message', async () => {
            const validationError = canvas.getAllByText(
                /Description is required/i
            );
            expect(validationError.length).toBeGreaterThan(0);
        });
    }
};
