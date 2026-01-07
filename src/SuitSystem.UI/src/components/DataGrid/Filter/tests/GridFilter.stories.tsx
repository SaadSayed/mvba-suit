import { useState } from 'react';
import type { Meta, StoryObj } from '@storybook/react';
import { within, userEvent, expect } from 'storybook/test';
import GridFilter from '../GridFilter';

const meta: Meta<typeof GridFilter> = {
  title: 'Components/DataGrid/GridFilter',
  component: GridFilter,
  parameters: { layout: 'centered' },
};
export default meta;

type Story = StoryObj<typeof GridFilter>;

export const ListSearch: Story = {
  render: () => {
    const Wrapper = () => {
      const [term, setTerm] = useState('');
      return (
        <GridFilter
          placeholder="Search ..."
          searchTerm={term}
          setSearchTerm={setTerm}
        />
      );
    };
    return <Wrapper />;
  },
  play: async ({ canvasElement }) => {
    const c = within(canvasElement);
    const input = await c.findByRole('textbox', { name: /search/i });
    await userEvent.clear(input);
    await userEvent.type(input, 'alpha bravo');
    await expect(input).toHaveValue('alpha bravo');
  },
};

export const AdvanceSearch: Story = {
  args: {
    defaultSearchTerm: 'beta',
    useLargeSearchBox: false,
  },
  render: (args) => {
    const Wrapper = () => {
      const [term, setTerm] = useState('');
      return (
        <GridFilter
          onAdvanceSearch={() => {}}
          {...args}
        />
      );
    };
    return <Wrapper />;
  },
  play: async ({ canvasElement }) => {
    const c = within(canvasElement);
    const input = await c.findByRole('textbox', { name: /search/i });
    await userEvent.clear(input);
    await userEvent.type(input, 'world{enter}');
    await expect(input).toHaveValue('world');
  },
};
