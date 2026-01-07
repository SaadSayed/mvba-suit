import React, { lazy, Suspense } from "react";

interface LoadableOptions {
  fallback: React.ReactNode;
}

export function loadable(factory: Parameters<typeof lazy>[0], options: LoadableOptions) {
  const LazyComponent = lazy(factory);

  // Return a wrapped function that React Router can render correctly
  return function LoadableWrapper(props: any) {
    return (
      <Suspense fallback={options.fallback}>
        {/* forward route props so React Router can re-render */}
        <LazyComponent {...props} />
      </Suspense>
    );
  };
}
