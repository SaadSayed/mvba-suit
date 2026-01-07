import Debug from 'debug';
import { Message } from './Message';
const log = Debug('Forbidden ERROR');

const ForbiddenError = () => {
    const currentState = window.history.state;
    log("currentState: ", currentState);
    const DEFAULT_MESSAGE = "The server understood the request but refuses to authorize it."
    
    const message = currentState?.usr?.message ?? DEFAULT_MESSAGE;
    return (<>
        <Message 
            title="Authorization"
            message={message}
        />
    </>)
}
export default ForbiddenError;