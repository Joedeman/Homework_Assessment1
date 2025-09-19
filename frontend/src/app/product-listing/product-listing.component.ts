import { Component, ViewChild, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ProductService } from '../shared/product.service';
import { Product } from '../../Models/Product';

@Component({
  selector: 'app-product-listing',
  standalone: true,
  templateUrl: './product-listing.component.html',
  styleUrls: ['./product-listing.component.css'],
  imports: [CommonModule, FormsModule]
})
export class ProductListingComponent {
  @ViewChild('editForm') editForm!: ElementRef; // Reference to the edit form

  products: Product[] = [];
  selectedProduct: Product | null = null;

  constructor(private productService: ProductService) {}

  ngOnInit() {
    this.loadProducts();
  }

  loadProducts() {
    this.productService.getProducts().subscribe((data: Product[]) => {
      this.products = data.sort((a, b) => b.id - a.id);
    });
  }

  toggleEdit(product: Product) {
    this.selectedProduct = { ...product }; // Clone to avoid modifying the original
    this.scrollToEditForm(); // Scroll to the edit form
  }

  scrollToEditForm() {
    // Use setTimeout to ensure the form is rendered before scrolling
    setTimeout(() => {
      if (this.editForm) {
        this.editForm.nativeElement.scrollIntoView({ behavior: 'smooth', block: 'start' });
      }
    }, 0);
  }

  saveProduct() {
    if (this.selectedProduct) {
      this.productService.updateProduct(this.selectedProduct).subscribe(() => {
        this.loadProducts();
        this.selectedProduct = null; // Close form
      });
    }
  }

  deleteProduct(productId: number) {
    if (confirm('Are you sure you want to delete this product?')) {
      this.productService.deleteProduct(productId).subscribe(() => {
        this.products = this.products.filter(p => p.id !== productId);
      });
    }
  }
}