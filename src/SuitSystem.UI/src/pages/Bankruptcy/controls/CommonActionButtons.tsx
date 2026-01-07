import AddNewButton from "./AddNewButtton"
import GenerateDocumentButton from "./GenerateDocumentButton";
import LastActionButton from "./LastActionButton";

import React from "react";
import OldUIButton from "./OldUIButton";
import CreateEmailButton from "./CreateEmail";

export const CommonActionButtons = () => {
    return (
        <>
            <OldUIButton />
            <CreateEmailButton key={'create-email-button'} />
            <AddNewButton key={'add-new-bankruptcy-button'} />
            <GenerateDocumentButton key={'generate-bankruptcy-documents-button'} />
            <LastActionButton key={'last-action-button'} />
        </>
    );
};
