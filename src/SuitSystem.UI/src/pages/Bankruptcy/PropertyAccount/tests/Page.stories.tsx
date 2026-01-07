import type { StoryObj } from '@storybook/react-vite';
import Page from '../Edit';
import { reactRouterParameters} from "storybook-addon-remix-react-router"
import { BankruptcyPropertyAccountRoutes } from '../routes';
import { useStore } from '../../../../app/stores/store';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';

const Template = (args: { isView: boolean}) => {
    const { userStore } = useStore();
    const{ tractStore } = useBankruptcyCaseStore();
    userStore.mockPermissions({
        canChangeLookupData: true,
        isAdmin: true,
        canChangeBankruptcies: true,
    });
    tractStore.setView(args.isView);
    return (<>
        <Page />
    </>)
}

const meta = {
    title: 'Pages/Bankruptcy/PropertyAccount/Page',
    component: Template
};

export default meta;
type Story = StoryObj<typeof meta>;

const PATH_PARAMS = { id: '145701560', id2: '145795660', id3: '145796661' }
export const View: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: PATH_PARAMS
            },
            routing: { path: BankruptcyPropertyAccountRoutes.View }
        })
    },
    args: {
        isView: true
    },
    decorators: [
        (Story: any) => {
     
            return <Story />;
        }
    ]
};

export const Edit: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: PATH_PARAMS
            },
            routing: { path: BankruptcyPropertyAccountRoutes.View }
        })
    },
    args: {
        isView: false
    },
    decorators: [
        (Story: any) => {
            const { userStore } = useStore();
            const{ tractStore } = useBankruptcyCaseStore();
            userStore.mockPermissions({
                canChangeLookupData: true,
                isAdmin: true,
                canChangeBankruptcies: true,
            });
            tractStore.setView(false);
     
            return <Story />;
        }
    ]
};
