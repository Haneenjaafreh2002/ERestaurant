import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { OrderService } from '../../../services/order.service';

@Component({
  selector: 'app-my-orders',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './my-orders.html',
  styleUrls: ['./my-orders.css']
})
export class MyOrders implements OnInit {

  orders: any[] = [];

  constructor(
    private orderService: OrderService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadOrders();
  }

  private loadOrders(): void {
    this.orderService.getMyOrders().subscribe({
      next: (res) => {
        this.orders = res;
        console.log('ORDERS SHOWN:', this.orders);
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching orders:', err);
      }
    });
  }

  deleteOrder(orderId: number): void {
    if (!confirm('هل أنت متأكد من حذف الطلب؟')) return;

    this.orderService.deleteOrder(orderId).subscribe({
      next: () => {
        this.orders = this.orders.filter(o => o.id !== orderId);
        this.cdr.detectChanges();
        console.log(`Order ${orderId} deleted successfully`);
      },
      error: (err) => {
        console.error('Error deleting order:', err);
        alert('فشل حذف الطلب ❌');
      }
    });
  }
}
