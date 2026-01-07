import React, { useEffect } from 'react';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import List from './List';
import { observer } from 'mobx-react-lite';
import { useLocation, useParams } from "react-router-dom";

const ParticipantList = () => {
    const { id } = useParams(); // current bankruptcy case ID
    const { participantStore } = useBankruptcyCaseStore();

    React.useEffect(() => {
        if (!id) return;
        participantStore.loadParticipants(id); // load participants for new case ID
    }, [id]);
    return <List participantList={participantStore.participantList} />;
};
export default observer(ParticipantList);
