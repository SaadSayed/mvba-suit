import { StoryObj } from "@storybook/react-vite/*";
import { SHOW_TAXES } from "../../../../../mocks/bankruptcy/tracts/constants/SHOW_TAXES";
import { APItoShowTaxes } from "../../../../../app/api/bankruptcy/case/transforms/showTaxes";
import TractTaxCard from "../TractTaxCard";

const mockRecords = APItoShowTaxes(SHOW_TAXES.Item);

const meta = {
    title: 'Pages/Bankruptcy/Tracts/ShowTaxes/TractTaxCard',
    component: TractTaxCard
};
export default meta;
type Story = StoryObj<typeof meta>

export const Default: Story = {
    args: {
        tract: mockRecords.tracts[0],
        selections: [], 
        setSelections: (selections) => { console.log(selections); },
        hideAccountsWithoutRecords: false
    },
};