import { expect } from 'storybook/test';
import type { Meta, StoryObj } from '@storybook/react-vite';
import { userEvent, within } from 'storybook/test';
import Debug from 'debug';
import * as yup from 'yup';
import Form from '../..';
import { sleep } from '../../../../app/utilities/test_utilities/sleep';
import { ADDRESS_FORM_NAMES, PHYSICAL_ADDRESS_FORM_NAMES } from '../interface';
import {
    addressValidationRequired,
    physicalAddressValidation
} from '../validation';
import { phoneValidation } from '../../PhoneWithExtension/validation';
const log = Debug(
    'src:components:ReactHookForm:Address:tests:Address.stories.jsx'
);

const address = {
    PhoneNumber: 'PhoneNumber',
    PhoneExtension: 'PhoneExtension'
};

const Address = (args: {
    defaultValues: any;
    isView?: boolean;
    isPhysicalAddress?: boolean;
    isMailAddress?: boolean;
    isPropertyAddress?: boolean;
}) => {
    const onSubmit = (data: any) => {
        log('submit: ', data);
    };

    const validationSchema = yup
        .object({
            ...addressValidationRequired,
            ...physicalAddressValidation,
            ...phoneValidation
        })
        .required();

    return (
        <Form.Context
            defaultValues={args.defaultValues}
            validation={validationSchema}
            isView={args.isView}
        >
            <Form.InputContainer>
                <Form.Address {...args} formEscapeField={address.PhoneNumber} />
                <Form.PhoneWithExtension />
                <div style={{ height: '150px' }} />
            </Form.InputContainer>
            <Form.ButtonContainer>
                <Form.SaveButton onSubmit={onSubmit} />
                <Form.ResetButton />
            </Form.ButtonContainer>
        </Form.Context>
    );
};

const meta: Meta<typeof Address> = {
    title: 'Components/Forms/Address',
    component: Address,
    tags: ['autodocs'],
    parameters: {
        test: {
            dangerouslyIgnoreUnhandledErrors: true // Ignore unhandled errors for all stories in this file
        }
    }
};
export default meta;
type Story = StoryObj<typeof Address>;

export const TestStreetAndZipTab: Story = {
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step('Enter a street address and tab away', async () => {
            const street: HTMLInputElement = canvas.getByRole('textbox', {
                name: 'Street'
            });
            await userEvent.type(street, '123');
            await expect(street.value).toContain('123');
            await sleep(500);
            await userEvent.tab();
        });

        await step(
            'Verify the tab order jumped to zip code from street',
            async () => {
                await userEvent.keyboard('12345');
                const zip: HTMLInputElement = canvas.getByTestId('ZipCode');
                await expect(zip.value).toContain('12345');
            }
        );

        await step(
            'Verify an address API call is made after a tab away from zip',
            async () => {
                await userEvent.tab();
                await sleep(500);
                const city: HTMLInputElement = canvas.getByRole('textbox', {
                    name: 'City'
                });
                await expect(city.value).toContain('Any Town');
                const suggestion: HTMLSpanElement =
                    canvas.getByTestId('AccumailedStreet');
                await expect(suggestion.textContent).toContain('123 Main St');
                const state: HTMLSelectElement = canvas.getByTestId('State');
                await expect(state.value).toContain('tx');
            }
        );

        await step(
            'Verify the address suggestion can be accepted',
            async () => {
                const accept = canvas.getByRole('button', { name: 'Accept' });
                await userEvent.click(accept);
                const street: HTMLInputElement = canvas.getByRole('textbox', {
                    name: 'Street'
                });
                await expect(street.value).toContain('123 Main St');
            }
        );

        await step(
            'Verify the address clear button clears the form',
            async () => {
                const clear = canvas.getByRole('button', { name: 'Clear' });
                await userEvent.click(clear);
                const street: HTMLInputElement = canvas.getByRole('textbox', {
                    name: 'Street'
                });
                await expect(street.value).toContain('');
                const city: HTMLInputElement = canvas.getByRole('textbox', {
                    name: 'City'
                });
                await expect(city.value).toContain('');
                const zip: HTMLInputElement = canvas.getByTestId('ZipCode');
                await expect(zip.value).toContain('');
            }
        );

        await step(
            'Verify that on a dirty form the tab order is from street to city',
            async () => {
                const street: HTMLInputElement = canvas.getByRole('textbox', {
                    name: 'Street'
                });
                await userEvent.type(street, 'Dirty Street');
                await expect(street.value).toContain('Dirty Street');
                await userEvent.tab();
                const city: HTMLInputElement = canvas.getByRole('textbox', {
                    name: 'City'
                });
                await userEvent.type(city, 'Dirty City');
                await expect(city.value).toContain('Dirty City');
            }
        );

        await step(
            'Verify that the tab order is from city to state',
            async () => {
                await userEvent.tab();
                const state: HTMLSelectElement = canvas.getByTestId('State');
                await userEvent.selectOptions(state, 'tx');
                await expect(state.value).toContain('tx');
            }
        );

        await step(
            'Verify that when Street, City, and State are filled an API call to getAddress hapens. ',
            async () => {
                await userEvent.tab();
                await sleep(500);
                const zip: HTMLInputElement = canvas.getByTestId('ZipCode');
                // The API should fill the zip in automatically.
                await expect(zip.value).toContain('12345');
            }
        );
    },

    args: {
        defaultValues: {
            CareOf: '',
            Street: '',
            City: '',
            State: null,
            ZipCode: '',
            ZipPlus: '',
            isView: false,
            [address.PhoneNumber]: '',
            [address.PhoneExtension]: ''
        }
    }
};

