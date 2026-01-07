import React, { ChangeEvent } from 'react';
import { Checkbox as FluentCheckbox,  CheckboxOnChangeData } from '@fluentui/react-components';
import { IListOption } from '../../../app/interfaces/IListOption';
import { useStore } from '../../../app/stores/store';

innerHeight;
interface IOwnProps {
    option: IListOption;
    name: string;
    values: string[];
    handleChange: ((ev: ChangeEvent<HTMLInputElement>, data: CheckboxOnChangeData) => void)

    id: string;
}

const Checkbox = ({
    option,
    name,
    values = [],
    handleChange,

    id
}: IOwnProps) => {
    const {layoutStore} = useStore();
    return (
        <>
            <FluentCheckbox
                label={option.label}
                id={id}
                value={option.value}
                name={name}
                onChange={handleChange}
                checked={values?.includes(`${option?.value}`) ?? false}
                size={layoutStore.fontSize === 'large' ? 'large' : 'medium'}
            />
        </>
    );
};
export default Checkbox;
