import { useParams } from "react-router-dom";
import { useBankruptcyCaseStore } from "../../../../../app/stores/bankruptcyCase/store";
import { useEffect, useState } from "react";
import Claims from './Claims/List'
import { observer } from "mobx-react-lite";

const ClaimFormList = () => {
    const { id, id2 } = useParams();
    const { claimantStore } = useBankruptcyCaseStore();
    const [ claimIds, setClaimIds ] = useState<string[]>([]);

    useEffect(() => {
        const fetchList = async () => {
            if (id && id2) {
                const response = await claimantStore.getClaimant(id2);
                if (response) {
                    
                    setClaimIds(response.bankruptcyClaimIds);
                }
            }
        };
        fetchList();
    }, [id, id2]);

    return <Claims claimIds={claimIds} />;
}
export default observer(ClaimFormList);