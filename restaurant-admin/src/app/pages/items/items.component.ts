import { Component, OnInit, ChangeDetectorRef, ViewChild, ElementRef } from '@angular/core';
import { Item } from '../../models/item';
import { ItemService } from '../../../services/item.service';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormsModule, Validators } from '@angular/forms';
import { ReactiveFormsModule } from '@angular/forms';
import { Category } from '../../models/category';
import { CategoryService } from '../../../services/category.service';

@Component({
  selector: 'app-items',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './items.component.html',
  styleUrls: ['./items.component.css']
})
export class ItemsComponent implements OnInit {
  items: Item[] = [];
  categories: Category[] = [];
  addItemForm!: FormGroup;
  selectedFiles: File[] = [];
  public baseUrl = 'https://localhost:7141';
  tableVisible = true;
  editingItem: Item | null = null;

  @ViewChild('addBox') addBox!: ElementRef;

  constructor(
    public itemService: ItemService,
    private fb: FormBuilder,
    private cdr: ChangeDetectorRef,
    private categoryService: CategoryService
  ) {}

  ngOnInit(): void {
    this.loadItems();
    this.loadCategories();

    this.addItemForm = this.fb.group({
      nameEn: ['', Validators.required],
      nameAr: ['', Validators.required],
      descriptionEn: [''],
      descriptionAr: [''],
      price: [0, Validators.required],
      categoryId: [1, Validators.required],
      isMeal: [false],
      isAvailable: [true]
    });
  }

  loadItems() {
    this.itemService.getAll().subscribe(res => {
      this.items = res;
    });
  }

  loadCategories() {
    this.categoryService.getAll().subscribe(res => {
      this.categories = res;
    });
  }

  scrollToAddBox() {
    const addBox = document.querySelector('.add-item-box');
    addBox?.scrollIntoView({ behavior: 'smooth', block: 'start' });
  }

  toggleTable() {
    this.tableVisible = !this.tableVisible;
  }

  onFilesSelected(event: any) {
    this.selectedFiles = Array.from(event.target.files);
  }

  addItem() {
    if (this.addItemForm.invalid) return;

    const v = this.addItemForm.value;
    const formData = new FormData();

    formData.append('NameEn', v.nameEn ?? '');
    formData.append('NameAr', v.nameAr ?? '');
    formData.append('DescriptionEn', v.descriptionEn ?? '');
    formData.append('DescriptionAr', v.descriptionAr ?? '');
    formData.append('Price', (v.price ?? 0).toString());
    formData.append('CategoryId', (v.categoryId ?? 1).toString());
    formData.append('IsMeal', v.isMeal ? 'true' : 'false');
    formData.append('IsAvailable', v.isAvailable ? 'true' : 'false');

    if (this.selectedFiles?.length) {
      this.selectedFiles.forEach(file => formData.append('Images', file));
    }

    this.itemService.create(formData).subscribe({
      next: item => {
        
        const categoryObj = this.categories.find(c => c.id === item.categoryId);
        this.items.unshift({ ...item, categoryName: categoryObj?.nameEn });

        
        this.addItemForm.reset({
          nameEn: '',
          nameAr: '',
          descriptionEn: '',
          descriptionAr: '',
          price: 0,
          categoryId: 1,
          isMeal: false,
          isAvailable: true
        });
        this.selectedFiles = [];
      },
      error: err => {
        console.error('API ERROR:', err);
      }
    });
  }

  editItem(item: Item) {
    this.editingItem = item;
    this.addItemForm.patchValue({
      nameEn: item.nameEn,
      nameAr: item.nameAr,
      descriptionEn: item.descriptionEn,
      descriptionAr: item.descriptionAr,
      price: item.price,
      categoryId: item.categoryId,
      isMeal: item.isMeal,
      isAvailable: item.isAvailable
    });
    this.scrollToAddBox();
  }

  saveItem() {
    if (!this.editingItem) return this.addItem();
    if (this.addItemForm.invalid) return;

    const value = this.addItemForm.value;

    const updateData: any = {
      nameEn: value.nameEn || '',
      nameAr: value.nameAr || '',
      descriptionEn: value.descriptionEn || '',
      descriptionAr: value.descriptionAr || '',
      price: value.price ?? 0,
      categoryId: value.categoryId ?? 1,
      isMeal: value.isMeal ?? false,
      isAvailable: value.isAvailable ?? true,
      Images: this.selectedFiles
    };

    const formData = new FormData();
    Object.keys(updateData).forEach(key => {
      if (key === 'Images') {
        this.selectedFiles.forEach(file => formData.append('Images', file));
      } else {
        formData.append(key, updateData[key].toString());
      }
    });

    this.itemService.update(this.editingItem.id, formData).subscribe({
      next: updatedItem => {
      
        const index = this.items.findIndex(i => i.id === this.editingItem!.id);
        if (index > -1) {
      
          const categoryObj = this.categories.find(c => c.id === updatedItem.categoryId);
          this.items[index] = {
            ...updatedItem,
            categoryName: categoryObj?.nameEn 
          };
        }
    
        
        this.addItemForm.reset({ price: 0, categoryId: 1, isMeal: false, isAvailable: true });
        this.selectedFiles = [];
        this.editingItem = null;
    
        this.cdr.detectChanges(); 
      },
      error: err => {
        console.error(err);
        alert('Failed to update the item.');
      }
    });
    
  }

  cancelEdit() {
    this.addItemForm.reset({ price:0, categoryId:1, isMeal:false, isAvailable:true });
    this.selectedFiles = [];
    this.editingItem = null;
  }

  deleteItem(id: number) {
    const confirmed = window.confirm("Are you sure you want to delete this item?");
    if (!confirmed) return;

    this.itemService.delete(id).subscribe(() => {
      this.items = this.items.filter(item => item.id !== id);
      this.cdr.detectChanges();
    }, error => {
      console.error("Failed to delete item", error);
      alert("Failed to delete the item.");
    });
  }

  trackById(index: number, item: Item) {
    return item.id;
  }
}
