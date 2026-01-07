import { AlertType } from "./AlertType";

export interface ILastFetchStatus {
    alertType?: AlertType;
    lastFetchDate: Date;
}