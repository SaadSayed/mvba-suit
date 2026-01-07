// src/stores/dialogStore.ts
import { makeAutoObservable } from "mobx";

export type DialogKey = "navigation-confirm" | "delete-confirm" | string;

class DialogStore {
  dialogs = new Map<DialogKey, boolean>();

  constructor() {
    makeAutoObservable(this);
  }

  /** Returns whether the dialog is currently open */
  isOpen(key: DialogKey): boolean {
    return this.dialogs.get(key) === true;
  }

  /** Opens a specific dialog */
  open(key: DialogKey) {
    this.dialogs.set(key, true);
  }

  /** Closes a specific dialog */
  close(key: DialogKey) {
    this.dialogs.set(key, false);
  }

  /** Toggles a specific dialog */
  toggle(key: DialogKey) {
    this.dialogs.set(key, !this.isOpen(key));
  }

  /** Closes all dialogs */
  closeAll() {
    this.dialogs.forEach((_, k) => this.dialogs.set(k, false));
  }
}

const dialogStore = new DialogStore();
export default dialogStore;
