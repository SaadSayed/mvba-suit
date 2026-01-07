import { observer } from 'mobx-react-lite';
import { Text } from '@fluentui/react-components';
import Form from '../../../../../components/Form';
import { IMergeTractsFormNames } from './interfaces';
import { useBankruptcyCaseStore } from '../../../../../app/stores/bankruptcyCase/store';
import { useEffect, useState } from 'react';
import { IListOption } from '../../../../../app/interfaces/IListOption';

interface IMergeFormProps {
    list: IListOption[];
}

const MergeForm = ({ list }: IMergeFormProps) => {
    if (list.length === 0) {
        return (
            <Form.InputContainer>
                <Text>
                    No property descriptions are available for selected tracts.
                    They will be merged with no property description.
                </Text>
            </Form.InputContainer>
        );
    } else if (list.length === 1) {
        return (
            <Form.InputContainer>
                <Text>
                    Selected tracts will be merged with the property description:{' '}
                    {list[0].label}.
                </Text>
            </Form.InputContainer>
        );
    }
    return (
        <>
            <Form.InputContainer>
                <Form.Select<IMergeTractsFormNames>
                    name="PropertyDescription"
                    label="Property Description"
                    list={list}
                />
            </Form.InputContainer>
        </>
    );
};
export default MergeForm;
