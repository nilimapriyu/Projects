import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AdminService, AdminDashboardStats } from '../../../services/admin.service';

@Component({
  selector: 'app-admin-analytics',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin-analytics.component.html',
  styleUrls: ['./admin-analytics.component.scss']
})
export class AdminAnalyticsComponent implements OnInit {
  private adminService = inject(AdminService);

  public stats: AdminDashboardStats | null = null;
  public isLoading: boolean = true;
  public errorMessage: string = '';

  ngOnInit(): void {
    this.fetchDashboardData();
  }

  public fetchDashboardData(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.adminService.getDashboardStats().subscribe({
      next: (data) => {
        this.stats = data;
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Failed to load dashboard stats', err);
        this.errorMessage = 'There was an issue loading the dashboard data. Please verify that the backend is running.';
        this.isLoading = false;
      }
    });
  }
}
