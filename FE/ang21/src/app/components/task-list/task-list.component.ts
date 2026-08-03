import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BehaviorSubject, Observable, combineLatest } from 'rxjs';
import { map } from 'rxjs/operators';
import { TaskService } from '../../services/task.service';
import { Task } from '../../models/task.model';

@Component({
  selector: 'app-task-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './task-list.component.html',
  styleUrl: './task-list.component.scss'
})
export class TaskListComponent {
  private sortBySubject = new BehaviorSubject<'dueDate' | 'priority' | 'status' | 'title'>('dueDate');
  private sortDirectionSubject = new BehaviorSubject<'asc' | 'desc'>('asc');

  public sortBy$ = this.sortBySubject.asObservable();
  public sortDirection$ = this.sortDirectionSubject.asObservable();

  // Reactive sorting logic
  public sortedTasks$: Observable<Task[]> = combineLatest([
    this.taskService.filteredTasks$,
    this.sortBySubject,
    this.sortDirectionSubject
  ]).pipe(
    map(([tasks, sortBy, direction]) => {
      return [...tasks].sort((a, b) => {
        let valA: any = a[sortBy];
        let valB: any = b[sortBy];

        // Priority sorting weight: high > medium > low
        if (sortBy === 'priority') {
          const priorityWeight = { high: 3, medium: 2, low: 1 };
          valA = priorityWeight[a.priority];
          valB = priorityWeight[b.priority];
        }

        if (valA < valB) return direction === 'asc' ? -1 : 1;
        if (valA > valB) return direction === 'asc' ? 1 : -1;
        return 0;
      });
    })
  );

  // Delete State
  public taskToDelete: Task | null = null;

  constructor(private taskService: TaskService) {}

  public toggleSort(field: 'dueDate' | 'priority' | 'status' | 'title'): void {
    if (this.sortBySubject.value === field) {
      // Toggle direction
      this.sortDirectionSubject.next(this.sortDirectionSubject.value === 'asc' ? 'desc' : 'asc');
    } else {
      this.sortBySubject.next(field);
      this.sortDirectionSubject.next('asc');
    }
  }

  public onEdit(task: Task): void {
    this.taskService.triggerEdit(task);
  }

  public confirmDelete(task: Task): void {
    this.taskToDelete = task;
  }

  public cancelDelete(): void {
    this.taskToDelete = null;
  }

  public onDeleteConfirmed(): void {
    if (this.taskToDelete) {
      this.taskService.deleteTask(this.taskToDelete.id).subscribe(() => {
        this.taskToDelete = null;
      });
    }
  }

  public updateStatus(task: Task, newStatus: any): void {
    this.taskService.updateTask(task.id, { status: newStatus }).subscribe();
  }

  public getPriorityLabel(priority: string): string {
    switch (priority) {
      case 'high': return '🔴 High';
      case 'medium': return '🟡 Medium';
      case 'low': return '🟢 Low';
      default: return priority;
    }
  }

  public getStatusLabel(status: string): string {
    switch (status) {
      case 'todo': return '📋 Refining';
      case 'in-progress': return '⚙️ In Progress';
      case 'review': return '🔍 Review';
      case 'done': return '✅ Completed';
      default: return status;
    }
  }

  public getCategoryIcon(category: string): string {
    switch (category) {
      case 'work': return '💼';
      case 'personal': return '🏠';
      case 'design': return '🎨';
      case 'dev': return '💻';
      default: return '📋';
    }
  }

}