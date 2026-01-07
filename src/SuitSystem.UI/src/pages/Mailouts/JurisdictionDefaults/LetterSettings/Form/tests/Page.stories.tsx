import type { StoryObj } from '@storybook/react-vite';
import Page from '../index';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import { RoutePath } from '../../../../routes';

const meta = {
    title: 'Pages/Mailouts/JurisdictionDefaults/LetterDefaults/Page',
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
            routing: { path: `${RoutePath.JurisdictionLetterEdit}` }
        })
    }
};
