import React from 'react';

import * as yup from 'yup';

import Form from '../..';

import { DOCUMENTS } from './constants';
import { DropDownListItemModel } from '../../../../TypeScript/DropDownListItemModel';
import { COUNTY_LIST } from '../../../../app/constants/COUNTY_LIST';
import { Meta, StoryObj } from '@storybook/react-vite';
import { IListOption } from '../../../../app/interfaces/IListOption';

const CheckGroup = (args: {
    name: string;
    label: string;
    checkList: IListOption[];
}) => {
    const [isSaved, setSave] = React.useState(false);
    const [data, setData] = React.useState<any>();

    const validationSchema = yup
        .object()
        .shape({
            [args.name]: yup
                .array()
                .of(yup.string())
                .min(1, `${args.label} is required.`)
        })
        .required();
    interface FormData extends yup.InferType<typeof validationSchema> {}

    const defaultValues = {
        [args.name]:
            args.name === 'Counties' ? ['Bexar', 'Carson', 'Atascosa'] : []
    };

    const onSubmit = (data: FormData) => {
        setData(data);
        setSave(true);
    };

    if (isSaved) {
        return (
            <>
                <p>
                    The following data was submitted:{' '}
                    {data[args.name].toString()}
                </p>
            </>
        );
    }

    return (
        <Form.Context<FormData>
            defaultValues={defaultValues}
            validation={validationSchema}
        >
            <Form.InputContainer>
                <Form.CheckGroup {...args} />
                <div style={{ height: '150px' }} />
            </Form.InputContainer>
            <Form.ButtonContainer>
                <Form.SaveButton onSubmit={onSubmit} />
                <Form.ResetButton />
            </Form.ButtonContainer>
        </Form.Context>
    );
};

const meta: Meta<typeof CheckGroup> = {
    title: 'Components/Forms/CheckGroup',
    component: CheckGroup,
    tags: ['autodocs']
};
export default meta;
type Story = StoryObj<typeof CheckGroup>;

export const Documents: Story = {
    args: {
        name: 'Documents',
        label: 'Select a Document:',
        checkList: DOCUMENTS
    }
};
