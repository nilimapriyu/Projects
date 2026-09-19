import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'shortId',
  standalone: true
})
export class ShortIdPipe implements PipeTransform {
  transform(value: string | undefined | null, prefix: string = 'ID'): string {
    if (!value) return '-';
    const cleanId = value.replace(/-/g, '');
    return `#${prefix.toUpperCase()}-${cleanId.substring(0, 6).toUpperCase()}`;
  }
}
