import type { StoryObj } from '@storybook/react-vite';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import Page from '../index';

import { SettingsRoutePath } from '../../routes';

const DefaultSettings = () => {
    return <Page />;
};
const meta = {
    title: 'Pages/Settings/Apperance',
    component: DefaultSettings
};
export default meta;
type Story = StoryObj<typeof DefaultSettings>;

export const Primary: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            routing: { path: SettingsRoutePath.Accessibility }
        })
    },
    args: {}
};
