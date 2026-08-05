import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../../services/auth.service';
import { DataTableComponent } from '../../shared/data-table/data-table.component';
import { ColumnConfig } from '../../../models/table-config.model';
import { User } from '../../../models/user.model';

@Component({
  selector: 'app-admin-riders',
  standalone: true,
  imports: [CommonModule, DataTableComponent],
  templateUrl: './admin-riders.component.html',
  styleUrls: ['./admin-riders.component.scss']
})
export class AdminRidersComponent implements OnInit {
  private authService = inject(AuthService);

  public ridersList: any[] = [];

  public columns: ColumnConfig[] = [
    { header: 'Rider Name', field: 'name' },
    { header: 'Email Address', field: 'email' },
    { header: 'Vehicle Plate', field: 'vehicleNumber' },
    { header: 'Online Status', field: 'isAvailable', type: 'boolean' }
  ];

  ngOnInit(): void {
    this.loadRiders();
  }

  private loadRiders(): void {
    this.authService.getAllUsers().subscribe({
      next: (list) => {
        this.ridersList = list.filter(u => u.role === 'DeliveryPartner');
      }
    });
  }
}
