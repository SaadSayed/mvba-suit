import { expect } from 'storybook/test';
import type { Meta, StoryObj } from '@storybook/react-vite';
import { userEvent, within } from 'storybook/test';
import * as yup from 'yup';
import { taxRecordValidation } from '../validation';
import Form from '../../../../../../../../components/Form';
import { TAX_YEAR_DEFAULTS } from '../defaults';
import { TaxRecord } from '../TaxRecord';
import { TaxYearType } from '../interface';
import { sleep } from '../../../../../../../../app/utilities/test_utilities/sleep';
const validation = yup
    .object({
        ...taxRecordValidation
    })
    .required();

const Template = () => {
    return (
        <div
            style={{
                width: '400px'
            }}
        >
            <Form.Context
                defaultValues={TAX_YEAR_DEFAULTS}
                validation={validation}
            >
                <Form.InputContainer>
                    <TaxRecord />
                </Form.InputContainer>
                <Form.ButtonContainer>
                    <Form.SaveButton onSubmit={() => {}} />
                    <Form.ResetButton />
                </Form.ButtonContainer>
            </Form.Context>
        </div>
    );
};

const meta: Meta<typeof Template> = {
    title: 'Pages/Mailouts/LetterTemplates/TaxYears/TaxRecord',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const Primary: Story = {};

export const TestShowBetween: Story = {
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step("Select 'between years inclusive'", async () => {
            const taxRecords: HTMLSelectElement = canvas.getByRole('combobox', {
                name: /include only tax records/i
            });
            await userEvent.selectOptions(taxRecords, TaxYearType.Between);
        });
        await step(
            "Expect 'Begin Year' and 'End Year' inputs to be visible",
            async () => {
                await sleep(500);

                const beginYear = canvas.getByRole('textbox', {
                    name: /Begin Year/i
                });

                expect(beginYear).toBeInTheDocument();
                const endYear = canvas.getByRole('textbox', {
                    name: /End Year/i
                });
                expect(endYear).toBeInTheDocument();
            }
        );
    }
};
export const TestAllTaxRecords: Story = {
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step("Select 'between years inclusive'", async () => {
            const taxRecords: HTMLSelectElement = canvas.getByRole('combobox', {
                name: /include only tax records/i
            });
            await userEvent.selectOptions(taxRecords, 'all');
        });
        await step(
            "Expect 'Begin Year' and 'End Year' inputs to not be visible",
            async () => {
                await sleep(500);

                const beginYear = canvas.queryByRole('textbox', {
                    name: /Begin Year/i
                });
                expect(beginYear).toBeNull();
                const endYear = canvas.queryByRole('textbox', {
                    name: /End Year/i
                });
                expect(endYear).toBeNull();
            }
        );
    }
};

export const TestEndAndBeginYearsAreRequired: Story = {
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step("Select 'between years inclusive'", async () => {
            const taxRecords: HTMLSelectElement = canvas.getByRole('combobox', {
                name: /include only tax records/i
            });
            await userEvent.selectOptions(taxRecords, TaxYearType.Between);
        });
        await step(
            "Expect 'Begin Year' and 'End Year' inputs to be in the document",
            async () => {
                await sleep(500);

                const beginYear = canvas.queryByRole('textbox', {
                    name: /Begin Year/i
                });
                expect(beginYear).toBeInTheDocument();
                const endYear = canvas.queryByRole('textbox', {
                    name: /End Year/i
                });
                expect(endYear).toBeInTheDocument();
            }
        );

        await step('Click the save button', async () => {
            const save = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(save);
        });

        await step('Expect validation error messages', async () => {
            const beginYearError = canvas.getAllByText(
                /Begin year is required/i
            );

            expect(beginYearError.length).toBeGreaterThan(0);
            const endYearError = canvas.getAllByText(/End year is required/i);
            expect(endYearError.length).toBeGreaterThan(0);
        });
    }
};

export const TestBeginYearMustBeDigits: Story = {
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step("Select 'between years inclusive'", async () => {
            const taxRecords: HTMLSelectElement = canvas.getByRole('combobox', {
                name: /include only tax records/i
            });
            await userEvent.selectOptions(taxRecords, TaxYearType.Between);
        });
        await step(
            "Expect 'Begin Year' and 'End Year' inputs to be in the document",
            async () => {
                await sleep(500);

                const beginYear = canvas.queryByRole('textbox', {
                    name: /Begin Year/i
                });
                expect(beginYear).toBeInTheDocument();
                const endYear = canvas.queryByRole('textbox', {
                    name: /End Year/i
                });
                expect(endYear).toBeInTheDocument();
            }
        );

        await step("Fill in the 'Begin Year' input with 'abc'", async () => {
            const beginYear = canvas.getByRole('textbox', {
                name: /Begin Year/i
            });
            await userEvent.type(beginYear, 'abc');
        });

        await step('Click the save button', async () => {
            const save = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(save);
        });

        await step('Expect validation error message', async () => {
            const beginYearError = canvas.getAllByText(/Must be only digits/i);
            expect(beginYearError.length).toBeGreaterThan(0);
        });
    }
};

