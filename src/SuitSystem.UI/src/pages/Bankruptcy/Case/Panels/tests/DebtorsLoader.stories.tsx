import type { StoryObj } from '@storybook/react-vite';
import DebtorsPanelLoader from '../DebtorsPanelLoader';
import { CardPanel } from '../../../../../components/CasePanel/CardPanel';


const Template = () => {
    return <>
    <CardPanel title={''}>
        <DebtorsPanelLoader />
    </CardPanel>

    </>
}



const meta = {
    title: 'Pages/Bankruptcy/Case/Panels/DebtorsPanelLoader',
    component: Template,
}

export default meta;

type Story = StoryObj<typeof meta>;

export const Default: Story = {
    
}
