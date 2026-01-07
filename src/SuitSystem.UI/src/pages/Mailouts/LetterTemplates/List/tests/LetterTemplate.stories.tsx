import type { StoryObj } from '@storybook/react-vite';
import List from '../List';
import { useStore } from '../../../../../app/stores/store';
import { DEFAULT_MOCK_PERMISSIONS } from '../../../../../app/stores/userStore/defaults';
const LetterTemplateListPage = () => {
    return (
        <>
            <List />
        </>
    );
};

const meta = {
    title: 'Pages/Mailouts/LetterTemplates/List',
    component: LetterTemplateListPage
};
export default meta;
type Story = StoryObj<typeof LetterTemplateListPage>;

export const Primary: Story = {
    args: {}
};
