import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, Subject, combineLatest, of } from 'rxjs';
import { delay, map, tap } from 'rxjs/operators';
import { Task } from '../models/task.model';
import { API_CONFIG } from '../config/api-endpoints.config';

@Injectable({
  providedIn: 'root'
})
export class TaskService {
  private readonly STORAGE_KEY = 'zenith_flow_tasks';
  private tasksSubject = new BehaviorSubject<Task[]>([]);
  public tasks$: Observable<Task[]> = this.tasksSubject.asObservable();

  // Filter subjects for global state sharing
  private searchSubject = new BehaviorSubject<string>('');
  private categorySubject = new BehaviorSubject<string>('');
  private prioritySubject = new BehaviorSubject<string>('');

  public search$ = this.searchSubject.asObservable();
  public category$ = this.categorySubject.asObservable();
  public priority$ = this.prioritySubject.asObservable();

  // Modal event subjects to trigger dialogs in parent layout
  private editModalTrigger = new Subject<Task>();
  private createModalTrigger = new Subject<void>();

  public editModalTrigger$ = this.editModalTrigger.asObservable();
  public createModalTrigger$ = this.createModalTrigger.asObservable();

  // Combined reactive filtered tasks stream
  public filteredTasks$: Observable<Task[]> = combineLatest([
    this.tasks$,
    this.searchSubject,
    this.categorySubject,
    this.prioritySubject
  ]).pipe(
    map(([tasks, search, category, priority]) => {
      return tasks.filter(t => {
        const matchesSearch = !search || 
          t.title.toLowerCase().includes(search.toLowerCase()) || 
          t.description.toLowerCase().includes(search.toLowerCase());
        const matchesCategory = !category || t.category === category;
        const matchesPriority = !priority || t.priority === priority;
        return matchesSearch && matchesCategory && matchesPriority;
      });
    })
  );

  private defaultTasks: Task[] = [
    {
      id: '1',
      title: 'Design Brand Guidelines',
      description: 'Create high-fidelity color tokens, typography scales, and brand assets for Zenith Flow design system.',
      status: 'done',
      priority: 'high',
      category: 'design',
      dueDate: '2026-08-05',
      createdAt: '2026-08-01'
    },
    {
      id: '2',
      title: 'Setup State Architecture',
      description: 'Configure RxJS BehaviorSubjects and nested routing layout shells for reactive CRUD updates.',
      status: 'in-progress',
      priority: 'high',
      category: 'dev',
      dueDate: '2026-08-10',
      createdAt: '2026-08-02'
    },
    {
      id: '3',
      title: 'Craft Glassmorphic Dashboard Layout',
      description: 'Build premium responsive CSS Grid layout with interactive blur backdrops and neon hover glows.',
      status: 'todo',
      priority: 'medium',
      category: 'design',
      dueDate: '2026-08-12',
      createdAt: '2026-08-03'
    },
    {
      id: '4',
      title: 'Implement Nested Router Outlets',
      description: 'Establish client-side sub-routes (/board, /list, /analytics) with clean lazy-loading structures.',
      status: 'review',
      priority: 'medium',
      category: 'dev',
      dueDate: '2026-08-08',
      createdAt: '2026-08-02'
    },
    {
      id: '5',
      title: 'Review Sprint Velocity Analytics',
      description: 'Compile workload and completion charts for the executive project review session.',
      status: 'todo',
      priority: 'low',
      category: 'work',
      dueDate: '2026-08-15',
      createdAt: '2026-08-03'
    }
  ];

  constructor(private http: HttpClient) {
    this.loadInitialTasks();
  }

  private loadInitialTasks(): void {
    try {
      const stored = sessionStorage.getItem(this.STORAGE_KEY);
      if (stored) {
        this.tasksSubject.next(JSON.parse(stored));
      } else {
        this.saveToStorage(this.defaultTasks);
      }
    } catch (e) {
      console.error('Error reading from sessionStorage, loading fallback in-memory data', e);
      this.tasksSubject.next(this.defaultTasks);
    }
  }

  private saveToStorage(tasks: Task[]): void {
    try {
      sessionStorage.setItem(this.STORAGE_KEY, JSON.stringify(tasks));
    } catch (e) {
      console.error('Failed to write to sessionStorage', e);
    }
    this.tasksSubject.next(tasks);
  }

  // Filter setters
  public setSearch(term: string): void {
    this.searchSubject.next(term);
  }

  public setCategory(category: string): void {
    this.categorySubject.next(category);
  }

  public setPriority(priority: string): void {
    this.prioritySubject.next(priority);
  }

  public resetFilters(): void {
    this.searchSubject.next('');
    this.categorySubject.next('');
    this.prioritySubject.next('');
  }

  // Modal triggers
  public triggerEdit(task: Task): void {
    this.editModalTrigger.next(task);
  }

  public triggerCreate(): void {
    this.createModalTrigger.next();
  }

