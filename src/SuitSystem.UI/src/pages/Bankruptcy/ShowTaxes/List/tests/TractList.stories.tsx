import { StoryObj } from "@storybook/react-vite/*";
import { SHOW_TAXES } from "../../../../../mocks/bankruptcy/tracts/constants/SHOW_TAXES";
import { APItoShowTaxes } from "../../../../../app/api/bankruptcy/case/transforms/showTaxes";
import TractList from "../TractList";

const mockRecords = APItoShowTaxes(SHOW_TAXES.Item);

const meta = {
    title: 'Pages/Bankruptcy/Tracts/ShowTaxes/TractList',
    component: TractList
};
export default meta;
type Story = StoryObj<typeof meta>

export const Default: Story = {
    args: {
        tracts: mockRecords.tracts,
        selections: [], 
        setSelections: (selections) => { console.log(selections); },
        hideAccountsWithoutRecords: false
    },
};