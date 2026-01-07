import type { StoryObj } from '@storybook/react-vite';
import Page from '../Edit';
import { reactRouterParameters } from 'storybook-addon-remix-react-router';
import { NewspaperRoutePath } from '../routes';
import { useStore } from '../../../../app/stores/store';

const Template = () => {
    return (
        <>
            <Page />
        </>
    );
};

const meta = {
    title: 'Pages/Reference/Newspaper/Page',
    component: Template
};

export default meta;
type Story = StoryObj<typeof meta>;

export const Edit: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '184201017' }
            },
            routing: { path: NewspaperRoutePath.EditNewspaper }
        })
    },
    decorators: [
        (Story: any) => {
            const { userStore } = useStore();
            userStore.mockPermissions({
                canChangeLookupData: true,
                isAdmin: true
            });

            return <Story />;
        }
    ]
};
export const ViewOnlyPermission: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '184201017' }
            },
            routing: { path: NewspaperRoutePath.EditNewspaper }
        })
    },
    decorators: [
        (Story: any) => {
            const { userStore } = useStore();
            userStore.mockPermissions({
                canChangeLookupData: false,
                isAdmin: false
            });

            return <Story />;
        }
    ]
};
export const New: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            // New is triggered when there is no id
            routing: { path: NewspaperRoutePath.NewNewspaper }
        })
    },
    decorators: [
        (Story: any) => {
            const { userStore } = useStore();
            userStore.mockPermissions({
                canChangeLookupData: true,
                isAdmin: true
            });

            return <Story />;
        }
    ]
};