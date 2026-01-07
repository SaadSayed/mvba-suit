import type { StoryObj } from '@storybook/react-vite';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import Page from '../index';

import { sleep } from '../../../../../app/utilities/test_utilities/sleep';
import { RoutePath } from '../../../routes';
import { isElementVisible } from '../../../../../app/utilities/isElementVisible';


const meta = {
    title: 'Pages/Mailouts/JurisdictionDefaults/DefaultSettings/Page',
    component: Page
};
export default meta;
type Story = StoryObj<typeof Page>;

export const Primary: Story = {
    args: {},
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: 'L001', letterId: 'L001_3311' }
            },
            routing: { path: `${RoutePath.EditJurisdictionDefault}` }
        })
    }
};
export const TestMenuScroll: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: 'L001' }
            },
            routing: { path: `${RoutePath.EditJurisdictionDefault}` }
        })
    },
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('assert that the holds panel is off the page.', async () => {
            await sleep(1000); // wait for the form to load
        });
        await step('Click holds button.', async () => {
            await sleep(500); // wait for the form to load
            const button: HTMLInputElement = canvas.getByRole('tab', {
                name: /holds/i
            });

            await userEvent.click(button);
            await sleep(1000); // The scroll takes 400 miliseconds
        });

        await step('assert that the holds panel is on the page.', async () => {
            const input = canvas.getByRole('option', {
                name: /contested case/i
            });
            expect(isElementVisible(input)).toBeTruthy();
        });
    }
};
