import type { StoryObj } from '@storybook/react-vite';
import CaseDetailsLoader from '../CaseDetailsLoader';
import { CardPanel } from '../../../../../components/CasePanel/CardPanel';


const Template = () => {
    return <>
    <CardPanel title={''}>
        <CaseDetailsLoader />
    </CardPanel>

    </>
}



const meta = {
    title: 'Pages/Bankruptcy/Case/Panels/CaseDetailsLoader',
    component: Template,
}

export default meta;

type Story = StoryObj<typeof meta>;

export const Default: Story = {
    
}
