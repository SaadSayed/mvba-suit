import { DefaultGridProps } from './types';
import { useState, useMemo } from 'react';
import { getFilteredList } from './Filter/ListSearch';
import DataGridWithColumnSort from './DataGridWithColumnSort';
import { useGridStyles, useGridToolbarStyles } from './styles';
import Pagination from './Pagination';
import CardView from './CardView';
import { useGridView } from './hooks/useGridView';
import GridFilter from './Filter/GridFilter';
import GridToolbar from './GridToolbar';

const DefaultGrid = <Type extends { id: string }>(
    props: DefaultGridProps<Type>
) => {
    const [searchTerm, setSearchTerm] = useState('');
    const { activeView, setActiveView } = useGridView(props.gridView);

    const styles = useGridStyles();
    const gridToolbarStyles = useGridToolbarStyles();
    const filteredItems = useMemo(() => {
        return getFilteredList<Type>(
            props.items,
            searchTerm,
            props.getItemArray
        );
    }, [props.items, searchTerm, props.getItemArray]);

    const currentView = props.gridView ?? activeView;
    const showCardView = props.cardViewOnly || currentView === 'cardView';

    return (
        <>
            <div
                className={
                    props.useLargeSearchBox
                        ? gridToolbarStyles.largeToolbarContainer
                        : gridToolbarStyles.toolbarContainer
                }
                style={{
                    display: props.hideFilter && props.hideToolbar ? 'none' : ''
                }}
            >
                <div style={{ display: props.hideFilter ? 'none' : '' }}>
                    <GridFilter
                        searchTerm={searchTerm}
                        setSearchTerm={setSearchTerm}
                        onAdvanceSearch={props.onAdvanceSearch}
                        defaultSearchTerm={props.defaultSearchTerm}
                        placeholder={'Search ...'}
                        useLargeSearchBox={props.useLargeSearchBox}
                        isLoading={props.isLoading}
                    />
                </div>
                <div style={{ display: props.hideToolbar ? 'none' : '' }}>
                    <GridToolbar
                        action={props.action}
                        secondaryAction={props.secondaryAction}
                        isLoading={props.isLoading}
                        items={filteredItems}
                        columns={props.columns}
                        csvHeaders={props.csvHeaders}
                        fileName={props.fileName}
                        getItemArray={props.getItemArray}
                        selections={props.selections}
                        onCSVDownload={props.onCSVDownload}
                        isCSVDownloading={props.isCSVDownloading}
                        showGridViewSelector={!!props.card}
                        uniqueGridView={props.gridView}
                        setGridView={
                            props.setGridView
                                ? props.setGridView
                                : setActiveView
                        }
                    />
                </div>
            </div>

            {props.onPageChange && props.pagination && (
                <div className={styles.paginationContainer}>
                    <Pagination
                        pagination={props.pagination}
                        onPageChange={props.onPageChange}
                        isLoading={props.isLoading}
                    />
                </div>
            )}
            <div
                className={gridToolbarStyles.gridContainer}
                style={props.autoResize ? {} : {}}
            >
                {props.card && showCardView ? (
                    <>
                        {' '}
                        <CardView<Type>
                            items={filteredItems}
                            selections={props.selections}
                            cardTemplate={props.card}
                            handleSelections={props.onSelect}
                            isLoading={props.isLoading}
                            autoResize={props.autoResize}
                        />
                    </>
                ) : (
                    <>
                        <DataGridWithColumnSort<Type>
                            items={filteredItems}
                            selections={props.selections}
                            columns={props.columns}
                            columnSizingOptions={props.columnSizingOptions}
                            selectionMode={props.selectionMode}
                            onSelect={props.onSelect}
                            isLoading={props.isLoading}
                            loaderHeight={props.loaderHeight}
                            loaderRows={props.loaderRows}
                            autoResize={props.autoResize}
                        />
                    </>
                )}
                <div
                    style={{
                        height: props.autoResize ? '0px' : '40vh'
                    }}
                />
            </div>
        </>
    );
};
export default DefaultGrid;
