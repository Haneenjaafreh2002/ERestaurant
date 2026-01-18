import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CategoryService } from '../../../services/category.service';
import { Category } from '../../models/category';
import { enviroment } from '../../enviroments/enviroment';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-admin-categories',
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './categories.component.html',
  styleUrls: ['./categories.component.css']
})
export class CategoriesComponent implements OnInit {

  categories: Category[] = [];
  editingCategory: Category | null = null;
  showForm = false;
  tableVisible = true;
  selectedFile: File | null = null;
  enviroment = enviroment;

  constructor(
    private categoryService: CategoryService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories() {
    this.categoryService.getAll().subscribe(res => {
      this.categories = res;
      this.cdr.detectChanges();
    });
  }

  addNew() {
    this.editingCategory = {
      id: 0,
      nameEn: '',
      nameAr: '',
      isActive: true
    } as Category;
    this.selectedFile = null;
    this.showForm = true;
    this.cdr.detectChanges();
  }

  showAddForm() {
    this.addNew();
    this.showForm = true;
    setTimeout(() => {
      const formElement = document.querySelector('.card');
      if (formElement) {
        formElement.scrollIntoView({ behavior: 'smooth', block: 'start' });
      }
    }, 50);
  }
  

  edit(category: Category) {
    this.editingCategory = { ...category };
    this.selectedFile = null;
    this.showForm = true;
  
   
    setTimeout(() => {
      const formElement = document.querySelector('.card');
      if (formElement) {
        formElement.scrollIntoView({ behavior: 'smooth', block: 'start' });
      }
    }, 50);
  }
  

  save() {
    if (!this.editingCategory) return;

    if (this.selectedFile) {
      const formData = new FormData();
      formData.append('file', this.selectedFile);

      this.categoryService.uploadImage(formData).subscribe(res => {
        this.editingCategory!.imageUrl = res.imageUrl;
        this.saveCategory();
        this.cdr.detectChanges();
      });
    } else {
      this.saveCategory();
      this.cdr.detectChanges();
    }
  }

  private saveCategory() {
    if (!this.editingCategory) return;

    if (this.editingCategory.id === 0) {
      this.categoryService.create(this.editingCategory).subscribe(() => {
        this.loadCategories();
        this.cancel();
      });
    } else {
      this.categoryService.update(this.editingCategory).subscribe(() => {
        this.loadCategories();
        this.cancel();
        this.cdr.detectChanges();
      });
    }
  }

  delete(id: number) {
    if (!confirm('Are you sure?')) return;

    this.categoryService.delete(id).subscribe(() => {
      this.loadCategories();
      this.cdr.detectChanges();
    });
  }

  cancel() {
    this.showForm = false;
    this.editingCategory = null;
    this.selectedFile = null;
  }

  onFileSelected(event: any) {
    this.selectedFile = event.target.files[0];
    if (this.selectedFile) {
      const reader = new FileReader();
      reader.onload = (e: any) => {
        this.editingCategory!.imageUrl = e.target.result;
      };
      reader.readAsDataURL(this.selectedFile);
    }
  }
}
