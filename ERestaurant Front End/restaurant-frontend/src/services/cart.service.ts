import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class CartService {

  private cartKey = 'cart_items';
  private items: any[] = [];


  cartCount$ = new BehaviorSubject<number>(0);

  constructor() {
    const stored = localStorage.getItem(this.cartKey);
    this.items = stored ? JSON.parse(stored) : [];
    this.updateCount(); 
  }


  getItems() {
    return this.items;
  }


  addItem(item: any) {
    const cart = this.getItems();
    const existing = cart.find(i => i.itemId === item.itemId);
  
    if (existing) {
      existing.quantity += item.quantity; 
    } else {
      cart.push(item);
    }
  
    localStorage.setItem('cart', JSON.stringify(cart));
  }
  


  removeItem(itemId: number) {
    this.items = this.items.filter(i => i.itemId !== itemId);
    this.save();
  }

  


  
  clear() {
    this.items = [];
    localStorage.removeItem(this.cartKey);
    this.updateCount();
  }


  private save() {
    localStorage.setItem(this.cartKey, JSON.stringify(this.items));
    this.updateCount();
  }


  private updateCount() {
    const count = this.items.reduce(
      (sum, item) => sum + item.quantity,
      0
    );
    this.cartCount$.next(count);
  }
  updateQuantity(itemId: number, quantity: number) {
    const cart = this.getItems();
    const item = cart.find(i => i.itemId === itemId);
  
    if (!item) return;
  
    item.quantity = Math.max(1, quantity);
  
    localStorage.setItem('cart', JSON.stringify(cart));
  }
  getItemsCount(): number {
    const items = this.getItems();
    return items.reduce((sum, i) => sum + i.quantity, 0);
  }
  
}
