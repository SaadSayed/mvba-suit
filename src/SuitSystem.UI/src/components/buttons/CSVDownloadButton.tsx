import {
    TableColumnDefinition,
    TableRowId,
    ToolbarButton,
    Tooltip,
    Spinner,
    makeStyles,
    tokens
} from '@fluentui/react-components';
import { useEffect, useState } from 'react';
import { CSVLink } from 'react-csv';
import { DocumentArrowDownIcon } from '../icons';
import { sleep } from '../../app/utilities/test_utilities/sleep';

import { getColumnListArray } from '../DataGrid/utilities/getColumnListArray';
import { camelCaseToWords } from '../../app/utilities/text/camelCaseToWords';
import { useLocation } from "react-router-dom";
import { getLocationNameFromUrl } from '../../app/utilities/strings/getLocationNameFromUrl';
import { formatDate } from '../../app/utilities/date/formatDate';

interface Props<T> {
    items?: T[];
    columns: TableColumnDefinition<T>[];

    /**
     * In Multiselect mode, this prop is used to pass the selected rows.
     * It is an array of row IDs that are selected.
     * If this prop is not provided, the component will download all items.
     */
    selections?: TableRowId[];

    /**
     * This optional prop is used to customize the filename for the downloaded CSV file.
     * NOTE: The date will be appended to the filename in the format 'yyyy-MM-dd-HH-mm-ss'.
     */
    fileName?: string;
    /**
     * This optional prop is used to format the data for CSV download.
     */
    getItemArray?: (item: T) => string[];
    csvHeaders?: string[]; // <-- Optional headers for CSV download

    /**
     * CSV Download component can take an external callback function
     * and a external downloing state flag.
     */
    onDownload?: (ids: string[]) => void; // <-- Optional callback for download action
    // Preferred prop name for external downloading state
    isCSVDownloading?: boolean;
}

const useStyles = makeStyles({
    icon: {
        color: tokens.colorPaletteLightGreenBorder2,
        ':hover': {
            color: tokens.colorPaletteLightGreenBorder2
        }
    }
});

const CSVDownloadButton = <T extends { id: string }>({
    items = [],
    getItemArray,
    columns,
    csvHeaders,
    selections,
    fileName,
    onDownload,
    isCSVDownloading
}: Props<T>) => {
    const [isDownloading, setIsDownloading] = useState<boolean>(false);
    const [data, setData] = useState<string[][]>([]);
    const location = useLocation();
    const downloadFileName = fileName ? fileName : getLocationNameFromUrl(location.pathname);
    const styles = useStyles();
    useEffect(() => {
        const filterData = () => {
            setData([]);
            const filteredData = [];
            for (let i = 0; i < items.length; i++) {
                if (
                    getItemArray &&
                    selections &&
                    selections.includes(items[i].id)
                ) {
                    filteredData.push(getItemArray(items[i]));
                } else if (getItemArray && (!selections || selections.length === 0)) {
                    filteredData.push(getItemArray(items[i]));
                } else if (!selections || selections.length === 0) {
                    filteredData.push(Object.values(items[i]));
                }
            }
            if (items.length > 0 && !csvHeaders) {
                const headerRow = getColumnListArray(columns);
                for (const header in headerRow) {
                    headerRow[header] = camelCaseToWords(headerRow[header]);
                }
                filteredData.unshift(headerRow);
            } else if (csvHeaders) {
                filteredData.unshift(csvHeaders);
            }
            setData(filteredData);
        };
        filterData();
    }, [items, selections]);

    const handleDownload = async () => {
        setIsDownloading(true);
        await sleep(1000);
        setIsDownloading(false);
    };

    if (!items || items.length === 0) {
        return <></>;
    }

    /**
     * External download callback function.
     * If provided, it will be used instead of the internal download logic.
     */
    if (onDownload) {
        const externalDownloading = isCSVDownloading === true;
        return (
            <>
                <Tooltip content={'Download CSV'} relationship="label">
                    <ToolbarButton
                            data-testid="csv-download-button"
                        onClick={() => onDownload(selections as string[])}
                        icon={
                            externalDownloading ? (
                                <Spinner size="extra-tiny" />
                            ) : (
                                <DocumentArrowDownIcon
                                    className={
                                        selections && selections?.length === 0
                                            ? ''
                                            : styles.icon
                                    }
                                />
                            )
                        }
                    />
                </Tooltip>
            </>
        );
    }
    const date = formatDate(new Date(), 'yyyy-MM-dd-HH-mm-ss');

    return (
        <>
            <CSVLink data={data}
                filename={`${downloadFileName}-${date}.csv`}
             
            >
                <Tooltip content={'Download CSV'} relationship="label">
                    <ToolbarButton
                            data-testid="csv-download-button"
                        onClick={handleDownload}
                        icon={
                            isDownloading ? (
                                <Spinner size="extra-tiny" />
                            ) : (
                                <DocumentArrowDownIcon
                                    className={
                                        selections && selections?.length === 0
                                            ? ''
                                            : styles.icon
                                    }
                                />
                            )
                        }
                    />
                </Tooltip>
            </CSVLink>
        </>
    );
};
export default CSVDownloadButton;
