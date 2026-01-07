import {
    MessageBar,
    MessageBarTitle,
    MessageBarBody,
    MessageBarIntent,
    makeStyles,
    shorthands,
} from '@fluentui/react-components';

const useClasses = makeStyles({
    container: {
        display: 'flex',
        flexDirection: 'column',
        ...shorthands.gap('10px')
    }
});

export const Message = ({
    intent = 'warning', // "info", "warning", "error", "success"
    message = 'Sorry, an unexpected error has occured.',
    title = 'Action'
}: {
    intent?: MessageBarIntent;
    message?: string;
    title?: string;
}) => {
    const classes = useClasses();

    return (
        <div className={classes.container}>
            <MessageBar key={intent} intent={intent} shape="square">
                <MessageBarBody>
                    <MessageBarTitle>
                        {title}
                    </MessageBarTitle>
                    {message}
                </MessageBarBody>
            </MessageBar>
        </div>
    );
};
