import { makeStyles, Toolbar } from '@fluentui/react-components';

export interface ITitleActionBarProps {
    isLoading?: boolean;
    action?: React.ReactNode;
}

const useActionStyles = makeStyles({
    actionContainer: {
      display: 'flex',
    justifyContent: 'flex-end',
    //    minWidth: 0, // ✅ prevent overflow
     //   maxWidth: '100%', // ✅ constrain to flex area
     //   overflowX: 'hidden', // ✅ hides anything too wide
      //  flexShrink: 0,        


    },
    toolbar: {
      //  width: 'auto',
      //  flexShrink: 1
    }
});

const ActionBar = (props: ITitleActionBarProps) => {
    const styles = useActionStyles();
    if (!props.action) return <></>;
    return (
        <>
            <div
                className={styles.actionContainer}
                style={{
                    marginRight: '0px'
                }}
            >
                <Toolbar className={styles.toolbar}>{props.action}</Toolbar>
            </div>
        </>
    );
};
export default ActionBar;
