import Debug from 'debug';
import { Message } from './Message';
import React from 'react';
const log = Debug('Unathorized ERROR');

interface IUnauthorizedErrorProps {
    title?: string;
    message?: string;
}

const UnauthorizedError = (props: IUnauthorizedErrorProps) => {
    const currentState = window.history.state;
    log("currentState: ", currentState);
    const DEFAULT_MESSAGE = "You are not authorized to view this resource."
    
    const message = props.message?  currentState?.usr?.message : DEFAULT_MESSAGE;
    return (<>
        <Message 
            title={props.title ?? "Unauthorized"}
            message={message}
        />
    </>)
}
export default UnauthorizedError;