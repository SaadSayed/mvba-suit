import { STATUS_TYPES } from '../../../../../../app/constants/Mailouts/STATUS_TYPES';
import Form from '../../../../../../components/Form';
import * as yup from 'yup';
import { ILetterTemplateListItem } from '../../../../LetterTemplates/List/interfaces';
import { useMailoutStore } from '../../../../../../app/stores/mailoutStore';
import { IListOption } from '../../../../../../app/interfaces/IListOption';
import { MONTH_LIST } from '../../../../../../components/Form/MonthSelector';
import useFormContext from '../../../../../../hooks/useFormContext';
import { ResetIcon } from '../../../../../../components/icons';
import { ISearchFormData } from '.';
import { Button } from '@fluentui/react-components';
import { observer } from 'mobx-react-lite';
import { getYearList } from './yearList';
import { IFilterNames } from './interfaces';

export interface SearchFormInputsProps {
    handleSubmit: (data: ISearchFormData) => void;
    formDefaults: ISearchFormData
}


const SearchFormInputs = (props: SearchFormInputsProps) => {
    const { methods } = useFormContext();
    const { jurisdictionDefaultStore, letterTemplateStore} = useMailoutStore();
    const yearList = getYearList();

    const resetDefaults = () => {
        methods.setValue('Status', '', { shouldDirty: true });
        methods.setValue('Month', [], { shouldDirty: true });
        methods.setValue('Year', [], { shouldDirty: true });
        methods.setValue('Jurisdiction', [], { shouldDirty: true });
        methods.setValue('LetterTemplate', [], { shouldDirty: true });
    };

    return (
        <>
            <Form.InputContainer>
                <Form.ListBuilder<IFilterNames>
                    label="Jurisdiction"
                    name="Jurisdiction"
                    list={jurisdictionDefaultStore.jurisdictionList}
                    fixedHeight
                    useListOption
                    
                    // canFilter
                />
                <Form.ListBuilder<IFilterNames>
                    label="Letter Template"
                    name="LetterTemplate"
                    list={letterTemplateStore.letterListOptions}
                    fixedHeight
                    useListOption
                    
                    //canFilter
                />
                <Form.ListBuilder<IFilterNames>
                    label="Month"
                    name="Month"
                    list={MONTH_LIST}
                    formWidth="150px"
                    useListOption
                />
                <Form.ListBuilder<IFilterNames> 
                    label="Year"
                    name="Year"
                    list={yearList}
                    formWidth="100px"
                    fixedHeight
                    useListOption
                />
                <Form.Select<IFilterNames>
                    label="Status"
                    name="Status"
                    list={STATUS_TYPES}
                    formWidth="200px"
                />
            </Form.InputContainer>
            <Form.ButtonContainer>
                <Form.SaveButton onSubmit={props.handleSubmit} />
                <Button
                    appearance="secondary"
                    icon={<ResetIcon />}
                    onClick={resetDefaults}
                >
                    Reset
                </Button>
            </Form.ButtonContainer>
        </>
    );
};
export default observer(SearchFormInputs)
