import type { Meta, StoryObj } from '@storybook/react-vite';
import Page from '../index';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import { sleep } from '../../../../../app/utilities/test_utilities/sleep';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import { useParams } from "react-router-dom";
import { RoutePath } from '../../../routes';

const LetterTemplatePage = () => {
    const { id } = useParams();
    return (
        <>
            <Page />
        </>
    );
};

type Story = StoryObj<typeof LetterTemplatePage>;

const meta: Meta<typeof LetterTemplatePage> = {
    title: 'Pages/Mailouts/LetterTemplates/Page',
    component: LetterTemplatePage
};

export default meta;

export const New: Story = {
    args: {}
};
export const Edit: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '42' }
            },
            routing: { path: `${RoutePath.LetterTemplates}/:id` }
        })
    }
};
export const TestValidation: Story = {
    args: {},
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Fill in a description.', async () => {
            await sleep(1000); // Form needs time to setup.
            const description: HTMLInputElement = canvas.getByRole('textbox', {
                name: /description/i
            });
            await userEvent.type(description, 'letter description');
            expect(description).toHaveValue('letter description');
        });

        await step('Click Save', async () => {
            const saveButton = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(saveButton);
        });

        await step('Expect validation error message', async () => {
            const validationError = canvas.getAllByText(/Name is required/i);
            expect(validationError.length).toBeGreaterThan(0);
        });
    }
};
export const TestUpdate: Story = {
    args: {},
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '42' }
            },
            routing: { path: `${RoutePath.LetterTemplates}/:id` }
        })
    },
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Fill in a description.', async () => {
            await sleep(1000); // Form needs time to setup.
            const description: HTMLInputElement = canvas.getByRole('textbox', {
                name: /description/i
            });
            await userEvent.type(description, 'update description');
            expect(description).toHaveValue('update description');
        });

        await step('Click Save', async () => {
            const saveButton = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(saveButton);
        });
    }
};
