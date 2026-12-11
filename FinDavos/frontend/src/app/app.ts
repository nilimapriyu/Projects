import { Component, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatTooltipModule } from '@angular/material/tooltip';
import { AuthService } from './core/auth/auth.service';
import { ThemeService } from './core/services/theme.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    MatToolbarModule,
    MatSidenavModule,
    MatListModule,
    MatIconModule,
    MatButtonModule,
    MatTooltipModule
  ],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  readonly auth = inject(AuthService);
  readonly theme = inject(ThemeService);
  readonly sidenavCollapsed = signal(false);

  readonly navItems = [
    { label: 'Hospital Overview', route: '/dashboard', icon: 'dashboard' },
    { label: 'Hospitals & Patients', route: '/hospital-records', icon: 'local_hospital' },
    { label: 'Clinical Reports', route: '/folders', icon: 'folder' },
    { label: 'Report Builder', route: '/report-builder', icon: 'bar_chart' },
    { label: 'Hospital Data', route: '/datasets', icon: 'table_chart' },
    { label: 'Data Preparation', route: '/transformations', icon: 'transform' },
    { label: 'Clinical AI Assistant', route: '/ai-assistant', icon: 'auto_awesome' },
    { label: 'Settings', route: '/settings', icon: 'settings' }
  ];

  toggleSidenav(): void {
    this.sidenavCollapsed.update(v => !v);
  }
}
