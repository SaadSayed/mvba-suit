export function mustMustNotMayToString(api: string | null): string {
    const s = api ? api.toLowerCase() : '';
    switch (s) {
        case 'must':
            return 'must';
        case 'mustnot':
            return 'must not';
        case 'may':
            return 'may';
        default: {
            return '';
        }
    }
}
