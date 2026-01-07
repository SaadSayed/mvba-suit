import type { StoryObj } from '@storybook/react-vite';
import Page from '../';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import { BankruptcyCourtPath } from '../../routes';
import { useStore } from '../../../../../app/stores/store';

const Template = () => {
    return (<>
        <Page />
    </>)
}

const meta = {
    title: 'Pages/Reference/BankruptcyCourts/Page',
    component: Template
};

export default meta;
type Story = StoryObj<typeof meta>;

export const ViewOnly: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '14108114' }
            },
            routing: { path: BankruptcyCourtPath.View }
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
    ],
};
export const New: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            // New is triggered when there is no id
            routing: { path: BankruptcyCourtPath.New }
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
    ],
};