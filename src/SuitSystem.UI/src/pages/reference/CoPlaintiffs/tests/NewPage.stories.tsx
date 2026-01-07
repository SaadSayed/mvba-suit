import type { Meta, StoryObj } from '@storybook/react-vite';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import Page from '../Edit';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import { CoPlaintiffRoutePath } from '../routes';
import { sleep } from '../../../../app/utilities/test_utilities/sleep';

const Template = () => {
    return (<>
        <Page />
    </>)
}


const meta = {
    title: 'Pages/Reference/CoPlaintiffs/NewPage',
    component: Template
};

export default meta;
type Story = StoryObj<typeof meta>;

export const Primary: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            routing: { path: CoPlaintiffRoutePath.NewCoPlaintiff }
        })
    }
};


export const New: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            routing: { path: CoPlaintiffRoutePath.NewCoPlaintiff }
        })
    },
}
/**
 * Re-write these tests to be form tests only. 
export const TypeValidationTest: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            routing: { path: CoPlaintiffRoutePath.NewCoPlaintiff }
        })
    },
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Enter  name', async () => {
            await sleep(1000);
            const name: HTMLInputElement = canvas.getByRole('textbox', {
                name: 'Name'
            });
            await userEvent.type(name, 'John Doe');
            expect(name).toHaveValue('John Doe');
            await userEvent.tab();
        });

        await step('Enter contact person name', async () => {
            const contactPersonName: HTMLInputElement = canvas.getByRole(
                'textbox',
                { name: /contact person name/i }
            );
            await userEvent.type(contactPersonName, 'John Doe');
            expect(contactPersonName).toHaveValue('John Doe');
            await userEvent.tab();
        });
        await step(`click save button to submit form`, async () => {
            const saveButton = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(saveButton);
        });
        await step('Expect validation error message', async () => {
            const validationError = canvas.getAllByText('Type is required.');
            // There are 2 fields with the same validation message.One is a hidden field and the other is a visible field.
            expect(validationError.length).toBeGreaterThan(0);
        });
    }
};

export const NameValidationTest: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            routing: { path: CoPlaintiffRoutePath.NewCoPlaintiff }
        })
    },

    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Enter Type', async () => {
            sleep(1000);
            const type: HTMLSelectElement | null = canvas.queryByRole('combobox', {
                name: 'CoPlaintiffType'
            });
            sleep(1000);
            if (type) {
                await userEvent.selectOptions(type, 'Municipality');
            }
        });

        await step('Enter contact person name', async () => {
            const contactPersonName: HTMLInputElement = canvas.getByRole(
                'textbox',
                { name: /contact person name/i }
            );
            await userEvent.type(contactPersonName, 'John Doe');
            expect(contactPersonName).toHaveValue('John Doe');
            await userEvent.tab();
        });
        await step(`click save button to submit form`, async () => {
            const saveButton = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(saveButton);
        });
        await step('Expect validation error message', async () => {
            const validationError = canvas.getAllByText('Name is required.');
            // There are 2 fields with the same validation message.One is a hidden field and the other is a visible field.
            expect(validationError.length).toBeGreaterThan(0);
        });
    }
   
  
};
*/