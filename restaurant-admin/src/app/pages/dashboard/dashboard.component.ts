import { Component, OnInit, ChangeDetectorRef, HostListener } from '@angular/core';
import { DashboardService } from '../../../services/dashboard.service';
import { CommonModule } from '@angular/common';
import { NgChartsModule } from 'ng2-charts';
import { ChartData, ChartOptions } from 'chart.js';
import { Router } from '@angular/router';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, NgChartsModule, RouterLink],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
  dashboardData: any = null;
  errorMessage: string = '';
  isSuperAdmin: boolean = false;

  menuOpen: boolean = false;
  menuItems: { label: string, link: string }[] = [];

  constructor(
    private dashboardService: DashboardService,
    private cdr: ChangeDetectorRef,
    private router: Router
  ) {}

  toggleMenu() {
    this.menuOpen = !this.menuOpen;
  }

  @HostListener('document:click', ['$event'])
  clickOutside(event: any) {
    const clickedInside = event.target.closest('.menu-wrapper');
    if (!clickedInside) this.menuOpen = false;
  }

  ngOnInit(): void {
    this.dashboardService.getDashboard().subscribe({
      next: (res) => {
        this.dashboardData = res;
        this.isSuperAdmin = !!res.recentOrders;

        // إعداد بيانات المخطط
        this.setupChart(res);

        // إعداد القائمة حسب الدور
        this.setupMenu();

        this.cdr.detectChanges();
      },
      error: () => this.errorMessage = 'Failed to load dashboard data'
    });
  }

  setupChart(res: any) {
    this.barChartData.datasets[0].data = [
      res.totalUsers,
      res.activeUsers,
      res.totalCustomers,
      res.activeCustomers,
      res.totalOrders
    ];
    this.barChartData.datasets[0].backgroundColor = [
      'rgba(241, 196, 15, 0.8)',
      'rgba(243, 156, 18, 0.8)',
      'rgba(241, 196, 15, 0.8)',
      'rgba(243, 156, 18, 0.8)',
      'rgba(241, 196, 15, 0.8)'
    ];
  }

  setupMenu() {
    if (this.isSuperAdmin) {
      this.menuItems = [
        { label: 'Dashboard', link: '#' },
        { label: 'Admin Management', link: '/AdminUserComponent' },
        { label: 'Users', link: '/users' },
        { label: 'Roles', link: '/roles' },
        { label: 'Categories', link: '/admin/categories' },
        { label: 'Items / Menu', link: '/items' },
        { label: 'Customer Orders', link: '/admin/orders' },
        { label: 'Logout', link: '#' } // Logout handled in HTML
      ];
    } else {
      this.menuItems = [
        { label: 'Dashboard', link: '#' },
        { label: 'Categories', link: '/admin/categories' },
        { label: 'Items / Menu', link: '/items' },
        { label: 'Customer Orders', link: '/admin/orders' },
        { label: 'Logout', link: '#' } // Logout handled in HTML
      ];
    }
  }

  logout() {

    localStorage.removeItem('token');
    localStorage.removeItem('user');

    
    this.router.navigate(['/']);
  }


  barChartData: ChartData<'bar'> = {
    labels: ['Total Users', 'Active Users', 'Total Customers', 'Active Customers', 'Total Orders'],
    datasets: [{ label: 'Dashboard Stats', data: [], backgroundColor: [] }]
  };

  barChartOptions: ChartOptions<'bar'> = {
    responsive: true,
    plugins: { legend: { labels: { color: '#f1c40f' } } },
    scales: {
      x: { ticks: { color: '#f1c40f' }, grid: { color: 'rgba(255,255,255,0.1)' } },
      y: { ticks: { color: '#f1c40f' }, grid: { color: 'rgba(255,255,255,0.1)' } }
    }
  };
}
