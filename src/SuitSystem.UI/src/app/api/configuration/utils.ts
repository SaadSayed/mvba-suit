import { storage } from '../../stores/storage/storage';

export function setLastGoodUrl(url: string) {
    // remove /UI/ from the url
    url = url.replace('/UI/', '/');
    // capture only the next sub-domain
    const subDomain = url.split('/')[1];

    if (subDomain === '/error' || subDomain === '/forbidden') {
        return;
    }
    storage.set('lastGoodUrl', `/${subDomain}`);
}

export function setBadAPIUrl(url: string | undefined) {
    if (!url) return;
    storage.set('badAPIUrl', url);
}

export function setLastErrorUrl(url: string) {
    // remove /UI/ from the url
    url = url.replace('/UI/', '/');
    storage.set('lastErrorUrl', url);
}