export const TestEndYearMustBeDigits: Story = {
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step("Select 'between years inclusive'", async () => {
            const taxRecords: HTMLSelectElement = canvas.getByRole('combobox', {
                name: /include only tax records/i
            });
            await userEvent.selectOptions(taxRecords, TaxYearType.Between);
        });
        await step(
            "Expect 'Begin Year' and 'End Year' inputs to be in the document",
            async () => {
                await sleep(500);
                const beginYear = canvas.queryByRole('textbox', {
                    name: /Begin Year/i
                });
                expect(beginYear).toBeInTheDocument();
                const endYear = canvas.queryByRole('textbox', {
                    name: /End Year/i
                });
                expect(endYear).toBeInTheDocument();
            }
        );

        await step("Fill in the 'Begin Year' input with 'abc'", async () => {
            await sleep(500);
            const beginYear = canvas.getByRole('textbox', {
                name: /End Year/i
            });
            await userEvent.type(beginYear, 'abc');
        });

        await step('Click the save button', async () => {
            await sleep(500);
            const save = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(save);
        });

        await step('Expect validation error message', async () => {
            const beginYearError = canvas.getAllByText(/Must be only digits/i);
            expect(beginYearError.length).toBeGreaterThan(0);
        });
    }
};

export const TestBeginYearMustBeFourDigits: Story = {
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step("Select 'between years inclusive'", async () => {
            const taxRecords: HTMLSelectElement = canvas.getByRole('combobox', {
                name: /include only tax records/i
            });
            await userEvent.selectOptions(taxRecords, TaxYearType.Between);
        });
        await step(
            "Expect 'Begin Year' and 'End Year' inputs to be in the document",
            async () => {
                await sleep(500);
                const beginYear = canvas.queryByRole('textbox', {
                    name: /Begin Year/i
                });
                expect(beginYear).toBeInTheDocument();
                const endYear = canvas.queryByRole('textbox', {
                    name: /Begin Year/i
                });
                expect(endYear).toBeInTheDocument();
            }
        );

        await step("Fill in the 'Begin Year' input with 'abc'", async () => {
            const beginYear = canvas.getByRole('textbox', {
                name: /Begin Year/i
            });
            await userEvent.type(beginYear, '197');
        });
        await sleep(500);
        await step('Click the save button', async () => {
            const save = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(save);
        });

        await step('Expect validation error message', async () => {
            const beginYearError = canvas.getAllByText(
                /Year must be exactly 4 digits/i
            );
            expect(beginYearError.length).toBeGreaterThan(0);
        });
    }
};

export const TestEndYearMustBeFourDigits: Story = {
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step("Select 'between years inclusive'", async () => {
            const taxRecords: HTMLSelectElement = canvas.getByRole('combobox', {
                name: /include only tax records/i
            });
            await userEvent.selectOptions(taxRecords, TaxYearType.Between);
        });
        await step(
            "Expect 'Begin Year' and 'End Year' inputs to be in the document",
            async () => {
                await sleep(500);
                const beginYear = canvas.queryByRole('textbox', {
                    name: /Begin Year/i
                });
                expect(beginYear).toBeInTheDocument();
                const endYear = canvas.queryByRole('textbox', {
                    name: /End Year/i
                });
                expect(endYear).toBeInTheDocument();
            }
        );

        await step("Fill in the 'Begin Year' input with 'abc'", async () => {
            const beginYear = canvas.getByRole('textbox', {
                name: /End Year/i
            });
            await userEvent.type(beginYear, '197');
        });

        await step('Click the save button', async () => {
            const save = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(save);
        });

        await step('Expect validation error message', async () => {
            const beginYearError = canvas.getAllByText(
                /Year must be exactly 4 digits/i
            );
            expect(beginYearError.length).toBeGreaterThan(0);
        });
    }
};

export const TestThatFormCanBeSavedWithBeginAndEndYear: Story = {
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Fill in the form', async () => {
            const taxRecords: HTMLSelectElement = canvas.getByRole('combobox', {
                name: /include only tax records/i
            });
                
            await userEvent.selectOptions(taxRecords, TaxYearType.Between);
               await sleep(500);
            const beginYear = canvas.getByRole('textbox', {
                name: /Begin Year/i
            });
            await sleep(500);
            await userEvent.type(beginYear, '1970');
            const endYear = canvas.getByRole('textbox', { name: /End Year/i });
            await userEvent.type(endYear, '1971');
        });

        await step('Click the save button', async () => {
            const save = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(save);
        });

        await step('Expect no validation error messages', async () => {
            const lengthError = canvas.queryAllByText(
                /Year must be exactly 4 digits/i
            );
            expect(lengthError.length).toBe(0);

            const digitError = canvas.queryAllByText(/Must be only digits/i);
            expect(digitError.length).toBe(0);

            const beginYearError = canvas.queryAllByText(
                /Begin year is required/i
            );
            expect(beginYearError.length).toBe(0);
            const endYearError = canvas.queryAllByText(/End year is required/i);
            expect(endYearError.length).toBe(0);
        });
    }
};

export const TestThatFormCanBeSavedWithOutBeginAndEndYear: Story = {
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);
        await step('Fill in the form', async () => {
            const taxRecords: HTMLSelectElement = canvas.getByRole('combobox', {
                name: /include only tax records/i
            });
            await userEvent.selectOptions(taxRecords, 'all');
        });

        await step('Click the save button', async () => {
            await sleep(500);
            const save = canvas.getByRole('button', { name: /save/i });
            await userEvent.click(save);
        });

        await step('Expect no validation error messages', async () => {
            const lengthError = canvas.queryAllByText(
                /Year must be exactly 4 digits/i
            );
            expect(lengthError.length).toBe(0);

            const digitError = canvas.queryAllByText(/Must be only digits/i);
            expect(digitError.length).toBe(0);

            const beginYearError = canvas.queryAllByText(
                /Begin year is required/i
            );
            expect(beginYearError.length).toBe(0);
            const endYearError = canvas.queryAllByText(/End year is required/i);
            expect(endYearError.length).toBe(0);
        });
    }
};
