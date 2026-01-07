import { useEffect, useState } from 'react';
import { IWorkOrderEventTotal } from '../../interface';
import { useMailoutStore } from '../../../../../../app/stores/mailoutStore';
import { useParams } from 'react-router-dom';
import {
    createTableColumn,
    TableColumnDefinition
} from '@fluentui/react-components';
import { observer } from 'mobx-react-lite';
import Debug from 'debug';
import { formatAsCurrency } from '../../../../../../app/utilities/text/formatAsCurrency';
import Totals from './Totals';
import { format } from 'date-fns';
import NumberCell from '../../../../../../components/DataGrid/Components/NumberCell';
import MoneyCell from '../../../../../../components/DataGrid/Components/MoneyCell';
import RightAlign from '../../../../../../components/DataGrid/Components/RightAlign';
import { getItemArray } from './getItemArray';
import { DataGrid } from '../../../../../../components/DataGrid';

const log = Debug('Mailouts:WorkOrders:RunHistory:SubjurisdictionTaxTable');

export interface IWorkOrderEventTotals {
    runType: string;
    transactionDate: string;
    dataLoad: string;
    envelopes: string;
    letters: string;
    accounts: string;
    totalBaseTax: string;
    totalCalculatedTax: string;
}

const Table = () => {
    const [eventTotals, setEventTotals] = useState<
        IWorkOrderEventTotal[] | undefined
    >(undefined);
    const [runType, setRunType] = useState<string>('');

    const [totals, setTotals] = useState<IWorkOrderEventTotals>({
        runType: '',
        transactionDate: '',
        dataLoad: '',
        envelopes: '',
        letters: '',
        accounts: '',
        totalBaseTax: '',
        totalCalculatedTax: ''
    });

    const { workOrderStore, commonStore } = useMailoutStore();

    // id is the work order id.
    const { workOrderEventId, id } = useParams<{
        workOrderEventId: string;
        id: string;
    }>();

    const getEventTotals = async () => {
        if (workOrderEventId) {
            const workOrderEvent =
                await workOrderStore.getWorkOrderEvent(workOrderEventId);
            log('workOrderEvent: ', workOrderEvent);
            if (!workOrderEvent) return;
            const subjurisdictionList = await commonStore.getSubjursdictionList(
                workOrderEvent?.jurisdictionCode
            );
            const updatedWorkOrderEvent = workOrderEvent?.eventTotals.map(
                (event) => {
                    const subjurisdiction = subjurisdictionList.find(
                        (sub) => sub.Id === event.subjurisdictionKey
                    );
                    return {
                        ...event,
                        subjurisdictionKey: subjurisdiction
                            ? `${subjurisdiction.SubjurisdictionCode}: ${subjurisdiction.DisplayName}`
                            : event.subjurisdictionKey
                    };
                }
            );

            setEventTotals(updatedWorkOrderEvent ?? []);
            setRunType(workOrderEvent?.runType ?? '');
            const totals = {
                transactionDate: workOrderEvent?.transactionDate
                    ? format(
                          workOrderEvent?.transactionDate,
                          'dd/MM/yyyy h:mm aa'
                      )
                    : '',
                runType: workOrderEvent?.runType ?? '',
                dataLoad: workOrderEvent?.dataloadEventName ?? '',
                envelopes: workOrderEvent?.envelopeCount ?? '',
                letters: workOrderEvent?.letterCount ?? '',
                accounts: workOrderEvent?.propertyCount ?? '',
                totalBaseTax: formatAsCurrency(
                    workOrderEvent?.totalBaseTax ?? ''
                ),
                totalCalculatedTax: formatAsCurrency(
                    workOrderEvent?.totalCalculatedTax ?? ''
                )
            };
            setTotals(totals);
        }
    };

    useEffect(() => {
        log('workOrderEventId: ', workOrderEventId);
        getEventTotals();
    }, [workOrderEventId]);

    const columns: TableColumnDefinition<IWorkOrderEventTotal>[] = [
        createTableColumn<IWorkOrderEventTotal>({
            columnId: 'Subjurisdiction',
            compare: (a, b) => {
                return a.subjurisdictionKey.localeCompare(b.subjurisdictionKey);
            },
            renderHeaderCell: () => {
                return 'Subjurisdiction';
            },
            renderCell: (item) => {
                return item.subjurisdictionKey;
            }
        }),
        createTableColumn<IWorkOrderEventTotal>({
            columnId: 'EnvelopeCount',
            compare: (a, b) => {
                return a.envelopeCount.localeCompare(b.envelopeCount);
            },
            renderHeaderCell: () => {
                return <RightAlign> Envelopes</RightAlign>;
            },
            renderCell: (item) => {
                return <NumberCell value={item.envelopeCount} />;
            }
        }),
        createTableColumn<IWorkOrderEventTotal>({
            columnId: 'LetterCount',
            compare: (a, b) => {
                return a.letterCount.localeCompare(b.letterCount);
            },
            renderHeaderCell: () => {
                return <RightAlign>Letters</RightAlign>;
            },
            renderCell: (item) => {
                return <NumberCell value={item.letterCount} />;
            }
        }),
        createTableColumn<IWorkOrderEventTotal>({
            columnId: 'PropertyCount',
            compare: (a, b) => {
                return a.propertyCount.localeCompare(b.propertyCount);
            },
            renderHeaderCell: () => {
                return <RightAlign>Accounts</RightAlign>;
            },
            renderCell: (item) => {
                return <NumberCell value={item.propertyCount} />;
            }
        }),
        createTableColumn<IWorkOrderEventTotal>({
            columnId: 'BaseTax',
            compare: (a, b) => {
                return a.totalBaseTax.localeCompare(b.totalBaseTax);
            },
            renderHeaderCell: () => {
                return <RightAlign>Total Base Tax</RightAlign>;
            },
            renderCell: (item) => {
                return <MoneyCell value={item.totalBaseTax} />;
            }
        }),
        createTableColumn<IWorkOrderEventTotal>({
            columnId: 'TotalTaxDue',
            compare: (a, b) => {
                return a.totalCalculatedTax.localeCompare(b.totalCalculatedTax);
            },
            renderHeaderCell: () => {
                return <RightAlign>Total Tax, P&I</RightAlign>;
            },
            renderCell: (item) => {
                return <MoneyCell value={item.totalCalculatedTax} />;
            }
        }),
        createTableColumn<IWorkOrderEventTotal>({
            columnId: 'spacer',
            renderHeaderCell: () => {
                return '';
            },
            renderCell: (item) => {
                return <></>;
            }
        })
    ];

    const columnSizingOptions = {
        Subjurisdiction: {
            minWidth: 200,
            idealWidth: 300,
            maxWidth: 400
        },
        EnvelopeCount: {
            idealWidth: 80
        },
        LetterCount: {
            idealWidth: 80
        },
        PropertyCount: {
            idealWidth: 80
        },
        BaseTax: {
            idealWidth: 150
        },
        TotalTaxDue: {
            idealWidth: 150
        }
    };
    return (
        <>
            <Totals totals={totals} />
            <DataGrid<IWorkOrderEventTotal>
                items={eventTotals ?? []}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
                csv={{ getItemArray: getItemArray }}
                layout={{ autoResize: true }}
            />
        </>
    );
};
export default observer(Table);
