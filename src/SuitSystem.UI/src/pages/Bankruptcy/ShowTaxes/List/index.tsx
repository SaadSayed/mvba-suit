import { useEffect, useState } from 'react';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { ICaseTax, TaxRecordState } from '../interfaces';
import { useParams } from 'react-router-dom';
import TractList from './TractList';
import {
    Badge,
    Button,
    makeStaticStyles,
    makeStyles,
    Spinner,
    TableRowId,
    Toolbar,
    ToolbarButton,
    ToolbarDivider
} from '@fluentui/react-components';
import { CheckmarkSquareIcon } from '../../../../components/icons/CheckmarkSquareIcon';
import { SquareIcon } from '../../../../components/icons/SquareIcon';
import StatusBadge from './StatusBadge';
import { buttonContainerStyles } from '../../../../components/Form/buttons/ButtonContainer';
import { SaveIcon } from '../../../../components/icons';
import { sleep } from '../../../../app/utilities/test_utilities/sleep';

const useStyles = makeStyles({
    badge: {
        marginRight: '8px'
    }
});

const ShowTaxes = () => {
    const { caseDetailsStore } = useBankruptcyCaseStore();
    const [selections, setSelections] = useState<TableRowId[]>([]);
    const [hideAccountsWithoutRecords, setHideAccountsWithoutRecords] =
        useState<boolean>(false);
    const { id } = useParams<{ id: string }>();
    const [caseTaxRecords, setCaseTaxRecords] = useState<ICaseTax | undefined>(
        undefined
    );
    const styles = useStyles();
    const buttonStyles = buttonContainerStyles();

    const allIds = caseTaxRecords
        ? caseTaxRecords.tracts.flatMap((tract) =>
              (tract.propertyAccounts || []).flatMap((pa) =>
                  (pa.taxRecord || []).map((tr) => tr.id)
              )
          )
        : [];

    const uniqueIds = Array.from(new Set(allIds));

    useEffect(() => {
        const fetchData = async () => {
            setCaseTaxRecords(undefined);
            if (id) {
                const data = await caseDetailsStore.showTaxes();
                setCaseTaxRecords(data);
            }
        };
        fetchData();
    }, [id]);

    const toggleSelectAll = () => {
        if (selections.length === uniqueIds.length) {
            setSelections([]);
            return;
        } else {
            setSelections(uniqueIds);
            return;
        }
    };

    const updateCaseTaxRecords = async  () => {
        const updatedTaxes = await caseDetailsStore.updateTaxes(selections as string[]);
        if (!updatedTaxes) return;
        setCaseTaxRecords(updatedTaxes);
        setSelections([]);
    }

    return (
        <div>
            <Toolbar>
                <ToolbarButton
                    onClick={toggleSelectAll}
                    icon={
                        uniqueIds.length === selections.length ? (
                            <CheckmarkSquareIcon />
                        ) : (
                            <SquareIcon />
                        )
                    }
                    disabled={uniqueIds.length === 0}
                >
                    Select all tax records ({selections.length}/
                    {uniqueIds.length})
                </ToolbarButton>
                <ToolbarButton
                    onClick={() =>
                        setHideAccountsWithoutRecords(
                            !hideAccountsWithoutRecords
                        )
                    }
                    icon={
                        hideAccountsWithoutRecords ? (
                            <CheckmarkSquareIcon />
                        ) : (
                            <SquareIcon />
                        )
                    }
                >
                    Hide accounts without records
                </ToolbarButton>
                <ToolbarDivider />
                <StatusBadge
                    taxRecordState={TaxRecordState.Changed}
                    className={styles.badge}
                />
                <StatusBadge
                    taxRecordState={TaxRecordState.Added}
                    className={styles.badge}
                />
                <StatusBadge
                    taxRecordState={TaxRecordState.Removed}
                    className={styles.badge}
                />
            </Toolbar>
            <br />
            <TractList
                tracts={caseTaxRecords?.tracts || []}
                selections={selections}
                setSelections={setSelections}
                hideAccountsWithoutRecords={hideAccountsWithoutRecords}
            />
            <div
                style={{
                    height: '80vh'
                }}
            />
            <div
                className={`${buttonStyles.modalWrapper} ${buttonStyles.fixedBottom} ${
                    selections.length > 0
                        ? buttonStyles.unsavedChanges
                        : buttonStyles.savedChanges
                }`}>
                <Button
                    icon={caseDetailsStore.isUpdatingTaxes ? <Spinner size="extra-tiny" />: <SaveIcon />}
                    disabled={selections.length === 0 || caseDetailsStore.isUpdatingTaxes}
                    appearance='primary'
                    onClick={updateCaseTaxRecords}
                >
                    Save
                </Button>
            </div>
        </div>
    );
};
export default ShowTaxes;
