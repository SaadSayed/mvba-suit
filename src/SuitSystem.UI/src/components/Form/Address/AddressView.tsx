import Wrapper from '../helpers/Wrapper';
import { AddressComponentProps } from './interface';
import useGlobalFormContext from '../../../hooks/useFormContext';
import { Text } from '@fluentui/react-components';
import { useSpanStyles } from '../Span';
import { listOptionTypeGuard } from '../../../app/utilities/listOption/listOptioNTypeGuard';
import { DisplayText } from '../../CasePanel';

export const AddressView = <T, >({
    addressViewLabel='',
    CareOfName = 'CareOf',
    StreetName = 'Street',
    CityName = 'City',
    StateName = 'State',
    ZipCodeName = 'ZipCode',
    ZipPlusName = 'ZipPlus'
}: AddressComponentProps<T>) => {
    const { currentValues } = useGlobalFormContext();
    const styles = useSpanStyles();

    const CareOf = currentValues[CareOfName];
    const Street = currentValues[StreetName];
    const City = currentValues[CityName];
    const State = currentValues[StateName];
    const ZipCode = currentValues[ZipCodeName];
    const ZipPlus = currentValues[ZipPlusName];
    const plus = ZipPlus ? `-${ZipPlus}` : '';
    const formatState = listOptionTypeGuard(State) ? State.value.toUpperCase() : State ?  `${State.toUpperCase()} ` : '';

    return (
        <>
            <Wrapper label={addressViewLabel} name="Address">
                <div className={styles.span} style={{ paddingTop: '7px' }}>
                    {CareOf && (
                        <>
                            <Text>{CareOf}</Text>
                            <br />
                        </>
                    )}
                    {Street && (
                        <>
                            <Text>{Street}</Text>
                            <br />
                        </>
                    )}
                    {(City || State || ZipCode || plus) && (
                        <>
                            <Text>
                                {City}, {formatState} {ZipCode}
                                {plus}
                            </Text>
                        </>
                    )}
                </div>
            </Wrapper>
        </>
    );
};
