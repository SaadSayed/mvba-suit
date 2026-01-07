import {
    AttachIcon,
    AttachTextIcon,
    BuildingBankToolboxIcon,
    BuildingPeopleIcon,
    DeleteIcon,
    DocumentAddIcon,
    GavelIcon,
    GavelProhibitedIcon,
    InfoIcon,
    RealEstateIcon,
    SearchIcon
} from '../../../../components/icons';
import { CommentIcon } from '../../../../components/icons/CommentIcon';
import { useBankruptcyStyles } from '../../styles';
import {
    BankruptcyCaseEventFilterType,
    BankruptcyCaseEventType
} from '../interface';
import { IListOption } from '../../../../app/interfaces/IListOption';
import { Tooltip } from '@fluentui/react-components';
import { useStore } from '../../../../app/stores/store';

interface IOwnProps {
    eventCategory: IListOption<BankruptcyCaseEventType>;
}

const SIZE = 32;
const SetIcon = (eventCategory: BankruptcyCaseEventType, fontSize: number = SIZE) => {

    const styles = useBankruptcyStyles();
    switch (eventCategory) {
        case BankruptcyCaseEventType.CaseRemoved:
            return (
                <BuildingBankToolboxIcon
                    className={styles.alert}
                    fontSize={fontSize}
                />
            );
        case BankruptcyCaseEventType.ChapterChanged:
            return (
                <BuildingBankToolboxIcon
                    className={styles.caseIcon}
                    fontSize={fontSize}
                />
            );
        case BankruptcyCaseEventType.ClaimantEvent:
            return (
                <BuildingPeopleIcon
                    className={styles.caseIcon}
                    fontSize={fontSize}
                />
            );
        case BankruptcyCaseEventType.Comment:
            return <CommentIcon className={styles.comment} fontSize={fontSize} />;
        case BankruptcyCaseEventType.DocumentCreated:
            return (
                <DocumentAddIcon className={styles.created} fontSize={fontSize} />
            );
        case BankruptcyCaseEventType.FileDelete:
            return <DeleteIcon className={styles.alert} fontSize={fontSize} />;
        case BankruptcyCaseEventType.FileEdit:
            return (
                <AttachTextIcon className={styles.caseIcon} fontSize={fontSize} />
            );
        case BankruptcyCaseEventType.FileUpload:
            return <AttachIcon className={styles.created} fontSize={fontSize} />;
        case BankruptcyCaseEventType.PropertyAdded:
            return (
                <RealEstateIcon className={styles.created} fontSize={fontSize} />
            );
        case BankruptcyCaseEventType.PropertyDeactivated:
            return (
                <RealEstateIcon className={styles.created} fontSize={fontSize} />
            );
        case BankruptcyCaseEventType.PropertyReactivated:
            return (
                <RealEstateIcon className={styles.created} fontSize={fontSize} />
            );
        case BankruptcyCaseEventType.PropertyRemoved:
            return <DeleteIcon className={styles.alert} fontSize={fontSize} />;
        case BankruptcyCaseEventType.StatusChanged:
            return (
                <BuildingBankToolboxIcon
                    className={styles.caseIcon}
                    fontSize={fontSize}
                />
            );
        case BankruptcyCaseEventType.SuitFlagRemoved:
            return (
                <GavelProhibitedIcon
                    className={styles.caseIcon}
                    fontSize={fontSize}
                />
            );
        case BankruptcyCaseEventType.SuitFlagged:
            return <GavelIcon className={styles.alert} fontSize={fontSize} />;
        case BankruptcyCaseEventType.SuitsSearched:
            return <SearchIcon className={styles.caseIcon} fontSize={fontSize} />;
        case BankruptcyCaseEventType.TractAdded:
            return (
                <RealEstateIcon className={styles.created} fontSize={fontSize} />
            );
        case BankruptcyCaseEventType.TractDeactivated:
            return <RealEstateIcon className={styles.alert} fontSize={fontSize} />;
        case BankruptcyCaseEventType.TractReactivated:
            return (
                <RealEstateIcon className={styles.created} fontSize={fontSize} />
            );
        case BankruptcyCaseEventType.TractRemoved:
            return <DeleteIcon className={styles.alert} fontSize={fontSize} />;
        default:
            return <InfoIcon className={styles.infoIcon} fontSize={fontSize} />;
    }
};

// Category Filter List
export const FILTER_EVENT_CATEGORY_LIST: IListOption<BankruptcyCaseEventFilterType>[] =
    [
        {
            label: 'Case Status',
            value: BankruptcyCaseEventFilterType.CaseStatus
        },
        { label: 'Claimants', value: BankruptcyCaseEventFilterType.Claimants },
        { label: 'Comments', value: BankruptcyCaseEventFilterType.Comments },
        { label: 'Documents', value: BankruptcyCaseEventFilterType.Documents },
        { label: 'Files', value: BankruptcyCaseEventFilterType.Files },
        {
            label: 'Linked Suits',
            value: BankruptcyCaseEventFilterType.LinkedSuits
        },
        {
            label: 'Tracts | Accounts',
            value: BankruptcyCaseEventFilterType.AccountsTracts
        }
    ];

const EventCategoryIcon = (props: IOwnProps) => {
    const { layoutStore } = useStore();
    return (
        <>
            <Tooltip relationship="label" content={props.eventCategory.label}>
                {SetIcon(props.eventCategory.value, layoutStore.fontSize === 'small' ? 24 : layoutStore.fontSize === 'medium' ? 28 : SIZE)}
            </Tooltip>
        </>
    );
};
export default EventCategoryIcon;
