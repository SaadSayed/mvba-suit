export function getSkeletonSize(size: 'small' | 'medium' | 'large') {
    switch (size) {
        case 'small':
            return 8;
        case 'medium':
            return 12;
        case 'large':
            return 16;
        default:
            return 12;
    }
}