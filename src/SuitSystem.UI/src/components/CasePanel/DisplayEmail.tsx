import { Text, Link } from '@fluentui/react-components';
import { isNonEmptyString } from '../../app/utilities/form/isNotEmptyString';
import { useDisplayTextStyles } from './DisplayText';

export const DisplayEmail = ({ email, label }: { email?: string, label?: string}) => {
    if (!email || !isNonEmptyString(email)) return <></>;
    const styles = useDisplayTextStyles();

    return (<Text className={styles.text}>
        {label ? label + ': ' : ''}<Link href={`mailto:${email}`}>{email}</Link><br />
    </Text>)
}