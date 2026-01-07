// src/stores/confirmStore.ts
import { makeAutoObservable } from "mobx";
import { ConfirmDialogType } from "../../../components/Dialog/ConfirmDialog/Confirm";

export interface ConfirmOptions {
  type?: ConfirmDialogType;
  title: string;
  subtitle?: string;
  confirmText?: string;
  cancelText?: string;
  onConfirm?: () => void;
  onCancel?: () => void;
}

class ConfirmStore {
  isOpen = false;
  options: ConfirmOptions | null = null;

  constructor() {
    makeAutoObservable(this);
  }

  show(options: ConfirmOptions) {
    this.isOpen = true;
    this.options = options;
  }

  close() {
    this.isOpen = false;
    this.options = null;
  }

  confirm() {
    this.options?.onConfirm?.();
    this.close();
  }

  cancel() {
    this.options?.onCancel?.();
    this.close();
  }
}

const confirmStore = new ConfirmStore();
export default confirmStore;
