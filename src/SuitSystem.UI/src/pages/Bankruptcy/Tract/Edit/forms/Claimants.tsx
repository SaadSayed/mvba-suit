import { useEffect, useState } from "react";
import { useBankruptcyCaseStore } from "../../../../../app/stores/bankruptcyCase/store";
import List from "../../../Claimant/Edit/forms/Claims/List";
import { useParams } from "react-router-dom";

export const Claimants = () => {
    const { tractStore } = useBankruptcyCaseStore();
    const { id, id2 } = useParams<{ id: string; id2: string }>();
    const [ claimIds, setClaimIds] = useState<string[]>([]);

    useEffect(() => {
        if (id && id2) {
            const fetchList = async () => {
                const tract = await tractStore.getTract(id2);
                if (tract) {
                    setClaimIds(tract.bankruptcyClaims)
                }
            };

            fetchList();
        }
    }, [tractStore.registry.size]);

    return (<>
     <List claimIds={claimIds} />
    </>)
}