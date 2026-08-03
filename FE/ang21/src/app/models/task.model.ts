export interface Task {
  id: string;
  title: string;
  description: string;
  status: 'todo' |'defined' | 'in-progress' | 'review'| 'testing' | 'done';
  priority: 'low' | 'medium' | 'high';
  category: 'work' | 'personal' | 'design' | 'dev';
  dueDate: string;
  createdAt: string;
}
