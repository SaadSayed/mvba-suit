import { transformClerkModelToClerk } from '../../../../../app/api/referencePages/clerks/transformClerkModelToClerk';
import { CLERKS_LIST } from '../../../../../mocks/referencePages/clerks/constants/CLERKS_LIST';
import ClerkView from '../ViewCard';
import type { Meta, StoryObj } from '@storybook/react-vite';

const meta: Meta<typeof ClerkView> = {
    title: 'Pages/Reference/Clerks/View',
    component: ClerkView,
    parameters: {
        id: CLERKS_LIST.Items[0].Id
    }
};
export default meta;
type Story = StoryObj<typeof ClerkView>;

export const Clerk: Story = {
    args: {
        clerk: transformClerkModelToClerk(
            CLERKS_LIST.Items[0]
        )
    }
};
