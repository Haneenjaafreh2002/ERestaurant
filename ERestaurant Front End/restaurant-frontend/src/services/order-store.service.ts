import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class OrderStoreService {
  private ordersSubject = new BehaviorSubject<any[]>([]);
  orders$ = this.ordersSubject.asObservable();

  addOrder(order: any) {
    const current = this.ordersSubject.getValue();
    this.ordersSubject.next([order, ...current]);
  }

  getOrders(): any[] {
    return this.ordersSubject.getValue();
  }
}
