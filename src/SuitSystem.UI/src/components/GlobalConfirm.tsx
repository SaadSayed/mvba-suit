// src/components/GlobalConfirm.tsx
import { observer } from "mobx-react-lite";

import { Confirm } from "./Dialog/ConfirmDialog/Confirm";
import confirmStore from "../app/stores/layoutStore/confirmStore";

const GlobalConfirm = observer(() => {
  const opts = confirmStore.options;
  if (!confirmStore.isOpen || !opts) return null;

  return (
    <Confirm
      open={confirmStore.isOpen}
      title={opts.title}
      subtitle={opts.subtitle ?? ''}
      confirmText={opts.confirmText ?? "OK"}
      cancelText={opts.cancelText ?? "Cancel"}
      onConfirm={() => confirmStore.confirm()}
      onCancel={() => confirmStore.cancel()}
      type={opts.type ?? "info"}
    />
  );
});

export default GlobalConfirm;
