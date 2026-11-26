import { Component, OnInit, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { TaskService } from '../../../core/services/task.service';
import {
  Task,
  TaskPriority,
  TaskStatus,
  CreateTaskRequest
} from '../../../models/task.model';

@Component({
  selector: 'app-task-list',
  standalone: true,
  imports: [DatePipe, ReactiveFormsModule],
  template: `
    <section class="page-heading">
      <div><p class="eyebrow">TASK MANAGEMENT</p><h1>Your tasks</h1><p class="muted">Create, update and organize your work.</p></div>
    </section>

    <section class="panel">
      <h2>{{ editingId === null ? 'Create a task' : 'Edit task' }}</h2>
      <form [formGroup]="taskForm" (ngSubmit)="saveTask()" class="task-form">
        <label>Title<input formControlName="title" placeholder="e.g. Revise Angular services"></label>
        @if (taskForm.controls.title.touched && taskForm.controls.title.invalid) {
          <small class="field-error">Enter a title between 2 and 100 characters.</small>
        }
        <label>Description<textarea formControlName="description" rows="3" placeholder="What needs to be done?"></textarea></label>
        <div class="form-grid">
          <label>Priority
            <select formControlName="priority"><option>Low</option><option>Medium</option><option>High</option></select>
          </label>
          <label>Status
            <select formControlName="status"><option>Pending</option><option>InProgress</option><option>Completed</option></select>
          </label>
          <label>Due date<input type="date" formControlName="dueDate"></label>
        </div>
        <div class="form-actions">
          <button class="button" type="submit" [disabled]="saving">{{ saving ? 'Saving...' : (editingId === null ? 'Create task' : 'Save changes') }}</button>
          @if (editingId !== null) { <button class="button secondary" type="button" (click)="cancelEdit()">Cancel</button> }
        </div>
      </form>
      @if (message) { <p class="alert success">{{ message }}</p> }
      @if (errorMessage) { <p class="alert error">{{ errorMessage }}</p> }
    </section>

    <section class="panel">
      <div class="section-heading"><div><p class="eyebrow">YOUR LIST</p><h2>All tasks</h2></div><span class="muted">{{ tasks.length }} shown</span></div>
      <form [formGroup]="filterForm" class="filter-grid">
        <input formControlName="search" placeholder="Search title or description">
        <select formControlName="status"><option value="">All statuses</option><option>Pending</option><option>InProgress</option><option>Completed</option></select>
        <select formControlName="priority"><option value="">All priorities</option><option>Low</option><option>Medium</option><option>High</option></select>
        <button type="button" class="button secondary" (click)="clearFilters()">Clear</button>
      </form>
      @if (loading) { <p class="muted">Loading tasks...</p> }
      @else if (tasks.length === 0) { <p class="empty-state">No matching tasks found.</p> }
      @else {
        @for (task of tasks; track task.id) {
          <article class="task-card">
            <div class="task-card-main">
              <div class="task-title-line"><h3>{{ task.title }}</h3><span class="status" [class.completed]="task.status === 'Completed'">{{ task.status }}</span></div>
              <p class="muted">{{ task.description || 'No description provided.' }}</p>
              <div class="meta-line"><span>Priority: {{ task.priority }}</span><span>Due: {{ task.dueDate | date:'mediumDate' }}</span></div>
            </div>
            <div class="task-actions">
              <button class="text-button" type="button" (click)="startEdit(task)">Edit</button>
              <button class="text-button danger-text" type="button" (click)="removeTask(task.id)">Delete</button>
            </div>
          </article>
        }
      }
    </section>
  `
})
export class TaskListComponent implements OnInit {
  private readonly taskService = inject(TaskService);
  private readonly fb = inject(FormBuilder);

  tasks: Task[] = [];
  loading = false;
  saving = false;
  editingId: number | null = null;
  message = '';
  errorMessage = '';

  taskForm = this.fb.nonNullable.group({
    title: [''],
    description: [''],
    priority: ['Medium' as TaskPriority],
    status: ['Pending' as TaskStatus],
    dueDate: [this.defaultDate()]
  });

  filterForm = this.fb.nonNullable.group({
    search: [''],
    status: [''],
    priority: ['']
  });

  ngOnInit(): void {
    this.loadTasks();
    this.filterForm.valueChanges.subscribe(() => this.loadTasks());
  }

  loadTasks(): void {
    this.loading = true;
    const filters = this.filterForm.getRawValue();

    this.taskService.getTasks(filters).subscribe({
      next: (tasks) => {
        this.tasks = tasks;
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load tasks. Check the backend and API URL.';
        this.loading = false;
      }
    });
  }

  saveTask(): void {
    this.message = '';
    this.errorMessage = '';

    const title = this.taskForm.controls.title.value.trim();

    if (title.length < 2 || title.length > 100) {
      this.taskForm.controls.title.markAsTouched();
      this.errorMessage = 'Please enter a title between 2 and 100 characters.';
      return;
    }

    this.saving = true;

    const payload: CreateTaskRequest = {
      ...this.taskForm.getRawValue(),
      title
    };

    if (this.editingId === null) {
      this.taskService.createTask(payload).subscribe({
        next: () => this.handleSaveSuccess('Task created successfully.'),
        error: () => this.handleSaveError()
      });
    } else {
      this.taskService.updateTask(this.editingId, payload).subscribe({
        next: () => this.handleSaveSuccess('Task updated successfully.'),
        error: () => this.handleSaveError()
      });
    }
  }

  private handleSaveSuccess(successMessage: string): void {
    this.message = successMessage;
    this.resetForm();
    this.saving = false;
    this.loadTasks();
  }

  private handleSaveError(): void {
    this.errorMessage = 'Could not save the task. Check the API response.';
    this.saving = false;
  }

  startEdit(task: Task): void {
    this.editingId = task.id;

    this.taskForm.setValue({
      title: task.title,
      description: task.description,
      priority: task.priority,
      status: task.status,
      dueDate: task.dueDate.substring(0, 10)
    });

    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  removeTask(id: number): void {
    if (!confirm('Delete this task?')) return;

    this.taskService.deleteTask(id).subscribe({
      next: () => {
        this.message = 'Task deleted.';
        if (this.editingId === id) this.resetForm();
        this.loadTasks();
      },
      error: () => this.errorMessage = 'Could not delete the task.'
    });
  }

  cancelEdit(): void {
    this.resetForm();
  }

  clearFilters(): void {
    this.filterForm.setValue({
      search: '',
      status: '',
      priority: ''
    });
  }

  private resetForm(): void {
    this.editingId = null;

    this.taskForm.reset({
      title: '',
      description: '',
      priority: 'Medium',
      status: 'Pending',
      dueDate: this.defaultDate()
    });
  }

  private defaultDate(): string {
    const date = new Date();
    const local = new Date(date.getTime() - date.getTimezoneOffset() * 60000);
    return local.toISOString().slice(0, 10);
  }
}