import { Subtitle2 } from '@fluentui/react-components';
import { use } from 'chai';
import { useDisplayTextStyles } from './DisplayText';

export const DisplaySubtitle = ({ text }: { text: string }) => {
    const styles = useDisplayTextStyles();
    return (
        <>
            <Subtitle2 className={styles.subtitle}>{text}</Subtitle2>
            <br />
        </>
    );
};
