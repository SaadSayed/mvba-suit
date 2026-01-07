import { Link, Text } from '@fluentui/react-components';
import { IPhone } from '../../app/interfaces/IPhone';
import { use } from 'chai';
import { useDisplayTextStyles } from './DisplayText';

export const DisplayPhone = ({ phone, label, }: { phone?: IPhone, label?: string;  }) => {
    if (!phone || !phone.formattedNumber) return <></>;
    const styles = useDisplayTextStyles();
    const displayLabel = label && phone?.formattedNumber ?`${label}: ` : '';
    return (
        <Text className={styles.text}>
            {displayLabel}
            <Link href={phone.uri}>
                {phone.formattedNumber} <br />
            </Link>
        </Text>
    );
};
