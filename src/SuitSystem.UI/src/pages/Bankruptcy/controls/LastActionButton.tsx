import { useParams } from "react-router-dom";
import { useBankruptcyCaseStore } from "../../../app/stores/bankruptcyCase/store";
import { useStore } from "../../../app/stores/store";
import { observer } from "mobx-react-lite";
import { Button, MenuButton, ToolbarButton } from "@fluentui/react-components";

const LastActionButton = () => {
        const { id } = useParams<{ id: string }>();
        const { userStore } = useStore();
        const { caseDetailsStore } = useBankruptcyCaseStore();
        const { layoutStore } = useStore();

        // Check if the user has permission to send the last action
        if (!userStore.effectiveUserPermissions.canSendLastAction || !id) {
            return <></>;
        } 

        return (<>
            <ToolbarButton
                onClick={() => caseDetailsStore.sendLastAction(id)}
                disabled={caseDetailsStore.loadingLastAction}
                appearance="subtle"
          
            >
                {layoutStore.windowDimensions.width < 1600
                    ? "Last Action"
                    : "Send Last Action"}
            </ToolbarButton>
        </>)
    }
export default observer(LastActionButton);