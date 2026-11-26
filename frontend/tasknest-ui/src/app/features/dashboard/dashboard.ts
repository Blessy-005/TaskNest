import { Component, OnInit, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { TaskService } from '../../core/services/task.service';
import { DashboardStatistics, Task } from '../../models/task.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [DatePipe, RouterLink],
  template: `
    <section class="page-heading">
      <div>
        <p class="eyebrow">YOUR WORKSPACE</p>
        <h1>Good day. Here's your progress.</h1>
        <p class="muted">A simple overview of the tasks you're working on.</p>
      </div>
      <a class="button" routerLink="/tasks">Manage tasks</a>
    </section>

    @if (errorMessage) {
      <p class="alert error">{{ errorMessage }}</p>
    }

    <section class="stats-grid">
      <article class="stat-card"><span>Total tasks</span><strong>{{ stats.totalTasks }}</strong></article>
      <article class="stat-card"><span>Pending</span><strong>{{ stats.pendingTasks }}</strong></article>
      <article class="stat-card"><span>In progress</span><strong>{{ stats.inProgressTasks }}</strong></article>
      <article class="stat-card"><span>Completed</span><strong>{{ stats.completedTasks }}</strong></article>
    </section>

    <section class="panel">
      <div class="section-heading">
        <div><p class="eyebrow">RECENT ACTIVITY</p><h2>Latest tasks</h2></div>
        <a routerLink="/tasks">View all</a>
      </div>
      @if (loading) {
        <p class="muted">Loading tasks...</p>
      } @else if (recentTasks.length === 0) {
        <p class="empty-state">No tasks yet. Create your first task from the Tasks page.</p>
      } @else {
        @for (task of recentTasks; track task.id) {
          <div class="task-row">
            <div><strong>{{ task.title }}</strong><p class="muted">{{ task.dueDate | date:'mediumDate' }}</p></div>
            <span class="status" [class.completed]="task.status === 'Completed'">{{ task.status }}</span>
          </div>
        }
      }
    </section>
  `
})
export class DashboardComponent implements OnInit {
  private readonly taskService = inject(TaskService);
  stats: DashboardStatistics = { totalTasks: 0, pendingTasks: 0, inProgressTasks: 0, completedTasks: 0 };
  recentTasks: Task[] = [];
  loading = true;
  errorMessage = '';

  ngOnInit(): void {
    this.taskService.getDashboard().subscribe({
      next: (result) => this.stats = result,
      error: () => this.errorMessage = 'Could not load dashboard statistics. Check that the API is running.'
    });

    this.taskService.getTasks().subscribe({
      next: (tasks) => { this.recentTasks = tasks.slice(0, 5); this.loading = false; },
      error: () => { this.loading = false; this.errorMessage = 'Could not load tasks. Check the API URL and backend.'; }
    });
  }
}
