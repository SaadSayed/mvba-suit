import { SearchTypes } from './interfaces';

export function convertSearchTypeToPlaceholder(searchType: SearchTypes): string {
    switch (searchType) {
        case SearchTypes.Suit:
            return 'Search Suits';
        case SearchTypes.Bankruptcy:
            return 'Search Bankruptcy';
        case SearchTypes.Sale:
            return 'Search Sales';
        case SearchTypes.Setting:
            return 'Search Settings';
        default:
            return 'Search';
    }
}