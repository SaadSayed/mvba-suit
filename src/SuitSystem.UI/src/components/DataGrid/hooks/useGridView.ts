import { useCallback, useEffect, useState } from 'react';
import { IUserGridView } from '../../../app/stores/interfaces';
import { userGridViewStorage } from '../../../app/stores/storage/storage';

/**
 * useGridView
 * - Unifies grid view selection with storage persistence.
 * - Controlled when `propGridView` is provided; otherwise uncontrolled and persisted to storage.
 */
export const useGridView = (propGridView?: IUserGridView) => {
  const initial = propGridView ?? userGridViewStorage.get();
  const [view, setView] = useState<IUserGridView>(initial);

  // Keep local state in sync with controlled prop
  useEffect(() => {
    if (propGridView !== undefined) {
      setView(propGridView);
    }
  }, [propGridView]);

  const setActiveView = useCallback((next: IUserGridView) => {
    setView(next);
    // Persist only in uncontrolled mode
    if (propGridView === undefined) {
      try {
        userGridViewStorage.set(next);
        window.dispatchEvent(new Event('gridView'));
      } catch {
        // no-op: storage might be unavailable in some environments/tests
      }
    }
  }, [propGridView]);

  return { activeView: view, setActiveView };
};

export type UseGridViewReturn = ReturnType<typeof useGridView>;
