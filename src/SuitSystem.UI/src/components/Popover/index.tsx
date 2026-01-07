import React from 'react';
import { makeStyles, Popover, PopoverSurface, PopoverTrigger, Spinner } from '@fluentui/react-components';
interface IDialog {
    button: React.ReactElement;
    content: React.ReactNode;
    isLoading?: boolean;
}

const useStyles = makeStyles({
    container: {
        display: 'flex',
        flexDirection: 'column',
        rowGap: '10px',
        maxWidth: '800px',
        height: 'fit-content',
    }
});

const PopoverComponent = ({
    button,
    content = <></>,
    isLoading = false
}: IDialog) => {
    if (isLoading) {
        return <Spinner size="extra-tiny" />;
    }
    const styles = useStyles();
    return (
        <Popover withArrow>
            <PopoverTrigger disableButtonEnhancement>{button}</PopoverTrigger>
            <PopoverSurface
            className={styles.container}    
            >{content}</PopoverSurface>
        </Popover>
    );
};
export default PopoverComponent;
