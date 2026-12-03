import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-services',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './services.component.html',
  styleUrls: ['./services.component.css']
})
export class ServicesComponent {
  @Input() services: any[] = [];
  @Output() serviceInquiry = new EventEmitter<any>();

  onInquire(service: any): void {
    this.serviceInquiry.emit(service);
  }
}
