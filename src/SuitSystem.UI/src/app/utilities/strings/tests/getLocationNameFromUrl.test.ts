import { describe, it, expect } from 'vitest';
import { getLocationNameFromUrl } from '../getLocationNameFromUrl';

describe('Utilities:getLocationNameFromUrl', () => {
    it('should return the location name from a URL pathname', () => {
        const pathname = '/bankruptcy/116100985/participants';
        const locationName = getLocationNameFromUrl(pathname);
        expect(locationName).toBe('bankruptcy-participants');
    });
    it('should remove the (s) from the last pathname segment name if the last segment is an id', () => {
        const pathname = '/bankruptcy/116100985/participants/116101986';
        const locationName = getLocationNameFromUrl(pathname);
        expect(locationName).toBe('bankruptcy-participant');
    });
    it('should return all pathname segments if there is no id', () => {
        const pathname = '/mailouts/jurisdiction-defaults';
        const locationName = getLocationNameFromUrl(pathname);
        expect(locationName).toBe('mailouts-jurisdiction-defaults');
    });
    it('should return all pathname segments with ids with mixed letters', () => {
        const pathname = '/mailouts/jurisdiction-defaults/L001/letters';
        const locationName = getLocationNameFromUrl(pathname);
        expect(locationName).toBe('mailouts-jurisdiction-defaults-L001-letters');
    });
});
