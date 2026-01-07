import { useEffect } from "react";
import { useBlocker } from "react-router";
import confirmStore from "../app/stores/layoutStore/confirmStore";

export function useConfirmNavigation(when: boolean) {
  // Ensure router context exists before calling
  try {
    const blocker = useBlocker(when);
    useEffect(() => {
      if (blocker.state === "blocked" && blocker.location) {
        confirmStore.show({
          type: "warning",
          title: "Unsaved Changes!",
          subtitle:
            "You have unsaved changes. Are you sure you want to leave this page?",
          confirmText: "Leave Page",
          cancelText: "Stay",
          onConfirm: () => blocker.proceed?.(),
          onCancel: () => blocker.reset?.(),
        });
      }
    }, [blocker.state, blocker.location]);
  } catch (err) {
    console.warn("useConfirmNavigation: router context not available yet", err);
  }
}
