import Debug from 'debug';
import { Message } from './Message';
const log = Debug('Not Found ERROR');

const NotFoundError = () => {
    const currentState = window.history.state;
    log('currentState: ', currentState);
    const DEFAULT_MESSAGE =
        'The page you requested cannot be found. Please check the URL and try again.';
    const message = (currentState?.usr?.message as string) ?? DEFAULT_MESSAGE;
    return (
        <>
            <Message title="Not Found" message={message} />
        </>
    );
};
export default NotFoundError;
