import { Message } from "../../../error/Message"
import { IMessageType } from "../interfaces"
import { AlertType } from "../../../../app/interfaces/AlertType";

export interface IAccountMessageProps {
    messageType: IMessageType;
    title?: string;
}

const AccountMessage = (props: IAccountMessageProps) => {
    if (!props.messageType.message || props.messageType.messageType === AlertType.Success) {
        return <></>;
    }
    return <><Message 
        message={props.messageType.message} 
        intent={
            props.messageType.messageType === AlertType.Danger ? 'error' :
            props.messageType.messageType === AlertType.Warning ? 'warning' :
            'info'
        } 
       title={props.title}
    />
    <br />
    </>
}
export default AccountMessage;