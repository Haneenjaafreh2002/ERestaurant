import { CommonModule } from '@angular/common';
import { Component, OnInit, ChangeDetectorRef, HostListener } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { CategoryService } from '../../../services/category-service';
import { Category } from '../../models/category';
import { AuthService } from '../../../services/auth.service';
import { enviroment } from '../../enviroments/enviroment';
import { ItemService } from '../../../services/item.service';
import { Item } from '../../models/item.model';

@Component({
  selector: 'app-restaurantpage',
  standalone: true,
  imports: [FormsModule, RouterModule, CommonModule],
  templateUrl: './restaurantpage.html',
  styleUrls: ['./restaurantpage.css'],
})
export class Restaurantpage implements OnInit {

  categories: Category[] = [];
  items: Item[] = [];
  selectedCategoryId: number | null = null;
  isShrunk = false;
  currentLang: 'en' | 'ar' = 'ar';
  environment = enviroment;
  userName: string | null = null;

  constructor(
    private categoryService: CategoryService,
    private itemService: ItemService,
    public auth: AuthService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadCategories();

    if (this.auth.isLoggedIn()) {
      this.userName = this.auth.getUserName();
    }

    
    const lastCategoryId = localStorage.getItem('lastCategoryId');
    if (lastCategoryId) {
      this.openCategory(Number(lastCategoryId));
    }
  }

  loadCategories() {
    this.categoryService.getCategories().subscribe(res => {
      this.categories = res.filter(c => c.isActive);
      this.cdr.detectChanges();
    });
  }

  openCategory(categoryId: number) {
    this.selectedCategoryId = categoryId;

   
    localStorage.setItem('lastCategoryId', categoryId.toString());

    this.loadItemsByCategory(categoryId);
  }

  loadItemsByCategory(categoryId: number) {
    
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
  }

  scrollToMenu() {
    document.getElementById('menu')?.scrollIntoView({ behavior: 'smooth' });
  }

  scrollToAbout() {
    document.getElementById('about')?.scrollIntoView({ behavior: 'smooth' });
  }

  scrollToContact() {
    document.getElementById('contact')?.scrollIntoView({ behavior: 'smooth' });
  }
  
  @HostListener('document:scroll', [])
  onScroll() {
    const scrollTop =
      document.documentElement.scrollTop || document.body.scrollTop;

    this.isShrunk = scrollTop > 50;
  }
}
