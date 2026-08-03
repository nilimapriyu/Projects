import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Subscription } from 'rxjs';
import { TaskService } from '../../services/task.service';
import { Task } from '../../models/task.model';

interface MetricBreakdown {
  label: string;
  count: number;
  percentage: number;
  colorClass: string;
}

@Component({
  selector: 'app-task-analytics',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './task-analytics.component.html',
  styleUrl: './task-analytics.component.scss'
})
export class TaskAnalyticsComponent implements OnInit, OnDestroy {
  public totalCount = 0;
  public completedCount = 0;
  public completionRate = 0;
  
  public categoryMetrics: MetricBreakdown[] = [];
  public priorityMetrics: MetricBreakdown[] = [];
  public criticalTasks: Task[] = [];
  
  private sub = new Subscription();

  constructor(private taskService: TaskService) {}

  ngOnInit(): void {
    this.sub.add(
      this.taskService.filteredTasks$.subscribe(tasks => {
        this.calculateMetrics(tasks);
      })
    );
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  private calculateMetrics(tasks: Task[]): void {
    this.totalCount = tasks.length;
    this.completedCount = tasks.filter(t => t.status === 'done').length;
    
    // Completion rate
    this.completionRate = this.totalCount > 0 
      ? Math.round((this.completedCount / this.totalCount) * 100) 
      : 0;

    // Categories calculation
    const categories: ('work' | 'personal' | 'design' | 'dev')[] = ['work', 'personal', 'design', 'dev'];
    const catLabels = { work: '💼 Work', personal: '🏠 Personal', design: '🎨 Design', dev: '💻 Dev' };
    const catColors = { work: 'work', personal: 'personal', design: 'design', dev: 'dev' };
    
    this.categoryMetrics = categories.map(cat => {
      const count = tasks.filter(t => t.category === cat).length;
      const percentage = this.totalCount > 0 ? Math.round((count / this.totalCount) * 100) : 0;
      return {
        label: catLabels[cat],
        count,
        percentage,
        colorClass: catColors[cat]
      };
    });

    // Priorities calculation
    const priorities: ('high' | 'medium' | 'low')[] = ['high', 'medium', 'low'];
    const priLabels = { high: '🔴 High', medium: '🟡 Medium', low: '🟢 Low' };
    const priColors = { high: 'high', medium: 'medium', low: 'low' };

    this.priorityMetrics = priorities.map(pri => {
      const count = tasks.filter(t => t.priority === pri).length;
      const percentage = this.totalCount > 0 ? Math.round((count / this.totalCount) * 100) : 0;
      return {
        label: priLabels[pri],
        count,
        percentage,
        colorClass: priColors[pri]
      };
    });

    // Critical/Overdue/Urgent tasks
    // E.g., High priority and not completed, or overdue
    const todayStr = new Date().toISOString().split('T')[0];
    this.criticalTasks = tasks.filter(t => {
      const isPending = t.status !== 'done';
      const isHighPriority = t.priority === 'high';
      const isOverdue = t.dueDate < todayStr;
      return isPending && (isHighPriority || isOverdue);
    }).slice(0, 4); // Show top 4 critical items
  }

  public getStatusEmoji(status: string): string {
    switch (status) {
      case 'todo': return '📋';
      case 'in-progress': return '⚙️';
      case 'review': return '🔍';
      default: return '✅';
    }
  }

  public getPriorityLabel(priority: string): string {
    switch (priority) {
      case 'high': return 'High';
      case 'medium': return 'Medium';
      case 'low': return 'Low';
      default: return priority;
    }
  }
}
