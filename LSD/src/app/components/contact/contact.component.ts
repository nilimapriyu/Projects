import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CompanyConfig } from '../../models/company.model';

@Component({
  selector: 'app-contact',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './contact.component.html',
  styleUrls: ['./contact.component.css']
})
export class ContactComponent {
  @Input() company!: CompanyConfig;
  @Output() formSubmitted = new EventEmitter<any>();

  formModel = {
    fullName: '',
    email: '',
    company: '',
    phone: '',
    projectScope: 'New Custom Application',
    budgetRange: '$25k - $50k',
    technologies: {
      dotnet: true,
      python: false,
      react: true,
      angular: true,
      azure: true
    },
    message: ''
  };

  isSubmitted: boolean = false;
  isSubmitting: boolean = false;

  submitForm(form: any): void {
    if (form.invalid) return;

    this.isSubmitting = true;
    setTimeout(() => {
      this.isSubmitting = false;
      this.isSubmitted = true;
      this.formSubmitted.emit(this.formModel);
    }, 1000);
  }

  reset(): void {
    this.isSubmitted = false;
    this.formModel.message = '';
    this.formModel.fullName = '';
    this.formModel.email = '';
    this.formModel.company = '';
    this.formModel.phone = '';
  }
}
