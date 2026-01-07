import { Body1, makeStyles } from '@fluentui/react-components';
import { ReactNode } from 'react';

const useStyle = makeStyles({
    text: {
        lineHeight: '28px'
    }
});

export const Text = ({ children }: { children: ReactNode }) => {
    const styles = useStyle();
    return (
        <>
            <Body1 className={styles.text}>{children}</Body1>
        </>
    );
};
