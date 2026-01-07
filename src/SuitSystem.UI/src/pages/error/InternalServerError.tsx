import Debug from 'debug';
import { Message } from './Message';
const log = Debug('Internal Server ERROR');

const InternalServerError = () => {
    const currentState = window.history.state;
    log("currentState: ", currentState);
    const DEFAULT_MESSAGE = "The server encountered an unexpected condition that prevented it from fulfilling the request."
    const message = currentState?.usr?.message ?? DEFAULT_MESSAGE;
    return (<>
        <Message 
            title="Internal"
            message={message}
        />
    </>)
}
export default InternalServerError;