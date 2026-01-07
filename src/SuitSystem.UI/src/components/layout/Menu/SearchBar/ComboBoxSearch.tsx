import {
    Combobox,
    ComboboxProps,
    Option,
    makeStyles
} from '@fluentui/react-components';
import React from 'react';
import { SearchTypes } from './interfaces';
import { convertSearchTypeToPlaceholder } from './utils';

interface ComboBoxSearchProps {
    searchType: SearchTypes;
    searchTerms: string[];
    handleUpdate: (selections: string[]) => void;
    handleKeyboardSearch: (
        event: React.KeyboardEvent<HTMLInputElement>
    ) => void;
    selections: string[];
    id: string;
}
const useStyles= makeStyles({
    search: {
       
    },
});


const ComboBoxSearch = ({
    id,
    searchType,
    selections,
    searchTerms,
    handleUpdate,
    handleKeyboardSearch
}: ComboBoxSearchProps) => {
    const [value, setValue] = React.useState("");
    const placeholder = convertSearchTypeToPlaceholder(searchType);
    
    const styles = useStyles();
    const onFocus = () => {
        setValue("");
      };
    
      // update value to selected options on blur
      const onBlur = () => {
        setValue(selections.join(", "));
      };
    
      // update value on input change
      const onChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        setValue(event.target.value);
      };

      const onSelect: ComboboxProps["onOptionSelect"] = (event, data) => {
        // update selectedOptions
        handleUpdate(data.selectedOptions);
    
        // reset value to an empty string after selection
        setValue("");
      };
    return (
        <>
            <Combobox
                id={id}
                multiselect
                onOptionSelect={onSelect}
                placeholder={placeholder}
                value={value}
                onBlur={onBlur}
                onChange={onChange}
                onFocus={onFocus}
                onKeyDown={handleKeyboardSearch}
                width={100}
                style={{
                   // width: '180px',
                    minWidth: '180px',
                }}
            >
                {searchTerms?.map((option) => (
                    <Option 
                    
                    key={option}>{option}</Option>
                ))}
            </Combobox>
        </>
    );
};
export default ComboBoxSearch;
