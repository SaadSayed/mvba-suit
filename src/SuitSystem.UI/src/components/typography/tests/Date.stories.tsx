import { Meta, StoryObj } from '@storybook/react-vite';
import { Date as DateComponent } from '../Date';

type Story = StoryObj<typeof DateComponent>;
const meta: Meta<typeof DateComponent> = {
    title: 'components/typography/Date',
    component: DateComponent
};
export default meta;


export const TestDate: Story = {
    args: {
        date: new Date(),
    }
};
export const TestString: Story = {
    args: {
        date: '2023-03-15'
    }
};
export const TestWithOptions: Story = {
    args: {
        date: new Date(),
        options: 'MMMM do, yyyy'
    }
}
export const TestStringWithOptions: Story = {
    args: {
        date: '2023-03-15',
        options: 'MMMM do, yyyy'
    }
};
