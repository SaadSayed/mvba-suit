import type { StoryObj } from '@storybook/react-vite';
import Page from '../Edit';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import { BankruptcyAttorneysRoutes } from '../routes';
import { useStore } from '../../../../app/stores/store';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';

const Template = (args: { isView: boolean}) => {
    const { userStore } = useStore();
    const { attorneyStore } = useBankruptcyCaseStore();
    userStore.mockPermissions({
        canChangeLookupData: true,
        canChangeBankruptcies: true,
        isAdmin: true
    });
    attorneyStore.setView(args.isView);
    return (<>
        <Page />
        <div style={{ height: '400px' }}></div>
    </>)
}

const meta = {
    title: 'Pages/Bankruptcy/Attorney/Page',
    component: Template
};

export default meta;
type Story = StoryObj<typeof meta>;

export const View: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '145701560', id2: '145703563'}
            },
            routing: { path: BankruptcyAttorneysRoutes.View }
        })
    },
    args: {
        isView: true
    },
    decorators: [
        (Story: any) => {
            const { userStore } = useStore();
            const { attorneyStore } = useBankruptcyCaseStore();
            userStore.mockPermissions({
                canChangeLookupData: true,
                canChangeBankruptcies: true,
                isAdmin: true
            });
            attorneyStore.setView(true);
     
            return <Story />;
        }
    ],
};
export const Edit: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '145701560', id2: '145703563'}
            },
            routing: { path: BankruptcyAttorneysRoutes.View }
        })
    },
    args: {
        isView: false
    },
    decorators: [
        (Story: any) => {
            
            return <Story />;
        }
    ],
};
