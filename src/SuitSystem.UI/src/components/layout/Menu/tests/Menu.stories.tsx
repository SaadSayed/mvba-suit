import type { StoryObj } from '@storybook/react-vite';
import Menu from '../';
const MenuTest = () => {
    return (
        <>
            <Menu />
        </>
    );
};

const meta = {
    title: 'Components/Menu/FullMenu',
    component: MenuTest
};
export default meta;
type Story = StoryObj<typeof MenuTest>;

export const Primary: Story = {
    args: {}
};
