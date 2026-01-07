import * as yup from 'yup';
import Form from '../..';
import Debug from 'debug';
import { StoryObj } from '@storybook/react-vite';
import { validateMultiSelect } from '../../validateSchema';
import { Dropdown } from '..';
import { STATE_LIST } from '../../../../app/constants/STATE_LIST';

const log = Debug('stories:PhoneWithExtension');

const Template = (args: {
    defaultValues: {
        List: string[];
    };
}) => {
    const validationSchema = yup.object({
        List: validateMultiSelect('Required Field')
    });

    const defaultValues = {
        List: []
    };
    const onSubmit = (data: any) => {
        log('submit: ', data);
    };

    return (
        <Form.Context
            defaultValues={args.defaultValues}
            validation={validationSchema}
        >
            <Form.InputContainer>
                <Dropdown name="List" label="Dropdown" list={STATE_LIST} />
            </Form.InputContainer>
            <Form.ButtonContainer>
                <Form.SaveButton onSubmit={onSubmit} />
                <Form.ResetButton />
            </Form.ButtonContainer>
        </Form.Context>
    );
};

const meta = {
    title: 'Components/Forms/DropdownMultiSelect',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const Primary: Story = {
    args: {
        defaultValues: {
            List: []
        }
    }
};
export const WithDefaults: Story = {
    args: {
        defaultValues: {
            List: ['tx', 'ca', 'or']
        }
    }
};
