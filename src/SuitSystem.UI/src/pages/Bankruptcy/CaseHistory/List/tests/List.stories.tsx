import List from "../index";


import { BankruptcyCaseHistoryRoutes } from "../../routes";
import { reactRouterParameters } from "storybook-addon-remix-react-router";
import { StoryObj } from "@storybook/react-vite/*";

const meta = {
    title: 'Pages/Bankruptcy/CaseHistory/HistoryPage',
    component: List,
}

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
        parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '145701560' }
            },
            routing: { path: BankruptcyCaseHistoryRoutes.CaseHistory }
        })
    },
}