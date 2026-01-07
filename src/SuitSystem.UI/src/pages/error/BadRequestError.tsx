import Debug from 'debug';
import { Message } from './Message';
const log = Debug('Bad Request ERROR');

const BadRequestError = () => {
    const currentState = window.history.state;
    log("currentState: ", currentState);
    const DEFAULT_MESSAGE = "The server cannot process the request due to something that is perceived to be a client error (e.g., malformed request syntax, invalid request message framing, or deceptive request routing).";
    
    const message = currentState?.usr?.message ?? DEFAULT_MESSAGE;
    return (<>
        <Message 
            title="Bad Request"
            message={message}
        />
    </>)
}
export default BadRequestError;