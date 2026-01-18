import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { OrderService } from '../../../services/order.service';

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './orders.component.html',
  styleUrls: ['./orders.component.css']
})
export class OrdersComponent implements OnInit {

  orders: any[] = [];
  loading = false;

  constructor(
    private orderService: OrderService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders(): void {
    this.loading = true;

    this.orderService.getAllOrders().subscribe({
      next: (res) => {
        this.orders = res;
        console.log('ADMIN ORDERS ', this.orders);

        this.loading = false;
        this.cdr.detectChanges(); 
      },
      error: (err) => {
        console.error('Failed to load orders ', err);
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  changeStatus(id: number, status: string): void {
    this.orderService.updateStatus(id, status).subscribe({
      next: () => {
        this.loadOrders();
      }
    });
  }

  deleteOrder(id: number): void {
    if (!confirm('Are you sure you want to delete this order?')) return;

    this.orderService.deleteOrder(id).subscribe({
      next: () => {
        this.orders = this.orders.filter(o => o.id !== id);
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Delete failed ', err);
      }
    });
  }
}
