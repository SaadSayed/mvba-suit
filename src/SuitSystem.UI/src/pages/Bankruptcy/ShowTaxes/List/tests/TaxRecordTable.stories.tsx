import { StoryObj } from "@storybook/react-vite/*";
import TaxRecordTable from "../TaxRecordTable";
import { SHOW_TAXES } from "../../../../../mocks/bankruptcy/tracts/constants/SHOW_TAXES";
import { APIToTaxRecord } from "../../../../../app/api/bankruptcy/propertyAccounts/transforms";
import { APItoShowTaxes } from "../../../../../app/api/bankruptcy/case/transforms/showTaxes";

const mockRecords = APItoShowTaxes(SHOW_TAXES.Item);

const meta = {
    title: 'Pages/Bankruptcy/Tracts/ShowTaxes/TaxRecordTable',
    component: TaxRecordTable
};
export default meta;
type Story = StoryObj<typeof meta>

export const Default: Story = {
    args: {
        taxRecords: mockRecords.tracts[0].propertyAccounts[0].taxRecord,
        selections: [], 
        setSelections: (selections) => { console.log(selections); }   
    },
};