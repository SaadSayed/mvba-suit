import React from 'react';
import AdvSearch from '../AdvSearch';
import ListSearch from './ListSearch';

interface GridFilterProps {
  searchTerm: string;
  setSearchTerm: (term: string) => void;
  onAdvanceSearch?: (search: string) => void;
  defaultSearchTerm?: string;
  placeholder?: string;
  useLargeSearchBox?: boolean;
  isLoading?: boolean;
}

const GridFilterComponent = ({
  searchTerm,
  setSearchTerm,
  onAdvanceSearch,
  defaultSearchTerm,
  placeholder = 'Search ...',
  useLargeSearchBox,
  isLoading,
}: GridFilterProps) => {
  if (onAdvanceSearch) {
    return (
      <AdvSearch
        onClick={onAdvanceSearch}
        defaultSearchTerm={defaultSearchTerm}
        placeholder={placeholder}
        useLargeSearchBox={useLargeSearchBox}
        isLoading={isLoading}
      />
    );
  }

  return (
    <ListSearch
      searchTerm={searchTerm}
      setSearchTerm={setSearchTerm}
      label={placeholder}
    />
  );
};

GridFilterComponent.displayName = 'GridFilter';
const GridFilter = React.memo(GridFilterComponent);
export default GridFilter;
