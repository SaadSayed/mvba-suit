import type { StoryObj } from '@storybook/react-vite';
import Page from '../index';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import { RoutePath } from '../../../routes';
import { useStore } from '../../../../../app/stores/store';
import { DEFAULT_MOCK_PERMISSIONS } from '../../../../../app/stores/userStore/defaults';
const WorkOrderPage = () => {
    return (
        <>
            <Page />
        </>
    );
};

const meta = {
    title: 'Pages/Mailouts/WorkOrders/ListPage',
    component: WorkOrderPage,
};
export default meta;
type Story = StoryObj<typeof WorkOrderPage>;

export const Primary: Story = {
    args: {},
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: 'L027AD_20240520_1244' }
            },
            routing: { path: RoutePath.WorkOrders }
        })
    }
};
