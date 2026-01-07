import Form from '../../../../../../components/Form';
import * as yup from 'yup';
import SearchFormInputs, { SearchFormInputsProps } from './SearchFromInputs';
import { IListOption } from '../../../../../../app/interfaces/IListOption';
import { observer } from 'mobx-react-lite';
import { useMailoutStore } from '../../../../../../app/stores/mailoutStore';
import { validateMultiSelect } from '../../../../../../components/Form/validateSchema';
import { filterValidation } from './validation';



export type ISearchFormData = {
    Status: string;
    Month: IListOption[];
    Year: IListOption[];
    Jurisdiction: IListOption[];
    LetterTemplate: IListOption[];
};

const SearchForm = (props: SearchFormInputsProps) => {

    return (
        <>
            <Form.Context<ISearchFormData>
                defaultValues={props.formDefaults}
                validation={filterValidation}
            >
                <SearchFormInputs
                    handleSubmit={props.handleSubmit}
                    formDefaults={props.formDefaults}
                />
            </Form.Context>
        </>
    );
};
export default observer(SearchForm);
