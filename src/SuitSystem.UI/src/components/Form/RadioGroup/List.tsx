import { IListOption } from '../../../app/interfaces/IListOption';
import { useFormContext, Controller } from 'react-hook-form';
import { Radio, RadioGroup, Text } from '@fluentui/react-components';
import { IRadioListOption } from '../../../app/interfaces/IRadioListOption';
import { RadioListOption } from './RadioListOption';
import useGlobalFormContext from '../../../hooks/useFormContext';

import { useSpanStyles } from '../Span';
import { findListOption } from '../../../app/utilities/listOption/findListOption';
import { useStore } from '../../../app/stores/store';

export interface IListGroupOptions {
    list: IListOption[] | IRadioListOption[];
    name: string;
    layout?: 'horizontal' | 'vertical' | 'horizontal-stacked';
}

const List = (props: IListGroupOptions) => {
    const { systemStore } = useStore();
    const { control } = useFormContext();
    const layout = props.layout || 'vertical';
    const { isView } = useGlobalFormContext();
    if (isView) {
        const styles = useSpanStyles();
        return (
            <>
                <Controller
                    control={control}
                    name={props.name}
                    render={({ field }) => {
                        const option = findListOption(field.value, props.list);
                        return (
                            <div
                                style={{
                                    paddingTop: '6px'
                                }}
                            >
                                <Text className={styles.span}>
                                    {field.value && <>{option?.label}</>}
                                </Text>
                            </div>
                        );
                    }}
                />
            </>
        );
    }

    const handleFocus = () => {
        systemStore.setDisableNavigation(true);
    };
    const handleBlur = (RHFOnBlur: () => void) => {
        systemStore.setDisableNavigation(false);
        RHFOnBlur(); // This is the React Hook Form onBlur event.
    };

    return (
        <div>
            <Controller
                control={control}
                name={props.name}
                render={({ field }) => (
                    <>
                        <RadioGroup
                            layout={layout}
                            onChange={field.onChange}
                            name={field.name}
                            value={field.value}
                            onFocus={handleFocus}
                            onBlur={() => handleBlur(field.onBlur)}
                            ref={field.ref}
                        >
                            {props.list?.map((option, index) => (
                                <Radio
                                    id={`${props.name.replace(
                                        /\s/gm,
                                        '-'
                                    )}-${option?.value?.replace(/\s/gm, '-')}`}
                                    key={index}
                                    value={option.value}
                                    label={<RadioListOption option={option} />}
                                    style={{
                                        minWidth:
                                            layout === 'vertical'
                                                ? '500px'
                                                : '100px',
                                        blockSize: 'fit-content'
                                    }}
                                />
                            ))}
                        </RadioGroup>
                    </>
                )}
            />
        </div>
    );
};
export default List;
