import * as React from 'react';
import {
    DrawerBody,
    DrawerHeader,
    DrawerHeaderTitle,
    OverlayDrawer,
    Button,
    makeStyles,
    tokens,
    Toolbar,
    ToolbarButton,
    Badge,
    ToolbarDivider,
    Tooltip,
} from '@fluentui/react-components';
import { Dismiss24Regular } from '@fluentui/react-icons';
import { CalendarIcon, CityIcon, FilterIcon, ResetIcon, SyncIcon } from '../../../../../components/icons';
import SearchForm, { ISearchFormData } from './SearchForm';
import Debug from 'debug';
import { useMailoutStore } from '../../../../../app/stores/mailoutStore';
import { IListOption } from '../../../../../app/interfaces/IListOption';
import { DocumentIcon } from '../../../../../components/icons/DocumentIcon';
import BadgesList from './SearchForm/BadgesList';
import { findListOption } from '../../../../../app/utilities/listOption/findListOption';
import { STATUS_TYPES } from '../../../../../app/constants/Mailouts/STATUS_TYPES';
import { matchStringArrToListOptionArr } from '../../../../../app/utilities/listOption/matchStringToListOption';
import { MONTH_LIST } from '../../../../../components/Form/MonthSelector';
import { observer } from 'mobx-react-lite';
import { getYearList } from './SearchForm/yearList';
const log = Debug('pages:mailouts:workOrders:list:filter');

export const useFilterStyles = makeStyles({
    content: {
        display: 'flex',
        alignItems: 'flex-start',
        columnGap: tokens.spacingHorizontalXS
    },
    filterBadges: {
        paddingTop: '6px',
        display: 'flex',
        columnGap: tokens.spacingHorizontalXS
    },
    syncIcon: {
        color: tokens.colorPaletteGreenBorderActive
    }
});

