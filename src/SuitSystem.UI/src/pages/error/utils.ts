export function getErrorTitle(type?: string) {
    switch (type) {
        case 'forbidden':
            return 'Forbidden';
        case 'not-found':
            return 'Not Found';
        default:
            return 'Error';
    }
}

export function getErrorMessage(type?: string) {
    switch (type) {
        case 'forbidden':
            return 'You do not have permission to access this page.';
        case 'not-found':
            return 'The page you requested cannot be found. Please check the URL and try again.';
        default:
            return 'An unexpected error occurred.';
    }
}