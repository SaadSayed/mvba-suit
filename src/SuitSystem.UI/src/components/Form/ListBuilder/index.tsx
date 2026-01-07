import DualListBox from 'react-dual-listbox';
import { Controller, useFormContext } from 'react-hook-form';
import useGlobalFormContext from '../../../hooks/useFormContext';
import { IListOption } from '../../../app/interfaces/IListOption';
import Wrapper from '../helpers/Wrapper';
import { IRHFComponentProps } from '../interfaces';
import { ICONS } from './icons';
import { findListOptions, findUnmatchedIds } from '../../../app/utilities/listOption/findListOption';
import { useEffect, useState } from 'react';
import { Message } from '../../../pages/error/Message';
import { alertToast } from '../../../app/api/configuration/alertToast';
import { Alert } from '../../../TypeScript/Alert';
import { Button, Text } from '@fluentui/react-components';
import { Dropdown } from '../Dropdown';
import { printListOptions } from '../../../app/utilities/listOption/printListOptions';
import { useSpanStyles } from '../Span';
import { unionToString } from '../../../app/utilities/types/unionToString';
import { userGridViewStorage, userMultiselectStorage } from '../../../app/stores/storage/storage';

export interface IOwnProps<T> extends IRHFComponentProps<T> {
    list: IListOption[];
    canFilter?: boolean;
    useListOption?: boolean;
    errorList?: IListOption[];
    fixedHeight?: boolean;
}

const determineHeight = (list: IListOption[], fixed: boolean) => {
    if (fixed) {
        return 'listbox-short';
    }
    const len = list.length;
    if (len < 20) {
        return 'listbox-short';
    } else {
        return 'listbox-medium';
    }
};

/**
 * Listbuilder uses React-Dual-Listbox
 * https://github.com/jakezatecky/react-dual-listbox
 * @param props
 */
export const ListBuilder = <T,>(props: IOwnProps<T>) => {
    const { control } = useFormContext();
      const userMultiselect = userMultiselectStorage.get();
    const [isSimpleValue, setIsSimpleValue] = useState(
        props.useListOption ? false : true
    );
    const [isLoading, setIsLoading] = useState(true);
    const { methods, isView, currentValues } = useGlobalFormContext();
    const styles = useSpanStyles();
    const name = unionToString(props.name);

    const handleRemoveBadData = (badData: string[]) => {
        const { setValue } = methods;
        const value = methods.getValues(name);
        const newValue = value.filter((v: string) => !badData.includes(v));
        setValue(name, newValue, { shouldDirty: true });
    };

    useEffect(() => {
        const unknownListTypeArr = currentValues[name];
  
        if (unknownListTypeArr && unknownListTypeArr.length > 0) {
            if (unknownListTypeArr[0].hasOwnProperty('label')) {
                setIsSimpleValue(false);
            } else {    
                setIsSimpleValue(true); 
            }
        }
        setIsLoading(false);
    }, []);

    const id = props.id ? props.id : name;
    const options = props.list ?? [];

    const assignedClass = determineHeight(options, props.fixedHeight ?? false);

    if (userMultiselect === 'dropdown') {
        // Render Fluent Dropdown Multiselect
        return <Dropdown {...props} />;
    }

    if (isLoading)
        return (
            <Wrapper {...props}>
                {' '}
                <></>
            </Wrapper>
        );
    
    return (
        <Wrapper {...props}>
            <Controller
                control={control}
                name={name}
                render={({ field: { onChange, value, ref } }) => {
                    const [error, setError] = useState<string | undefined>(
                        undefined
                    );
                    const [badData, setBadData] = useState<string[]>([]);
                    if (value.length > 0 && isSimpleValue && !error) {
                        const unmatchedIds = findUnmatchedIds(value, options);
                        if (unmatchedIds.length > 0) {
                            // Match the missing ids to the error list if one is available.
                            const errorList = props.errorList
                                ? [
                                      ...findListOptions(unmatchedIds, options),
                                      ...(props.errorList ?? [])
                                  ]
                                : [];
                        
                            const stringList =
                                errorList.length > 0
                                    ? errorList.map((item) => item.label)
                                    : unmatchedIds;
                            const errorText = `The items ${new Intl.ListFormat().format(stringList)} are not in the list.`;
                            setError(errorText);
                            setBadData(unmatchedIds);
                        }
                    }
                    if (isView) {
                        const selectedOptions = isSimpleValue
                            ? findListOptions(value, options)
                            : value;
                        return (
                            <div
                                style={{
                                    paddingTop: '6px'
                                }}
                            >
                                <Text className={styles.span}>
                                    {printListOptions(selectedOptions)}
                                </Text>
                            </div>
                        );
                    }

                  
                    return (
                        <>
                            <DualListBox
                                icons={ICONS}
                                canFilter={props.canFilter ?? false}
                                options={options}
                                selected={value}
                                onChange={onChange}
                                className={assignedClass}
                                availableRef={ref} // left-side box
                                id={id}
                                //selectedRef={ref} // right-side box
                                simpleValue={isSimpleValue} // <-- return IListOption[] instead of string[]
                                disabled={props.isDisabled ?? false}
                                data-testid={`Multiselect-${name}`}
                            />
                            {error && (
                                <>
                                    <Message
                                        title={'Data'}
                                        message={error}
                                        intent="warning"
                                    />
                                    <Button
                                        appearance="primary"
                                        onClick={() => {
                                            setError(undefined);
                                            handleRemoveBadData(badData);
                                            setBadData([]);
                                            alertToast({
                                                Type: 'success',
                                                Text: `${props.name} list has been updated.`
                                            } as Alert);
                                        }}
                                    >
                                        Remove invalid {name}
                                    </Button>
                                </>
                            )}
                        </>
                    );
                }}
            />
        </Wrapper>
    );
};
