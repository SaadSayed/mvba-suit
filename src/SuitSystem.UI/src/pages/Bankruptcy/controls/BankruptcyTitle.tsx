import { useLocation, useParams } from 'react-router-dom';
import { useBankruptcyCaseStore } from '../../../app/stores/bankruptcyCase/store';
import { useStore } from '../../../app/stores/store';
import { useEffect, useMemo, useState } from 'react';
import { observer } from 'mobx-react-lite';
import { createBankruptycCaseTabsConfig } from '../Case/Tabs/BankrupctyCaseTabs';
import { getCurrentPageFromUrl } from '../../../app/utilities/strings/getCurrentPageFromUrl';
import { createBankruptcySubtitle } from './utils';
import { bankruptcyHistoryStorage } from '../../../app/stores/bankruptcyCase/storage/bankruptcyHistoryStorage';
import Title from '../../../components/layout/Title';

const BankruptcyTitle = observer(({ action }: { action?: React.ReactNode }) => {
    const { id, id2 } = useParams<{ id: string; id2: string }>();

    const { commentStore, layoutStore } = useStore();
    const {
        caseDetailsStore,
        participantStore,
        tractStore,
        attorneyStore,
        claimantStore
    } = useBankruptcyCaseStore();
    const { pathname } = useLocation();

    const currentPage = useMemo(
        () => getCurrentPageFromUrl(pathname),
        [pathname]
    );

    const [subtitle, setSubtitle] = useState<string | undefined>(undefined);

    const iconOnly =
        layoutStore.screenSize === 'extra-small' ||
        (layoutStore.screenSize === 'small' &&
            layoutStore.fontSize !== 'small') ||
        (layoutStore.screenSize === 'medium' &&
            layoutStore.fontSize === 'large');

    /**
     * Load Bankruptcy Case + Comments
     */
    useEffect(() => {
        if (!id) return;
        const controller = new AbortController();

        const load = async () => {
            const [bankruptcyCase, ] = await Promise.all([
                caseDetailsStore.getCase(id),
                commentStore.loadComments(id)
            ]);

            if (!bankruptcyCase || controller.signal.aborted) return;

            const _subtitle = createBankruptcySubtitle(
                bankruptcyCase,
                participantStore.getDebtorSubtitle // <-- we need to wait for the participant list in the store to load
            );

            setSubtitle(_subtitle);
            if (_subtitle?.trim()) bankruptcyHistoryStorage.set(id, _subtitle);
        };

        load();
        return () => controller.abort();
    }, [id, pathname, participantStore.registry.size]);

    /**
     * Build item nav from stores (data only)
     */
    const itemNav = useMemo(() => {
        if (!id2) return [];

        switch (currentPage) {
            case 'Tracts':
            case 'Property accounts':
                return tractStore.activeTractList.map((t) => ({
                    id: t.id,
                    title: t.accountNumber,
                    route: `/bankruptcy/${id}/tracts/${t.id}`
                }));
            case 'Participants':
                return participantStore.participantList.map((p) => ({
                    id: p.id,
                    title: p.name,
                    route: `/bankruptcy/${id}/participants/${p.id}`
                }));
            case 'Attorneys':
                return attorneyStore.attorneyList.map((a) => ({
                    id: a.id,
                    title: a.name,
                    route: `/bankruptcy/${id}/attorneys/${a.id}`
                }));
            case 'Claimants':
                return claimantStore.claimantList.map((c) => ({
                    id: c.id,
                    title: c.jurisdiction.label,
                    route: `/bankruptcy/${id}/claimants/${c.id}`
                }));
            default:
                return [];
        }
    }, [
        id,
        id2,
        currentPage,
        tractStore.activeTractList.length,
        participantStore.participantList.length,
        attorneyStore.attorneyList.length,
        claimantStore.claimantList.length
    ]);

    const loading =
        caseDetailsStore.loading ||
        participantStore.loading ||
        claimantStore.loading;

    const linkedSuitsConfig = caseDetailsStore.linkedSuits.length > 0 ? {
        name: 'Linked Suits',
        alertText: `${caseDetailsStore.linkedSuits.length}`
    } : undefined;
    
    const alertConfig = linkedSuitsConfig ? [linkedSuitsConfig] : [];
    
    return (
        <Title
            title={{
                text: 'Bankruptcy Case',
                subtitle,
                isLoading: loading
            }}
            tabs={{
                config: createBankruptycCaseTabsConfig(id),
                alertConfig,
                iconOnly
            }}
            nav={itemNav}
            actions={action}
            layout={{
                faviconName: 'bankruptcy_favicon.png',
                tabTitle: `${currentPage} ${caseDetailsStore?.getCaseNumber(id)}`
            }}
        />
    );
});

export default BankruptcyTitle;
