
export enum JurisdictionRoutePath {
    list = '/#/jurisdictions', 
    view = '/#/jurisdictions/:id',

    // TODO Only for Angular. 
    // '/#/jurisdiction/:id/edit',
    edit = '/#/jurisdiction/:id/edit',

}

export function createJurisdictionRoutePath(id: string, path: JurisdictionRoutePath): string {
    return path.replace(':id', id);
}