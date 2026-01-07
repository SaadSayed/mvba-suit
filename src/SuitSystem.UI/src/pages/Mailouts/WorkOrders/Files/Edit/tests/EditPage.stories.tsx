import { StoryObj } from '@storybook/react-vite';
import Page from '../index';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import { RoutePath } from '../../../../routes';

const meta = {
    title: 'Pages/Mailouts/WorkOrders/Files/EditPage',
    component: Page
};

export default meta;
type Story = StoryObj<typeof Page>;

export const Primary: Story = {
    args: {},
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: 'L141AD3E', id2: 'L109_20240503_0918' }
            },
            routing: { path: RoutePath.WorkOrderFileEdit }
        })
    }
};
