import Debug from 'debug';
import sanitize from 'sanitize-filename';
const log = Debug('components:dataLayer:methods:download');
import * as _ from 'lodash';

// TODO: figure out a type safe way to do this.
// eslint-disable-next-line
export function download(response: any) {
    // Extract filename from header
    const filename = _.split(
        response.headers['content-disposition'],
        'filename='
    )[1];
    const fn = sanitize(filename);
    log('fileName: ', fn);

    // https://medium.com/@drevets/you-cant-prompt-a-file-download-with-the-content-disposition-header-using-axios-xhr-sorry-56577aa706d6
    const url = window.URL.createObjectURL(new Blob([response.data]));
    const link = document.createElement('a');
    link.href = url;
    log('url: ', url);
    link.download = fn;
    log('download: ', link);
    link.click();
}