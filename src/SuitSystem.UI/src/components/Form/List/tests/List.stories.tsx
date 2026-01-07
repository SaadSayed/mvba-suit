import type { Meta, StoryObj } from '@storybook/react-vite';
import * as yup from 'yup';
import Form from '../..';
import { COUNTY_LIST } from '../../../../app/constants/COUNTY_LIST';
import Debug from 'debug';
import { validateMultiSelect } from '../../validateSchema';
const log = Debug('ListBuilder.stories');

const Template = (args: {
    name: string;
    label: string;
    list: any[];
    defaultValues: string[];
}) => {
    const validationSchema = yup
        .object({
            County: validateMultiSelect('A county is required.')
        })
        .required();
    type FormData = yup.Asserts<typeof validationSchema>;
    type FormNames = keyof FormData;

    const defaultValues = {
        County: args.defaultValues
    };

    const onSubmit = (data: FormData) => {
        log('submit: ', data);
    };

    return (
  
            <Form.Context<FormData>
                defaultValues={defaultValues}
                validation={validationSchema}
            >
                <Form.InputContainer>
                    <Form.List<FormNames>
                        name="County"
                        label="County"
                        list={args.list}
                    />
                </Form.InputContainer>
                <Form.ButtonContainer>
                    <Form.SaveButton onSubmit={onSubmit} />
                </Form.ButtonContainer>
            </Form.Context>
        
    );
};

const meta: Meta<typeof Template> = {
    title: 'Components/Forms/List',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const County: Story = {
    args: {
        name: 'County',
        label: 'County:',
        list: COUNTY_LIST,
        defaultValues: []
    }
};

export const WithDefaultCounty: Story = {
    args: {
        name: 'County',
        label: 'County:',
        list: COUNTY_LIST,
        defaultValues: ['Anderson']
    }
};
