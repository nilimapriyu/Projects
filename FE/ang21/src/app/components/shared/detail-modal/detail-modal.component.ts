import { Component, EventEmitter, Input, Output, OnInit, OnChanges, SimpleChanges, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

export interface ModalField {
  label: string;
  key: string;
  type?: 'text' | 'number' | 'email' | 'select' | 'textarea' | 'checkbox';
  options?: string[];
  required?: boolean;
  editable?: boolean; // New property to indicate if the field is editable
}

@Component({
  selector: 'app-detail-modal',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './detail-modal.component.html',
  styleUrls: ['./detail-modal.component.scss']
})
export class DetailModalComponent implements OnInit, OnChanges {
  private fb = inject(FormBuilder);

  @Input() public isOpen = false;
  @Input() public title = 'Details';
  @Input() public data: any = null;
  @Input() public fields: ModalField[] = [];
  @Input() public isEditable = false;

  @Output() public close = new EventEmitter<void>();
  @Output() public save = new EventEmitter<any>();

  public editForm!: FormGroup;

  ngOnInit(): void {
    this.initForm();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['data'] && this.editForm) {
      this.populateForm();
    }
  }

  private initForm(): void {
    const group: any = {};
    this.fields.forEach(field => {
      const validators = field.required ? [Validators.required] : [];
      group[field.key] = [this.data ? this.data[field.key] : '', validators];
    });
    this.editForm = this.fb.group(group);
  }

  private populateForm(): void {
    if (this.data) {
      const values: any = {};
      this.fields.forEach(field => {
        values[field.key] = this.data[field.key] ?? '';
      });
      this.editForm.patchValue(values);
    } else {
      this.editForm.reset();
    }
  }

  public onClose(): void {
    this.close.emit();
  }

  public onSubmit(): void {
    if (this.editForm.valid) {
      this.save.emit(this.editForm.value);
    }
  }
}
