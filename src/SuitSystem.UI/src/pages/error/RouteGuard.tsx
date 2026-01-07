import React from 'react';
import UnauthorizedError from './UnauthorizedError';
import { useParams } from 'react-router-dom';

interface RouteGuardProps {
    hasPermission: boolean;
    title?: string;
    message?: string;
    children: React.ReactNode;
}

const RouteGuard: React.FC<RouteGuardProps> = ({
    hasPermission,
    title,
    message,
    children
}) => {
    if (!hasPermission) {
        return <UnauthorizedError title={title} message={message} />;
    }

    return <>{children}</>;
};
export default RouteGuard;

// ✅ FIXED: Properly typed HOC that passes React props safely
export function withRouteGuard<P extends object>(
    WrappedComponent: React.ComponentType<P>,
    hasPermission = true,
    title?: string,
    message?: string
): React.FC<P> {
    const Guarded: React.FC<P> = (props) => {
        return (
            <RouteGuard
                hasPermission={hasPermission}
                title={title}
                message={message}
            >
                <WrappedComponent {...props} />
            </RouteGuard>
        );
    };

    Guarded.displayName = `withRouteGuard(${
        WrappedComponent.displayName || WrappedComponent.name || 'Component'
    })`;

    return Guarded;
}
