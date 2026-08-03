import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { Subscription, combineLatest } from 'rxjs';
import { TaskService } from '../../services/task.service';
import { Task } from '../../models/task.model';

@Component({
  selector: 'app-dashboard-layout',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive, ReactiveFormsModule, FormsModule],
  templateUrl: './dashboard-layout.component.html',
  styleUrl: './dashboard-layout.component.scss'
})
export class DashboardLayoutComponent implements OnInit, OnDestroy {
  // Stats
  public totalTasks = 0;
  public pendingTasks = 0;
  public reviewTasks = 0;
  public completedTasks = 0;

  // Filter bindings
  public searchVal = '';
  public catVal = '';
  public priVal = '';

  // Theme control state
  public isDarkMode = true;

  // Modals state
  public isModalOpen = false;
  public isEditMode = false;
  public isSaving = false;
  public selectedTaskId: string | null = null;
  public taskForm!: FormGroup;

  // Notification Banner
  public alert: { message: string; type: 'success' | 'danger' | 'info' } | null = null;

  // User info loaded from API
  public userName = '';
  public userRole = '';

  private subs = new Subscription();

  constructor(
    private taskService: TaskService,
    private fb: FormBuilder
  ) {
    this.initForm();
  }
  ngOnInit(): void {
    // Load initial data concurrently using combineLatest
    this.subs.add(
      combineLatest([
        this.taskService.getTasks(),
        this.taskService.getUserProfile()
      ]).subscribe({
        next: ([tasks, profile]) => {
          console.log('Successfully loaded all initial API data using combineLatest');
          this.userName = profile.name;
          this.userRole = profile.role;
        },
        error: (err) => {
          console.error('Error fetching initial API data', err);
          this.showAlert('Failed to load initial workspace data', 'danger');
        }
      })
    );

    // Read saved theme from LocalStorage on load
    const savedTheme = localStorage.getItem('solar_flow_theme');
    if (savedTheme === 'light') {
      this.isDarkMode = false;
      document.body.classList.add('light-theme');
    } else {
      this.isDarkMode = true;
      document.body.classList.remove('light-theme');
    }

    // Subscribe to tasks to update counts
    this.subs.add(
      this.taskService.tasks$.subscribe(tasks => {
        this.totalTasks = tasks.length;
        this.pendingTasks = tasks.filter(t => t.status === 'todo' || t.status === 'in-progress').length;
        this.reviewTasks = tasks.filter(t => t.status === 'review').length;
        this.completedTasks = tasks.filter(t => t.status === 'done').length;
      })
    );

    // Subscribe to global modal triggers
    this.subs.add(
      this.taskService.createModalTrigger$.subscribe(() => {
        this.openCreateModal();
      })
    );

    this.subs.add(
      this.taskService.editModalTrigger$.subscribe(task => {
        this.openEditModal(task);
      })
    );

    // Keep filter values in sync if changed elsewhere
    this.subs.add(this.taskService.search$.subscribe(v => this.searchVal = v));
    this.subs.add(this.taskService.category$.subscribe(v => this.catVal = v));
    this.subs.add(this.taskService.priority$.subscribe(v => this.priVal = v));
  }

  ngOnDestroy(): void {
    this.subs.unsubscribe();
  }

  private initForm(): void {
    this.taskForm = this.fb.group({
      title: ['', [Validators.required, Validators.minLength(3)]],
      description: [''],
      status: ['todo', Validators.required],
      priority: ['medium', Validators.required],
      category: ['work', Validators.required],
      dueDate: ['', Validators.required]
    });
  }

  // Toggle Theme Action
  public toggleTheme(): void {
    this.isDarkMode = !this.isDarkMode;
    if (this.isDarkMode) {
      document.body.classList.remove('light-theme');
      localStorage.setItem('solar_flow_theme', 'dark');
      this.showAlert('Dark theme activated', 'info');
    } else {
      document.body.classList.add('light-theme');
      localStorage.setItem('solar_flow_theme', 'light');
      this.showAlert('Light theme activated', 'info');
    }
  }

  // Filter actions
  public onSearch(): void {
    this.taskService.setSearch(this.searchVal);
  }

  public onCategoryChange(): void {
    this.taskService.setCategory(this.catVal);
  }

  public onPriorityChange(): void {
    this.taskService.setPriority(this.priVal);
  }

  public clearFilters(): void {
    this.taskService.resetFilters();
    this.showAlert('Filters reset successfully', 'info');
  }

  // Modal actions
  public openCreateModal(): void {
    this.isEditMode = false;
    this.selectedTaskId = null;
    this.taskForm.reset({
      status: 'todo',
      priority: 'medium',
      category: 'work',
      dueDate: new Date().toISOString().split('T')[0]
    });
    this.isModalOpen = true;
  }

  public openEditModal(task: Task): void {
    this.isEditMode = true;
    this.selectedTaskId = task.id;
    this.taskForm.patchValue({
      title: task.title,
      description: task.description,
      status: task.status,
      priority: task.priority,
      category: task.category,
      dueDate: task.dueDate
    });
    this.isModalOpen = true;
  }

  public closeModal(): void {
    this.isModalOpen = false;
    this.taskForm.reset();
  }

  public onSubmit(): void {
    if (this.taskForm.invalid) {
      this.taskForm.markAllAsTouched();
      return;
    }

    this.isSaving = true;
    const formValue = this.taskForm.value;

    if (this.isEditMode && this.selectedTaskId) {
      this.taskService.updateTask(this.selectedTaskId, formValue).subscribe({
        next: () => {
          this.isSaving = false;
          this.closeModal();
          this.showAlert('Task updated successfully!', 'success');
        },
        error: (err) => {
          this.isSaving = false;
          this.showAlert('Failed to update task: ' + err.message, 'danger');
        }
      });
    } else {
      this.taskService.createTask(formValue).subscribe({
        next: () => {
          this.isSaving = false;
          this.closeModal();
          this.showAlert('Task created successfully!', 'success');
        },
        error: (err) => {
          this.isSaving = false;
          this.showAlert('Failed to create task: ' + err.message, 'danger');
        }
      });
    }
  }

  private showAlert(message: string, type: 'success' | 'danger' | 'info'): void {
    this.alert = { message, type };
    setTimeout(() => {
      this.alert = null;
    }, 3000);
  }
}
