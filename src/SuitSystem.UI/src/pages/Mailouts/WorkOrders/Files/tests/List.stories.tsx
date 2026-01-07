import type { StoryObj } from '@storybook/react-vite';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import List from '../List';
import { RoutePath } from '../../../routes';
const FileList = () => {
    return (
        <>
            <List />
        </>
    );
};

const meta = {
    title: 'Pages/Mailouts/WorkOrders/Files/List',
    component: FileList
};
export default meta;
type Story = StoryObj<typeof FileList>;

export const Primary: Story = {
    args: {},
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: 'L027AD_20240520_1244' }
            },
            routing: { path: RoutePath.WorkOrderFileList }
        })
    }
};
