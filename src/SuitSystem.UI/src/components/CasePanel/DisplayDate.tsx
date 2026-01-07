import { Body1, Body1Strong, Display, Text } from '@fluentui/react-components';
import { formatDate } from '../../app/utilities/date/formatDate';
import { useDisplayTextStyles } from './DisplayText';
import { Loader } from '../layout/SideNav/loaders/Loader';
import DisplayLoader from './DisplayLoader';




export const DisplayDate = ({
    date,
    label,
    showBlank = false,
    bold = false,
    boldLabel = true,
    isLoading = false,
    className = ''
}: {
    date?: Date | string;
    label?: string;
    boldLabel?: boolean;
    bold?: boolean;
    showBlank?: boolean;
    className?: string;
    isLoading?: boolean;
}) => {
    if (isLoading) {
        return <DisplayLoader />;
    }

    if (!date && !showBlank) return <></>;

    const styles = useDisplayTextStyles();
    return (
        <Text className={className ? className : styles.text}>
            {label && boldLabel ? <Body1Strong>{label} </Body1Strong> : ''}
            {label && !boldLabel ? <Body1>{label} </Body1> : ''}

            {bold ? (
                <Body1Strong>{formatDate(date)}</Body1Strong>
            ) : (
                <Body1>{formatDate(date)}</Body1>
            )}
            <br />
        </Text>
    );
};
