import type { StoryObj } from '@storybook/react-vite';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import Page from '../index';

import { SettingsRoutePath } from '../../routes';
import { useStore } from '../../../../app/stores/store';
import { DEFAULT_MOCK_PERMISSIONS } from '../../../../app/stores/userStore/defaults';

const DefaultSettings = () => {
    return <Page />;
};
const meta = {
    title: 'Pages/Settings/Permissions',
    component: DefaultSettings
};
export default meta;
type Story = StoryObj<typeof DefaultSettings>;

export const Primary: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            routing: { path: SettingsRoutePath.Permissions }
        })
    },
    decorators: [
        (Story: any) => {
            const { userStore } = useStore();
            userStore.mockPermissions(DEFAULT_MOCK_PERMISSIONS);

            return <Story />;
        }
    ],
    args: {}
};
