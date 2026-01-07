import React, { ChangeEvent } from 'react';
import { IListOption } from '../../../app/interfaces/IListOption';
import Checkbox from './CheckBox';
import { CheckboxOnChangeData, Text } from '@fluentui/react-components';
import useGlobalFormContext from '../../../hooks/useFormContext';

import Debug from 'debug';
import { printListOptions } from '../../../app/utilities/listOption/printListOptions';
import { useSpanStyles } from '../Span';
import { findListOptions } from '../../../app/utilities/listOption/findListOption';
const log = Debug('components:ReactHookForm:CheckGroup:List');

interface IOwnProps {
    list: IListOption[];
    name: string;
    values: string[];
    handleChange: (
        ev: ChangeEvent<HTMLInputElement>,
        data: CheckboxOnChangeData
    ) => void;
}

const List = (props: IOwnProps) => {
    const { isView } = useGlobalFormContext();
    if (isView) {
        const styles = useSpanStyles();
        const options = findListOptions(props.values, props.list);
        return (
            <div style={{ paddingTop: '6px'}}>
                <Text className={styles.span}>{printListOptions(options)}</Text>
            </div>
        );
    }
    return (
        <>
            <div>
                {props.list.map((option, index) => (
                    <Checkbox
                        id={`${props.name.replace(
                            /\s/gm,
                            '-'
                        )}-${option.label.replace(/\s/gm, '-')}`}
                        handleChange={props.handleChange}
                        option={option}
                        key={index}
                        name={props.name}
                        values={props.values}
                    />
                ))}
            </div>
        </>
    );
};
export default List;
