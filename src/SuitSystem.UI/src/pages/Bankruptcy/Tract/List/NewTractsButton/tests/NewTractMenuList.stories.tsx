import { reactRouterParameters } from "storybook-addon-remix-react-router";
import NewTractMenuList from "../NewTractMenuList";
import { BankruptcyRoutes } from "../../../../routes";
import { StoryObj } from "@storybook/react/*";
import { useEffect } from "react";
import { useBankruptcyCaseStore } from "../../../../../../app/stores/bankruptcyCase/store";

const Template = () => {
    const { tractStore } = useBankruptcyCaseStore();
    useEffect(() => {
        tractStore.loadTracts('145701560' )
    }, []);

    return <NewTractMenuList />;
}

const meta = {
    title: 'Pages/Bankruptcy/Tracts/Components/NewTractMenuList',
    component: Template
};

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '145701560' }
            },
        })
    }
}