  private refreshTasks(): void {
    if (!API_CONFIG.USE_MOCK_DATA) {
      const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.tasks}`;
      this.http.get<Task[]>(url).subscribe({
        next: (tasks) => this.tasksSubject.next(tasks),
        error: (err) => console.error('Failed to auto-refresh tasks', err)
      });
    }
  }

  /**
   * GET all tasks
   */
  public getTasks(): Observable<Task[]> {
    if (API_CONFIG.USE_MOCK_DATA) {
      console.group('%c[Mock API Request] GET ' + API_CONFIG.ENDPOINTS.tasks, 'color: #3b82f6; font-weight: bold;');
      console.log('Parameters: none');
      console.groupEnd();
      return of(this.tasksSubject.value).pipe(
        delay(250),
        tap(res => {
          console.group('%c[Mock API Response] GET ' + API_CONFIG.ENDPOINTS.tasks + ' - 200 OK', 'color: #10b981; font-weight: bold;');
          console.log('Response Body:', res);
          console.groupEnd();
        })
      );
    } else {
      const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.tasks}`;
      return this.http.get<Task[]>(url).pipe(
        tap(tasks => this.tasksSubject.next(tasks))
      );
    }
  }

  /**
   * CREATE a new task
   */
  public createTask(taskInput: Omit<Task, 'id' | 'createdAt'>): Observable<Task> {
    if (API_CONFIG.USE_MOCK_DATA) {
      console.group('%c[Mock API Request] POST ' + API_CONFIG.ENDPOINTS.tasks, 'color: #3b82f6; font-weight: bold;');
      console.log('Payload:', taskInput);
      console.groupEnd();

      const currentTasks = this.tasksSubject.value;
      let maxIdNum = 0;
      currentTasks.forEach(t => {
        const match = t.id.match(/\d+/);
        if (match) {
          const num = parseInt(match[0], 10);
          if (num > maxIdNum) {
            maxIdNum = num;
          }
        }
      });
      const nextId = (maxIdNum + 1).toString();
      const newTask: Task = {
        ...taskInput,
        id: nextId,
        createdAt: new Date().toISOString().split('T')[0]
      };
      const updatedTasks = [...currentTasks, newTask];
      
      return of(newTask).pipe(
        delay(200),
        tap((res) => {
          console.group('%c[Mock API Response] POST ' + API_CONFIG.ENDPOINTS.tasks + ' - 201 Created', 'color: #10b981; font-weight: bold;');
          console.log('Response Body:', res);
          console.groupEnd();
          this.saveToStorage(updatedTasks);
        })
      );
    } else {
      const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.tasks}`;
      return this.http.post<Task>(url, taskInput).pipe(
        tap(() => this.refreshTasks())
      );
    }
  }

  /**
   * UPDATE an existing task
   */
  public updateTask(id: string, updates: Partial<Task>): Observable<Task> {
    if (API_CONFIG.USE_MOCK_DATA) {
      console.group('%c[Mock API Request] PUT ' + API_CONFIG.ENDPOINTS.tasks + '/' + id, 'color: #3b82f6; font-weight: bold;');
      console.log('Payload Updates:', updates);
      console.groupEnd();

      const currentTasks = this.tasksSubject.value;
      const taskIndex = currentTasks.findIndex(t => t.id === id);
      if (taskIndex === -1) {
        throw new Error(`Task with id ${id} not found.`);
      }
      const updatedTask = {
        ...currentTasks[taskIndex],
        ...updates
      };
      const updatedTasks = [...currentTasks];
      updatedTasks[taskIndex] = updatedTask;

      return of(updatedTask).pipe(
        delay(200),
        tap((res) => {
          console.group('%c[Mock API Response] PUT ' + API_CONFIG.ENDPOINTS.tasks + '/' + id + ' - 200 OK', 'color: #10b981; font-weight: bold;');
          console.log('Response Body:', res);
          console.groupEnd();
          this.saveToStorage(updatedTasks);
        })
      );
    } else {
      const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.tasks}/${id}`;
      return this.http.put<Task>(url, updates).pipe(
        tap(() => this.refreshTasks())
      );
    }
  }

  /**
   * DELETE a task
   */
  public deleteTask(id: string): Observable<boolean> {
    if (API_CONFIG.USE_MOCK_DATA) {
      console.group('%c[Mock API Request] DELETE ' + API_CONFIG.ENDPOINTS.tasks + '/' + id, 'color: #3b82f6; font-weight: bold;');
      console.log('Parameters: id =', id);
      console.groupEnd();

      const updatedTasks = this.tasksSubject.value.filter(t => t.id !== id);
      return of(true).pipe(
        delay(200),
        tap((res) => {
          console.group('%c[Mock API Response] DELETE ' + API_CONFIG.ENDPOINTS.tasks + '/' + id + ' - 200 OK', 'color: #10b981; font-weight: bold;');
          console.log('Response Body:', res);
          console.groupEnd();
          this.saveToStorage(updatedTasks);
        })
      );
    } else {
      const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.tasks}/${id}`;
      return this.http.delete<void>(url).pipe(
        map(() => true),
        tap(() => this.refreshTasks())
      );
    }
  }

  /**
   * GET mock or real user profile (used to demonstrate combineLatest in ngOnInit)
   */
  public getUserProfile(): Observable<{ name: string; role: string }> {
    if (API_CONFIG.USE_MOCK_DATA) {
      console.group('%c[Mock API Request] GET ' + API_CONFIG.ENDPOINTS.userProfile, 'color: #3b82f6; font-weight: bold;');
      console.log('Parameters: none');
      console.groupEnd();

      return of({ name: 'Meet Makavana', role: 'Admin' }).pipe(
        delay(200),
        tap(res => {
          console.group('%c[Mock API Response] GET ' + API_CONFIG.ENDPOINTS.userProfile + ' - 200 OK', 'color: #10b981; font-weight: bold;');
          console.log('Response Body:', res);
          console.groupEnd();
        })
      );
    } else {
      const url = `${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.userProfile}`;
      return this.http.get<{ name: string; role: string }>(url);
    }
  }
}
