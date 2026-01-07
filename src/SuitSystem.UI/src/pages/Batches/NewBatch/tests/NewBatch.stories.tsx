import type { Meta, StoryObj } from '@storybook/react-vite';
import Debug from 'debug';
import NewBatch from '..';
const log = Debug('src/stories/batches/NewBatch.stories.tsx');

const meta: Meta<typeof NewBatch> = {
    title: 'Pages/Batches/NewBatch',
    component: NewBatch
};
export default meta;
type Story = StoryObj<typeof NewBatch>;

export const Page: Story = {};
