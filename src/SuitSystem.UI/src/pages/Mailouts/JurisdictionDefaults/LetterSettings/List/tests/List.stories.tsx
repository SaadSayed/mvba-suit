import type { StoryObj } from '@storybook/react-vite';
import List from '../../index';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import { RoutePath } from '../../../../routes';
import { userEvent, within } from 'storybook/test';

const meta = {
    title: 'Pages/Mailouts/JurisdictionDefaults/LetterDefaults/List',
    component: List
};
export default meta;
type Story = StoryObj<typeof List>;

export const Primary: Story = {
    args: {},
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '42' }
            },
            routing: { path: `${RoutePath.JuridictionLetterList}/:id` }
        })
    }
};
export const TestNewLetterDialogue: Story = {
    args: {},
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '42' }
            },
            routing: { path: `${RoutePath.JuridictionLetterList}/:id` }
        })
    },
    play: async ({ canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Click New Letter Button', async () => {
            const button = canvas.getByTestId('New');
            await userEvent.click(button);
            // let chromatic screen shot the diaglog
        });
    }
};
