
import {
    AttachIcon,
    BuildingBankIcon,
    BuildingHomeIcon,
    BuildingPeopleIcon,
    GavelIcon,
    HistoryIcon,
    PeopleListIcon,
    RealEstateIcon,
} from '../../../../components/icons';
import { useBankruptcyStyles } from '../../styles';


export const createBankruptycCaseTabsConfig = (id: string = '') => {
    const className = useBankruptcyStyles();
    return [
        {
            route: `/bankruptcy/${id}`,
            name: 'Case',
            icon: <BuildingBankIcon className={className.caseIcon} />
        },
        {
            route: `/bankruptcy/${id}/claimants`,
            name: 'Claimants',
            icon: <BuildingPeopleIcon className={className.caseIcon} />
        },
        {
            route: `/bankruptcy/${id}/tracts`,
            name: 'Tracts',
            icon: <RealEstateIcon className={className.caseIcon} />
        },
                {
            route: `/bankruptcy/${id}/participants`,
            name: 'Participants',
            icon: <BuildingHomeIcon className={className.caseIcon} />
        },
        {
            route: `/bankruptcy/${id}/attorneys`,
            name: 'Attorneys',
            icon: <PeopleListIcon className={className.caseIcon} />
        },
        {
            route: `/bankruptcy/${id}/files`,
            name: 'Files',
            icon: <AttachIcon className={className.caseIcon} />
        },
        {
            route: `/bankruptcy/${id}/linked-suits`,
            name: 'Linked Suits',
            icon: <GavelIcon className={className.caseIcon} />
        },
        {
            route: `/bankruptcy/${id}/history`,
            name: 'Case History',
            icon: <HistoryIcon className={className.caseIcon} />
        }
    ] }
