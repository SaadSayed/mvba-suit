import { Badge, makeStyles, tokens, ToolbarButton, Tooltip } from "@fluentui/react-components";
import { CalculatorIcon, CalculatorUpdateIcon } from "../../../../../components/icons";
import { useBankruptcyCaseStore } from "../../../../../app/stores/bankruptcyCase/store";
import { observer } from "mobx-react-lite";
import { useEffect, useState } from "react";
import { useParams, Link, useNavigate } from "react-router-dom";
import TeachingPopover from "../../../../../components/TeachingPopover";
import { TeacheringPopoverIds } from "../../../../../app/stores/userSettings/constants";

const alertBadgeStyles = makeStyles({
    badge: {
       color: tokens.colorStatusDangerForeground1,
    },
});

const UpdateTaxes = () => {
    const { caseDetailsStore} = useBankruptcyCaseStore();
    const [ taxAlert, setTaxAlert ] = useState("Update Taxes");
    const [ alertType, setAlertType ] = useState("");
    const styles = alertBadgeStyles();
    const navigate = useNavigate();
    const{ id } = useParams<{ id: string }>();
    useEffect(() => {
        const fetchCaseDetails = async () => {
            if (!id) return;
            const bkCase = await caseDetailsStore.getCase(id);
            if (bkCase) {
                setTaxAlert(`${bkCase.taxesLastChecked.message}`);
                setAlertType(bkCase.taxesLastChecked.messageType);
            }
        };
        fetchCaseDetails();
    }, [caseDetailsStore]);


    return (<>
        <Tooltip content={taxAlert} relationship="label">
            <Link
                to={`/bankruptcy/${id}/tracts/update-taxes`}
            >
                <TeachingPopover
                    popoverId={TeacheringPopoverIds.UpdateTaxes}
                    title="Update Taxes"
                    body={<>
                        The Update Taxes button allows you to refresh the tax information for all tracts in this bankruptcy case. This ensures that you have the most current tax data available.
                    </>}
                    onLearnMore={() => navigate(`/bankruptcy/${id}/tracts/update-taxes`)}
                >
            <ToolbarButton
                appearance="subtle"
                icon={
                <>
               
               
                      {alertType==='danger' ? <CalculatorUpdateIcon
                        className={styles.badge}
                      /> : <CalculatorIcon />}
               
                </>
               
            }
                aria-label="Update Taxes"   
            >
                
                </ToolbarButton>
                </TeachingPopover>
            </Link>
   
        </Tooltip>
    </>)
}
export default observer(UpdateTaxes);