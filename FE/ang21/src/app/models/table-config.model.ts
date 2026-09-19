export interface ColumnConfig {
  header: string;
  field: string;
  type?: 'text' | 'currency' | 'boolean' | 'date' | 'badge';
  badgeMapping?: { [key: string]: string };
}

export interface ActionConfig {
  label: string;
  name: string;
  class?: string;
  title?: string;
  showIf?: (item: any) => boolean;
}
