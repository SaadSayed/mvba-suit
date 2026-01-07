import React, { CSSProperties } from 'react';
import SearchBox from './SearchBox';
import { getItemArr } from '../../../app/utilities/getItemArr';

interface IOwnProps {
    label: string;
    searchTerm: string;
    setSearchTerm: (searchTerm: string) => void;
    float?: Exclude<CSSProperties["float"], undefined>;
    id?: string;
}

export function getFilteredList<Type extends {}>(
    items: Type[],
    searchTerm: string,
    getItemArray?: (item: Type) => string[],
   
): Type[] {
    if (searchTerm.length > 0) {
        const subStrings = searchTerm.toLowerCase().split(' ');
        return items.filter((item: Type) => {
            // The full item string include every substrings.
            const itemArr = getItemArray ? getItemArray(item) : getItemArr<Type>(item);
            const fullItemString = createFullStringSearch(itemArr);
            return subStrings.every((v) => fullItemString.includes(v));
        });
    } else {
        return items;
    }
}

/**
 * Create a single string of search terms from an array of strings.
 * @param s Use this utility to crate a full string of search terms from string[].
 * @returns A single string of search terms.
 */
export function createFullStringSearch(s: string[]) {
    return `${s.join('')}`.toLowerCase();
}

const ListSearch = ({ searchTerm, setSearchTerm, label, float, id }: IOwnProps) => {
    const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        const search = e.target.value;
        setSearchTerm(search);
    };

    return (
        <SearchBox
            placeholder={label}
            searchTerm={searchTerm}
            setSearchTerm={handleChange}
            float={float}
            id={id}
        />
    );
};
export default ListSearch;