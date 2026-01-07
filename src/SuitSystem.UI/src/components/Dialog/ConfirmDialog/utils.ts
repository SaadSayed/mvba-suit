// src/utils/confirms.ts
import confirmStore from "../../../app/stores/layoutStore/confirmStore";
import { IDialogProps } from "./Confirm";

export const confirmDelete = (props: Partial<IDialogProps>) => {
  const {
    title = "Delete Item?",
    subtitle = "This action cannot be undone. Are you sure you want to delete this item?",
    confirmText = "Delete",
    cancelText = "Cancel",
    type = "danger",
    onConfirm,
    onCancel,
  } = props;

  confirmStore.show({
    type,
    title,
    subtitle,
    confirmText,
    cancelText,
    onConfirm,
    onCancel,
  });
};

export const useConfirm = (props: Partial<IDialogProps>) => {
    const {
      title = "Confirm",
      subtitle = "Are you sure you want to continue?",
      confirmText = "OK",
      cancelText = "Cancel",
      type = "info",
      onConfirm,
      onCancel,
    } = props;

    confirmStore.show({
      type,
      title,
      subtitle,
      confirmText,
      cancelText,
      onConfirm,
      onCancel,
    });
};



export const confirmUnsaved = (proceed: () => void, cancel: () => void) =>
  confirmStore.show({
    type: "warning",
    title: "Unsaved Changes!",
    subtitle: "Are you sure you want to leave this page?",
    confirmText: "Leave",
    cancelText: "Stay",
    onConfirm: proceed,
    onCancel: cancel,
  });
