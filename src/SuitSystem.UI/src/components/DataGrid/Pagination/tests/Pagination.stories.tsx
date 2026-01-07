import { Meta, StoryObj } from '@storybook/react-vite';
import Pagination from '../index';
import { IPagination } from '../../../../app/stores/pagination';
import React from 'react';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';

const PaginationTemplate = (args: { pagination: IPagination }) => {
    const [currentPagination, setCurrentPagination] =
        React.useState<IPagination>(args.pagination);

    const onPageChange = (page: number) => {
        console.log(page);
        setCurrentPagination({
            ...currentPagination,
            currentPage: page
        });
    };
    return (
        <Pagination
            pagination={currentPagination}
            onPageChange={onPageChange}
        />
    );
};

const pagination: Meta<typeof Pagination> = {
    title: 'Components/DataGrid/Pagination',
    component: PaginationTemplate
};
export default pagination;
type Story = StoryObj<typeof PaginationTemplate>;

export const Default: Story = {
    args: {
        pagination: {
            currentPage: 1,
            itemsPerPage: 100,
            totalItems: 480,
            totalPages: 5
        }
    }
};
export const TenPages: Story = {
    args: {
        pagination: {
            currentPage: 2,
            itemsPerPage: 100,
            totalItems: 988,
            totalPages: 10
        }
    }
};
export const LargeList: Story = {
    args: {
        pagination: {
            currentPage: 1,
            itemsPerPage: 100,
            totalItems: 8464,
            totalPages: 85
        }
    }
};
export const TestPageButton: Story = {
    args: {
        pagination: {
            currentPage: 1,
            itemsPerPage: 100,
            totalItems: 480,
            totalPages: 5
        }
    },
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step('Click on the next page button', async () => {
            const pageTwoButton = canvas.getByRole('button', { name: /2/ });
            await userEvent.click(pageTwoButton);
        });

        await step('Verify 101 t0 200 is displayed', async () => {
            const itemCount = canvas.getByText(/Showing 101 to 200 of 480/);
            expect(itemCount).toBeInTheDocument();
        });
    }
};
export const TestForwardArrowButton: Story = {
    args: {
        pagination: {
            currentPage: 2,
            itemsPerPage: 100,
            totalItems: 480,
            totalPages: 5
        }
    },
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step('Click on the next page button', async () => {
            const pageTwoButton = canvas.getByTestId(/next/);
            await userEvent.click(pageTwoButton);
        });

        await step('Verify 101 t0 200 is displayed', async () => {
            const itemCount = canvas.getByText(/Showing 201 to 300 of 480/);
            expect(itemCount).toBeInTheDocument();
        });
    }
};
export const TestBackArrowButton: Story = {
    args: {
        pagination: {
            currentPage: 4,
            itemsPerPage: 100,
            totalItems: 480,
            totalPages: 5
        }
    },
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step('Click on the next page button', async () => {
            const pageTwoButton = canvas.getByTestId(/back/);
            await userEvent.click(pageTwoButton);
        });

        await step('Verify 101 t0 200 is displayed', async () => {
            const itemCount = canvas.getByText(/Showing 201 to 300 of 480/);
            expect(itemCount).toBeInTheDocument();
        });
    }
};
export const TestStartArrowButton: Story = {
    args: {
        pagination: {
            currentPage: 4,
            itemsPerPage: 100,
            totalItems: 480,
            totalPages: 5
        }
    },
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step('Click on the next page button', async () => {
            const pageTwoButton = canvas.getByTestId(/start/);
            await userEvent.click(pageTwoButton);
        });

        await step('Verify 101 t0 200 is displayed', async () => {
            const itemCount = canvas.getByText(/Showing 1 to 100 of 480/);
            expect(itemCount).toBeInTheDocument();
        });
    }
};
export const TestEndArrowButton: Story = {
    args: {
        pagination: {
            currentPage: 4,
            itemsPerPage: 100,
            totalItems: 480,
            totalPages: 5
        }
    },
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step('Click on the next page button', async () => {
            const pageTwoButton = canvas.getByTestId(/end/);
            await userEvent.click(pageTwoButton);
        });

        await step('Verify 101 t0 200 is displayed', async () => {
            const itemCount = canvas.getByText(/Showing 401 to 480 of 480/);
            expect(itemCount).toBeInTheDocument();
        });
    }
};
export const TestMiddleButtonFromStart: Story = {
    args: {
        pagination: {
            currentPage: 1,
            itemsPerPage: 100,
            totalItems: 8464,
            totalPages: 85
        }
    },
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step('Click on the next page button', async () => {
            const pageTwoButton = canvas.getByTestId(/middle/);
            await userEvent.click(pageTwoButton);
        });

        await step('Verify 101 t0 200 is displayed', async () => {
            const itemCount = canvas.getByText(/Showing 201 to 300 of 8,464/);
            expect(itemCount).toBeInTheDocument();
        });
    }
};
export const TestMiddleButtonFromEnd: Story = {
    args: {
        pagination: {
            currentPage: 85,
            itemsPerPage: 100,
            totalItems: 8464,
            totalPages: 85
        }
    },
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step('Click on the next page button', async () => {
            const pageTwoButton = canvas.getByTestId(/middle/);
            await userEvent.click(pageTwoButton);
        });

        await step('Verify 101 t0 200 is displayed', async () => {
            const itemCount = canvas.getByText(/Showing 8,201 to 8,300 of 8,464/);
            expect(itemCount).toBeInTheDocument();
        });
    }
};

export const TestMiddleLeftButtonFromMiddle: Story = {
    args: {
        pagination: {
            currentPage: 40,
            itemsPerPage: 100,
            totalItems: 8464,
            totalPages: 85
        }
    },
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step('Click on the next page button', async () => {
            const pageTwoButton = canvas.getByTestId(/middle-left/);
            await userEvent.click(pageTwoButton);
        });

        await step('Verify 101 t0 200 is displayed', async () => {
            const itemCount = canvas.getByText(/Showing 3,701 to 3,800 of 8,464/);
            expect(itemCount).toBeInTheDocument();
        });
    }
};

export const TestMiddleRightButtonFromMiddle: Story = {
    args: {
        pagination: {
            currentPage: 40,
            itemsPerPage: 100,
            totalItems: 8464,
            totalPages: 85
        }
    },
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step('Click on the next page button', async () => {
            const pageTwoButton = canvas.getByTestId(/middle-right/);
            await userEvent.click(pageTwoButton);
        });

        await step('Verify 101 t0 200 is displayed', async () => {
            const itemCount = canvas.getByText(/Showing 4,101 to 4,200 of 8,464/);
            expect(itemCount).toBeInTheDocument();
        });
    }
};
