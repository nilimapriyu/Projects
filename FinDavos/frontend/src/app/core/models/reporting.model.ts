export interface FolderDto {
  id: string;
  name: string;
  parentFolderId?: string;
  ownerSubjectId: string;
  reportCount: number;
  createdAt: string;
}

export interface ReportDto {
  id: string;
  title: string;
  description?: string;
  folderId: string;
  ownerSubjectId: string;
  createdAt: string;
  updatedAt?: string;
}

export interface RecentExecutionDto {
  reportId: string;
  reportTitle: string;
  executedBySubjectId: string;
  status: string;
  exportFormat?: string;
  durationMs: number;
  executedAt: string;
}

export interface DashboardMetricsDto {
  totalReports: number;
  totalFolders: number;
  recentExecutionsCount: number;
  recentExecutions: RecentExecutionDto[];
}

export interface ReportWidgetConfig {
  id: string;
  type: 'table' | 'bar' | 'line' | 'pie' | 'kpi';
  title: string;
  labelColumn?: string;
  valueColumn?: string;
}

export interface ReportConfigurationDto {
  id: string;
  reportId: string;
  version: number;
  layoutJson: string;
  datasetId?: string;
  isActive: boolean;
  createdAt: string;
}

export interface ReportPreviewDto {
  reportId: string;
  title: string;
  layoutJson: string;
  datasetId?: string;
  columns: string[];
  rows: Record<string, unknown>[];
  generatedAt: string;
}
