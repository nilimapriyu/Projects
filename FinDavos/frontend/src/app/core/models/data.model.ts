export interface DatasetColumnDto {
  columnName: string;
  dataType: string;
  ordinalPosition: number;
  isNullable: boolean;
}

export interface DatasetDto {
  id: string;
  name: string;
  sourceType: number;
  rowCount: number;
  ownerSubjectId: string;
  isShared: boolean;
  columns: DatasetColumnDto[];
  createdAt: string;
}

export interface DatasetPreviewDto {
  datasetId: string;
  name: string;
  columns: DatasetColumnDto[];
  rows: Record<string, unknown>[];
  totalRows: number;
}
