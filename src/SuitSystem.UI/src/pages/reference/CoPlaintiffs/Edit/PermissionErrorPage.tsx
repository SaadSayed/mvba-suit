import { Message } from "../../../error/Message";

export const PermissionErrorPage = ({

}: {
}) => {
    return (
        <>
            <Message
                message="You do not have permission to edit."
            />
        </>
    );
}