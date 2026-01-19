import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { ItemService } from '../../../services/item.service';
import { CartService } from '../../../services/cart.service';
import { AuthService } from '../../../services/auth.service';
import { enviroment } from '../../enviroments/enviroment';
import { Item } from '../../models/item.model';
import { Location } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-menu-page',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './menu-page.html',
  styleUrls: ['./menu-page.css']
})
export class MenuPage implements OnInit {

  items: Item[] = [];
  cacheBuster = Date.now();
  environment = enviroment;
  selectedCategoryId: number | null = null;
  selectedCategoryName: string = '';
  cartCount = 0;

  constructor(
    private route: ActivatedRoute,
    private itemService: ItemService,
    private cartService: CartService,
    private authService: AuthService,
    private cdr: ChangeDetectorRef,
    private location: Location,
    private router: Router  
  ) {}

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      const categoryId = Number(params.get('id')); 
      if (!categoryId) return;
  
      this.selectedCategoryId = categoryId;
  

      localStorage.setItem('lastCategoryId', categoryId.toString());
  

      this.itemService.getCategoryById(categoryId).subscribe({
        next: cat => {
          console.log('Category API result:', cat); 
          
          this.selectedCategoryName = cat?.nameEn || cat?.name || cat?.nameAr || 'Category';
          this.cdr.detectChanges(); 
        },
        error: err => {
          console.error('Category API error:', err);
          this.selectedCategoryName = 'Category'; 
        }
      });
      
  
    
      const cached = localStorage.getItem(`items_${categoryId}`);
      if (cached) {
        this.items = JSON.parse(cached);
        this.cdr.detectChanges();
      }
  
     
      this.itemService.getByCategory(categoryId).subscribe({
        next: res => {
          this.items = res ?? [];
          localStorage.setItem(`items_${categoryId}`, JSON.stringify(this.items));
          this.cdr.detectChanges(); 
        },
        error: err => {
          console.error(err);
          this.items = [];
          this.cdr.detectChanges(); 
        }
      });
    });
  }

  getImg(item: Item): string {
    if (!item?.imageUrls?.length || !item.imageUrls[0]) {
      return 'https://via.placeholder.com/400';
    }
    const img = item.imageUrls[0];
    return img.startsWith('http')
      ? img
      : `${this.environment.baseUrl.replace(/\/$/, '')}/${img.replace(/^\//, '')}`;
  }
  

  increase(item: Item) {
    item.quantity = (item.quantity || 1) + 1;
  }

  decrease(item: Item) {
    item.quantity = Math.max(1, (item.quantity || 1) - 1);
  }

  addToCart(item: Item) {
    if (!this.authService.isLoggedIn()) return;
  
    const cartItem = {
      itemId: item.id,
      nameAr: item.nameAr,
      nameEn: item.nameEn,
      price: item.price,
      quantity: item.quantity || 1,
      image: item.imageUrls?.[0]
    };
  
    this.cartService.addItem(cartItem);
  

    this.cartCount = this.cartService.getItemsCount();
  }
  
  goBack(): void {
    this.location.back();
  }
  goToCart(): void {
    this.router.navigate(['/cart']);
  }
  
}
