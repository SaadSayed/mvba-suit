import { observer } from 'mobx-react-lite';
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import {
    createTableColumn,
    TableCellLayout,
    TableColumnDefinition,
    TableRowId
} from '@fluentui/react-components';
import { IDocumentGenerationResult } from './interfaces';
import { DataGrid } from '../../../../components/DataGrid';
import DocumentGeneratorWrapper from './../Wrapper';
import StatusBadge from './StatusBadge';
import { DocumentIcon } from '../../../../components/icons/DocumentIcon';
import { getItemArr } from './getItemArr';
import React from 'react';
import { CommonActionButtons } from '../../controls/CommonActionButtons';
import BankruptcyTitle from '../../controls/BankruptcyTitle';

const Results = () => {
    const { documentGenerationStore } = useBankruptcyCaseStore();

    const columns: TableColumnDefinition<IDocumentGenerationResult>[] = [
        createTableColumn<IDocumentGenerationResult>({
            columnId: 'claimant',
            renderHeaderCell: () => 'Claimant',
            renderCell: (result) => {
                return (
                    <>
                        {' '}
                        <TableCellLayout
                            media={<DocumentIcon />}
                            appearance="primary"
                        >
                            {result.claimant.label}
                        </TableCellLayout>
                    </>
                );
            }
        }),
        createTableColumn<IDocumentGenerationResult>({
            columnId: 'documentType',
            renderHeaderCell: () => 'Document Type',
            renderCell: (result) => {
                return <>{result.documentType.label}</>;
            }
        }),
        createTableColumn<IDocumentGenerationResult>({
            columnId: 'result',
            renderHeaderCell: () => 'Result',
            renderCell: (result) => {
                return (
                    <>
                        <StatusBadge status={result.status.Type} />
                        {" "}{result.status.Text}
                    </>
                );
            }
        })
    ];

    const columnSizingOptions = {
        claimant: {
            idealWidth: 400
        },
        documentType: {
            idealWidth: 300
        },
        result: {
            idealWidth: 100
        }
    };

    return (<>
        <DocumentGeneratorWrapper>
            <DataGrid<IDocumentGenerationResult>
                columns={columns}
                items={documentGenerationStore.resultsList}
                columnSizingOptions={columnSizingOptions}
                loading={{ isLoading: documentGenerationStore.loading }}
                csv={{ getItemArray: getItemArr }}
                layout={{ autoResize: true }}
            />
        </DocumentGeneratorWrapper>
   </> );
};
export default Results;
