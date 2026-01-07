import React from 'react';
import { FormWidth } from '../interfaces';
import Wrapper from '../helpers/Wrapper';
import useFormContext from '../../../hooks/useFormContext';
import { IDateRangeProps } from './interfaces';
import { Date } from '../DatePicker/Date';

export const DateRange = <T,>(props: IDateRangeProps<T>) => {
    const extStyles: React.CSSProperties = {
        paddingTop: '5px',
        paddingRight: '10px',
        paddingLeft: '10px',
        textAlign: 'right',
        float: 'left'
    };
    const { methods } = useFormContext();

    const isError =
        typeof methods?.formState?.errors?.[`${props.endDateName}`] !==
        'undefined';

    return (
        <Wrapper
            label={props.label}
            name={isError ? props.name : props.endDateName}
        >
            <div
                style={{
                    display: 'flex',
                    flexDirection: 'row'
                }}
            >
                <div style={{ float: 'left' }}>
                    <Date
                        formWidth={FormWidth.XSmall}
                        name={props.name}
                        label=""
                    />
                </div>
                <div
                    style={{
                        ...extStyles
                    }}
                >
                    -
                </div>
                <div>
                    <Date name={props.endDateName} label="" />
                </div>
            </div>
        </Wrapper>
    );
};
