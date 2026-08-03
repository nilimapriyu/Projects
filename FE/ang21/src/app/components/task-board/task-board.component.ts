import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { TaskService } from '../../services/task.service';
import { Task } from '../../models/task.model';

@Component({
  selector: 'app-task-board',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './task-board.component.html',
  styleUrl: './task-board.component.scss'
})
export class TaskBoardComponent {
  // Observables for columns
  public todoTasks$: Observable<Task[]> = this.taskService.filteredTasks$.pipe(
    map(tasks => tasks.filter(t => t.status === 'todo'))
  );
  
  public definedTasks$: Observable<Task[]> = this.taskService.filteredTasks$.pipe(
  map(tasks => tasks.filter(t => t.status === 'defined'))
);
  public inProgressTasks$: Observable<Task[]> = this.taskService.filteredTasks$.pipe(
    map(tasks => tasks.filter(t => t.status === 'in-progress'))
  );

  public reviewTasks$: Observable<Task[]> = this.taskService.filteredTasks$.pipe(
    map(tasks => tasks.filter(t => t.status === 'review'))
);

public testingTasks$: Observable<Task[]> = this.taskService.filteredTasks$.pipe(
  map(tasks => tasks.filter(t => t.status === 'testing'))
);

  public doneTasks$: Observable<Task[]> = this.taskService.filteredTasks$.pipe(
    map(tasks => tasks.filter(t => t.status === 'done'))
  );

  // Quick Add State
  public activeQuickAddColumn: 'todo' | 'defined' | 'in-progress' | 'review' |'testing' | 'done' | null = null;
  public quickAddTitle = '';

  // Local delete state
  public taskToDelete: Task | null = null;

  constructor(private taskService: TaskService) {}

  // Quick Add handlers
  public openQuickAdd(column: 'todo' |'defined' | 'in-progress' | 'review' |'testing' |'done'): void {
    this.activeQuickAddColumn = column;
    this.quickAddTitle = '';
  }

  public closeQuickAdd(): void {
    this.activeQuickAddColumn = null;
    this.quickAddTitle = '';
  }

  public submitQuickAdd(column: 'todo' | 'defined' | 'in-progress' | 'review'  |'testing' | 'done'): void {
    if (!this.quickAddTitle || !this.quickAddTitle.trim()) {
      this.closeQuickAdd();
      return;
    }

    const todayStr = new Date().toISOString().split('T')[0];
    const taskInput: Omit<Task, 'id' | 'createdAt'> = {
      title: this.quickAddTitle.trim(),
      description: 'Quickly added task from Board view.',
      status: column,
      priority: 'medium',
      category: 'work',
      dueDate: todayStr
    };

    this.taskService.createTask(taskInput).subscribe({
      next: () => {
        this.closeQuickAdd();
      },
      error: (err) => {
        console.error('Failed to create task inline', err);
        this.closeQuickAdd();
      }
    });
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

  public changeStatus(task: Task, direction: 'forward' | 'backward'): void {
    const statusWorkflow: ('todo' | 'defined' | 'in-progress' | 'review' |'testing' | 'done')[] = ['todo','defined', 'in-progress', 'review', 'testing', 'done'];
    const currentIndex = statusWorkflow.indexOf(task.status);
    let targetIndex = currentIndex;

    if (direction === 'forward' && currentIndex < statusWorkflow.length - 1) {
      targetIndex++;
    } else if (direction === 'backward' && currentIndex > 0) {
      targetIndex--;
    }

    if (targetIndex !== currentIndex) {
      const nextStatus = statusWorkflow[targetIndex];
      this.taskService.updateTask(task.id, { status: nextStatus }).subscribe();
    }
  }

  public getPriorityClass(priority: string): string {
    return `priority-${priority}`;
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
