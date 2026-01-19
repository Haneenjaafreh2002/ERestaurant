

import { Component, OnInit } from '@angular/core';
import { CartService } from '../../../services/cart.service';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { OrderService } from '../../../services/order.service';

@Component({
  selector: 'app-cart',
  standalone: true,
 imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './cart.html',
  styleUrl: './cart.css',
})
export class Cart implements OnInit {

  cart: any[] = [];
  total = 0;
  deliveryType: 'Delivery' | 'Pickup' | null = null;
address: string = '';
phoneNumber: string = '';


  constructor(
    private cartService: CartService,
    private orderService: OrderService,
    private router: Router
  ) {console.log('🔥 CART COMPONENT LOADED');}

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart() {
    this.cart = this.cartService.getItems();
    this.calculateTotal();
  }

  calculateTotal() {
    this.total = this.cart.reduce(
      (sum, item) => sum + item.price * item.quantity,
      0
    );
  }

  remove(itemId: number) {
    this.cartService.removeItem(itemId);
    this.loadCart();
  }


  goToMenu() {
    this.router.navigate(['/']).then(() => {
      setTimeout(() => {
        document.getElementById('menu')
          ?.scrollIntoView({ behavior: 'smooth' });
      }, 300);
    });
  }

  placeOrder() {
    if (!this.canConfirmOrder()) {
      alert('كملي البيانات');
      return;
    }
  
    const payload = {
      deliveryType: this.deliveryType, 
      phoneNumber: this.phoneNumber,
  
      deliveryLocation:
      this.deliveryType === 'Delivery'
        ? this.address 
        : null,
    
  
      items: this.cart.map(item => ({
        itemId: item.itemId,
        quantity: item.quantity
      }))
    };
  
    this.orderService.createOrder(payload).subscribe({
      next: () => {
        alert('تم إرسال الطلب بنجاح ✅');
        this.cartService.clear();
        this.cart = [];
        this.total = 0;
        this.router.navigate(['/']);
      },
      error: err => {
        console.error(err);
        alert('فشل إرسال الطلب ❌');
      }
    });
  }
  
  
  
  
  
  
  canConfirmOrder(): boolean {
    if (this.cart.length === 0) return false;
  
    if (!this.deliveryType) return false;
  
    if (!this.isValidPhone()) return false;
  
    if (this.deliveryType === 'Delivery' && !this.isValidAddress())
      return false;
  
    return true;
  }
  
  isValidPhone(): boolean {
    const phone = this.phoneNumber?.trim();
    return /^07\d{8}$/.test(phone);
  }
  
  isValidAddress(): boolean {
    return this.address?.trim().length >= 5;
  }
  
  increase(item: any) {
    this.cartService.updateQuantity(item.itemId, item.quantity + 1);
    this.loadCart();
  }
  
  decrease(item: any) {
    this.cartService.updateQuantity(item.itemId, item.quantity - 1);
    this.loadCart();
  }
  
  
}

