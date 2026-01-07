import type { Meta, StoryObj } from '@storybook/react-vite';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';
import Page from '..';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import { useStore } from '../../../../../app/stores/store';
import { sleep } from '../../../../../app/utilities/test_utilities/sleep';
import Title from '../../../../../components/layout/Title';
import { ClaimAgentsPath } from '../../routes';
import { useBankruptcyReferenceStore } from '../../../../../app/stores/bankruptcyReferenceStore/store';



const Template = (args: { isView: boolean}) => {
    const { claimAgentStore } = useBankruptcyReferenceStore();
    claimAgentStore.setView(args.isView);
    return (<>
        <Page />
    </>)
}

const meta = {
    title: 'Pages/Reference/ClaimAgents/Page',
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
            routing: { path: ClaimAgentsPath.View }
        })
    },
    args: {
        isView: true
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
            routing: { path: ClaimAgentsPath.New }
        })
    },
    args: {
        isView: false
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