/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

export interface Request {
    WorkOrderNumber: string;
    Dataload: string;
    BatchId: string | null;
    RunType: string;
    TaxType: string | null;
    TaxMin: string | null;
    TaxMax: string | null;
    AggregateTaxDueByOwner: boolean;
    ReportComments: string | null;
    FileFormat: string | null;
}
