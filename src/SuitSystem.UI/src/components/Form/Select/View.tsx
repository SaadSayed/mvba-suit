import { IListOption } from '../../../app/interfaces/IListOption';
import { Controller, useFormContext } from 'react-hook-form';

import { Text, makeStyles } from '@fluentui/react-components';
import Wrapper from '../helpers/Wrapper';
import { fixSpanLabelAlignment, useSpanStyles } from '../Span';
import { ThemeContext } from '../../../contexts/themeContext';
import { useContext } from 'react';
import { DisplayText } from '../../CasePanel';
import { useStore } from '../../../app/stores/store';
interface ViewProps {
    name: string;
    label: string;
    list: IListOption[];
}

export const View = ({ name, label, list }: ViewProps) => {
    const { verticalFormAlignment } = useContext(ThemeContext);
    const { layoutStore } = useStore();
    const { control } = useFormContext();
    const style = useSpanStyles();
    return (
        <>
            <Controller
                control={control}
                name={name}
                render={({ field: { value } }) => {
                    const hasValue =
                        value !== null && value !== undefined && value !== '';
                    if (hasValue && list.length > 0) {
                        const selectedOption = list.find(
                            (x) => x.value === value
                        );

                        if (verticalFormAlignment) {
                            return (
                                <>
                                    <DisplayText
                                        label={`${label}`}
                                        boldLabel
                                        text={value}
                                    />
                                </>
                            );
                        }

                        return (
                            <Wrapper label={label} name={name}>
                                <div
                                    style={{
                                        lineHeight: '28px',
                                        paddingTop: fixSpanLabelAlignment(
                                            layoutStore.fontSize
                                        )
                                    }}
                                >
                                    <Text className={style.span}>
                                        {selectedOption?.label}
                                    </Text>
                                </div>
                            </Wrapper>
                        );
                    }
                    return <></>;
                }}
            />
        </>
    );
};