const Filter = () => {
    const { workOrderStore } =
    useMailoutStore();

    const [isOpen, setIsOpen] = React.useState(false);
    const [isSearchUpdated, setIsSearchUpdated] = React.useState(true);
    const { workOrderFilter } = workOrderStore;

    const yearList = getYearList();

    const [formDefaults, setFormDefaults] = React.useState<ISearchFormData>({
        Jurisdiction: workOrderStore.workOrderFilter.jurisdictions,
        LetterTemplate: workOrderStore.workOrderFilter.letterTemplates,
        Status: workOrderStore.workOrderFilter.status,
        Month: workOrderStore.workOrderFilter.months,
        Year: workOrderStore.workOrderFilter.years
    });

    const styles = useFilterStyles();
    log('Filter', workOrderFilter);
    log('Form Defaults', formDefaults);

    const onClickBottomButton = React.useCallback(() => {
        setIsOpen(true);
    }, []);

    const handleSubmit = async (data: ISearchFormData) => {
        setFormDefaults({
            Status: data.Status,
            Jurisdiction: data.Jurisdiction,
            LetterTemplate: data.LetterTemplate,
            Month: data.Month,
            Year: data.Year
        });
        setIsOpen(false);
        setIsSearchUpdated(true);
        workOrderStore.setSearchFilter(data);
    };

    const handleReset = async () => {
        const data = {
            Status: '',
            Jurisdiction: [],
            LetterTemplate: [],
            Month: [],
            Year: []
        };
        setFormDefaults(data);
        setIsSearchUpdated(true);
        workOrderStore.resetSearch();
    };

    const handleUpdateSearch = async () => {
        // use the formDefaults to update the search
        log('search updated');
        setIsSearchUpdated(true);
        workOrderStore.setSearchFilter(formDefaults);
    };

    const handleRemoveListOption = (
        option: IListOption,
        options: IListOption[],
        property: string
    ) => {
        const newOptions = options.filter((o) => o.value !== option.value);
        setFormDefaults({
            ...formDefaults,
            [property]: newOptions
        });
        setIsSearchUpdated(false);
    };

    const handleRemoveJurisdiction = (jurisdiction: IListOption) =>
        handleRemoveListOption(
            jurisdiction,
            formDefaults.Jurisdiction,
            'Jurisdiction'
        );
    const handleRemoveLetterTemplate = (letterTemplate: IListOption) =>
        handleRemoveListOption(
            letterTemplate,
            formDefaults.LetterTemplate,
            'LetterTemplate'
        );
    const handleRemoveMonth = (month: IListOption) =>
        handleRemoveListOption(month, formDefaults.Month, 'Month');
    const handleRemoveYear = (year: IListOption) =>
        handleRemoveListOption(year, formDefaults.Year, 'Year');

    return (
        <div>
            <OverlayDrawer
                position={'start'}
                size="large"
                open={isOpen}
                onOpenChange={(_, { open }) => setIsOpen(open)}
            >
                <DrawerHeader>
                    <DrawerHeaderTitle
                        action={
                            <Button
                                appearance="subtle"
                                aria-label="Close"
                                icon={<Dismiss24Regular />}
                                onClick={() => setIsOpen(false)}
                            />
                        }
                    >
                        Search Filter
                    </DrawerHeaderTitle>
                </DrawerHeader>

                <DrawerBody>
                    <SearchForm
                        handleSubmit={handleSubmit}
                        formDefaults={formDefaults}
                    />
                </DrawerBody>
            </OverlayDrawer>

            <Toolbar className={styles.content} size="small">
                <Tooltip content="Search Filter" relationship={'label'}>
                    <ToolbarButton
                        appearance="subtle"
                        data-testid="filter-button"
                        onClick={onClickBottomButton}
                        icon={<FilterIcon />}
                    ></ToolbarButton>
                </Tooltip>
                <Tooltip content="Reset Search" relationship={'label'}>
                    <ToolbarButton
                        appearance="subtle"
                        data-testid="reset-filter-button"
                        onClick={handleReset}
                        icon={<ResetIcon />}
                    ></ToolbarButton>
                </Tooltip>
                {!isSearchUpdated && (
                    <>
                        <Tooltip content="Update search" relationship={'label'}>
                            <ToolbarButton
                                appearance="subtle"
                                onClick={handleUpdateSearch}
                                icon={<SyncIcon className={styles.syncIcon} />}
                            />
                        </Tooltip>
                    </>
                )}
                <div className={styles.filterBadges}>
                    {formDefaults.Jurisdiction.length > 0 && (
                        <>
                            <ToolbarDivider />
                            <BadgesList
                                badges={formDefaults.Jurisdiction}
                                icon={<CityIcon />}
                                onRemove={handleRemoveJurisdiction}
                                color="informative"
                            />
                        </>
                    )}
                    {formDefaults.LetterTemplate.length > 0 && (
                        <>
                            <ToolbarDivider />
                            <BadgesList
                                badges={formDefaults.LetterTemplate}
                                onRemove={handleRemoveLetterTemplate}
                                icon={<DocumentIcon />}
                            />
                        </>
                    )}
                    {formDefaults.Status && (
                        <>
                            <ToolbarDivider />
                            <Badge
                                appearance="filled"
                                color={
                                    formDefaults.Status === 'Failed'
                                        ? 'danger'
                                        : 'success'
                                }
                            >
                                {findListOption(
                                    formDefaults.Status,
                                    STATUS_TYPES
                                )?.label ?? ''}
                            </Badge>
                        </>
                    )}
                    {formDefaults.Month.length > 0 && (
                        <>
                            <ToolbarDivider />
                            <BadgesList
                                badges={formDefaults.Month}
                                onRemove={handleRemoveMonth}
                                icon={<CalendarIcon />}
                            />
                        </>
                    )}

                    {formDefaults.Year.length > 0 && (
                        <>
                            <ToolbarDivider />
                            <BadgesList
                                badges={formDefaults.Year}
                                onRemove={handleRemoveYear}
                                icon={<CalendarIcon />}
                            />
                        </>
                    )}
                </div>
            </Toolbar>
        </div>
    );
};
export default observer(Filter);
