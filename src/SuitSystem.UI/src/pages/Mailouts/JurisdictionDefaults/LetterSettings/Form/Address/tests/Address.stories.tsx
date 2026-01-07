import type { StoryObj } from '@storybook/react-vite';
import Form from '../../../../../../../components/Form';
import { addressValidation } from '../validation';
import * as yup from 'yup';
import { userEvent, within } from 'storybook/test';
import { expect } from 'storybook/test';

import { reactRouterParameters} from "storybook-addon-remix-react-router"
import { sleep } from '../../../../../../../app/utilities/test_utilities/sleep';
import Address from '../index';
import { RoutePath } from '../../../../../routes';
import { LETTER_DEFAULT_L001_3311 } from '../../../../../../../mocks/mailouts/constants/jurisdictionLetterDefaults/LETTER_DEFAULT_L001_331';
import { APItoJurisdictionLetterDefault } from '../../../../../../../app/api/mailout/jurisdictionLetterDefaults/transforms/APItoJurisdictionLetterDefault';

const validation = yup
    .object({
        ...addressValidation
    })
    .required();
type FormData = yup.Asserts<typeof validation>;

const Template = (args: { defaultValues: FormData }) => {
    return (
        <>
            <Form.Context
                defaultValues={args.defaultValues}
                validation={validation}
            >
                <Form.InputContainer>
                    <Address
                        letter={APItoJurisdictionLetterDefault(
                            LETTER_DEFAULT_L001_3311.Item
                        )}
                    />
                </Form.InputContainer>
                <Form.ButtonContainer>
                    <Form.SaveButton onSubmit={() => {}} />
                    <Form.ResetButton />
                </Form.ButtonContainer>
            </Form.Context>
        </>
    );
};

const meta = {
    title: 'Pages/Mailouts/JurisdictionDefaults/LetterDefaults/Form/Address',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const Primary: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '42', letterId: 'L001_3311' }
            },
            routing: { path: `${RoutePath.JurisdictionLetterEdit}/:id` }
        })
    },
    args: {
        defaultValues: {
            ReturnAddress: 'branchoffice',
            LetterheadAddress: 'branchoffice',
            LetterPhoneNumber: 'jurisdiction'
        }
    }
};

export const DifferentDefaults: Story = {
    parameters: {
        reactRouter: reactRouterParameters({
            location: {
                pathParams: { id: '42', letterId: 'L001_3311' }
            },
            routing: { path: `${RoutePath.JurisdictionLetterEdit}/:id` }
        })
    },
    args: {
        defaultValues: {
            ReturnAddress: 'jurisdiction',
            LetterheadAddress: 'fieldoffice',
            LetterPhoneNumber: 'alternate'
        }
    }
};

