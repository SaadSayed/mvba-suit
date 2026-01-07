export function lazyLoadText(isLoading: boolean, text: string | undefined): string {
    if (isLoading) {
        return '...';
    } else {
        return text ?? '';
    }
}

export function lazyLoadDate(isLoading: boolean, Date: Date | undefined | null): string | Date  {
    if (isLoading) {
        return '...';
    } else {
        return Date ?? '';
    }
}