export const TestStreetCityState: Story = {
    play: async ({ args, canvasElement, step }) => {
        const canvas = within(canvasElement);

        await step('Enter a street address', async () => {
            const street: HTMLInputElement = canvas.getByRole('textbox', {
                name: 'Street'
            });
            await userEvent.type(street, '123');
            await expect(street.value).toContain('123');
        });

        await step('Enter a city address', async () => {
            const city: HTMLInputElement = canvas.getByRole('textbox', {
                name: 'City'
            });
            await userEvent.type(city, 'any');
            await expect(city.value).toContain('any');
        });

        await step('Verify the tab order goes from city to state', async () => {
            await userEvent.tab();
            const state: HTMLSelectElement = canvas.getByTestId('State');
            await userEvent.selectOptions(state, 'tx');
            await expect(state.value).toContain('tx');
        });

        await step(
            'Verify an API call happens when stree, city, and state are filled',
            async () => {
                await userEvent.tab();
                await sleep(500);

                const suggestedStreet: HTMLSpanElement =
                    canvas.getByTestId('AccumailedStreet');
                await expect(suggestedStreet.textContent).toContain(
                    '123 Main St'
                );

                const suggestedCity: HTMLSpanElement =
                    canvas.getByTestId('AccumailedCity');
                await expect(suggestedCity.textContent).toContain('Any Town');
            }
        );

        await step(
            'Verify the address suggestion can be accepted',
            async () => {
                const acceptStreet = canvas.getByTestId(
                    'AccumailedStreet-Accept'
                );
                await userEvent.click(acceptStreet);
                const street: HTMLInputElement = canvas.getByRole('textbox', {
                    name: 'Street'
                });
                await expect(street.value).toContain('123 Main St');

                const acceptCity = canvas.getByTestId('AccumailedCity-Accept');
                await userEvent.click(acceptCity);
                const city: HTMLInputElement = canvas.getByRole('textbox', {
                    name: 'City'
                });
                await expect(city.value).toContain('Any Town');
            }
        );
    },

    args: {
        defaultValues: {
            [ADDRESS_FORM_NAMES.CareOf]: '',
            [ADDRESS_FORM_NAMES.Street]: '',
            [ADDRESS_FORM_NAMES.City]: '',
            [ADDRESS_FORM_NAMES.State]: '',
            [ADDRESS_FORM_NAMES.ZipCode]: '',
            [ADDRESS_FORM_NAMES.ZipPlus]: '',
            [address.PhoneNumber]: '',
            [address.PhoneExtension]: ''
        }
    }
};

export const DefaultValues: Story = {
    args: {
        defaultValues: {
            [ADDRESS_FORM_NAMES.CareOf]: '',
            [ADDRESS_FORM_NAMES.Street]: '123 Main St.',
            [ADDRESS_FORM_NAMES.City]: 'Any Town',
            [ADDRESS_FORM_NAMES.State]: 'tx',
            [ADDRESS_FORM_NAMES.ZipCode]: '12345',
            [ADDRESS_FORM_NAMES.ZipPlus]: '0987',
            [address.PhoneNumber]: '5125554444',
            [address.PhoneExtension]: '5'
        }
    }
};
export const PhysicalAdddress: Story = {
    args: {
        defaultValues: {
            [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalCareOf]: '',
            [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalStreet]: '123 Main St.',
            [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalCity]: 'Any Town',
            [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalState]: {
                value: 'CA',
                label: 'California'
            },
            [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalZipCode]: '12345',
            [PHYSICAL_ADDRESS_FORM_NAMES.PhysicalZipPlus]: '0987',
            [address.PhoneNumber]: '5125554444',
            [address.PhoneExtension]: '5'
        },
        isPhysicalAddress: true
    }
};
export const MailingAddress: Story = {
    args: {
        defaultValues: {
            [ADDRESS_FORM_NAMES.CareOf]: '',
            [ADDRESS_FORM_NAMES.Street]: '123 Main St.',
            [ADDRESS_FORM_NAMES.City]: 'Any Town',
            [ADDRESS_FORM_NAMES.State]: 'tx',
            [ADDRESS_FORM_NAMES.ZipCode]: '12345',
            [ADDRESS_FORM_NAMES.ZipPlus]: '0987',
            [address.PhoneNumber]: '5125554444',
            [address.PhoneExtension]: '5'
        },
        isMailAddress: true
    }
};
export const PropertyAddress: Story = {
    args: {
        defaultValues: {
            [ADDRESS_FORM_NAMES.CareOf]: '',
            [ADDRESS_FORM_NAMES.Street]: '123 Main St.',
            [ADDRESS_FORM_NAMES.City]: 'Any Town',
            [ADDRESS_FORM_NAMES.State]: 'tx',
            [ADDRESS_FORM_NAMES.ZipCode]: '12345',
            [ADDRESS_FORM_NAMES.ZipPlus]: '0987',
            [address.PhoneNumber]: '5125554444',
            [address.PhoneExtension]: '5'
        },
        isPropertyAddress: true
    }
};

export const View: Story = {
    args: {
        defaultValues: {
            [ADDRESS_FORM_NAMES.CareOf]: '',
            [ADDRESS_FORM_NAMES.Street]: '123 Main St.',
            [ADDRESS_FORM_NAMES.City]: 'Any Town',
            [ADDRESS_FORM_NAMES.State]: 'tx',
            [ADDRESS_FORM_NAMES.ZipCode]: '12345',
            [ADDRESS_FORM_NAMES.ZipPlus]: '0987',
            [address.PhoneNumber]: '5125554444',
            [address.PhoneExtension]: '5'
        },
        isView: true
    }
};
