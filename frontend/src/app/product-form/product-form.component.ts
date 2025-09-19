import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';
import { ProductService } from '../shared/product.service';
import { Product } from '../../Models/Product';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';

@Component({
  selector: 'app-product-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, HttpClientModule, RouterModule],
  templateUrl: './product-form.component.html',
  styleUrls: ['./product-form.component.css']
})
export class ProductFormComponent {
  productForm: FormGroup;

  constructor(private fb: FormBuilder, private productService: ProductService, private router: Router) { 
    this.productForm = this.fb.group({
      name: ['', Validators.required],
      price: [0, [Validators.required, Validators.min(0.01)]],
      description: ['']
    });
  }

  onSubmit(): void {
    if (this.productForm.valid) {
      const newProduct: Product = this.productForm.value;
      
      this.productService.addProduct(newProduct).subscribe({
        next: (response) => {
          console.log('Product added successfully:', response);
          this.productForm.reset();
        },
        error: (error) => {
          console.error('Error adding product:', error);
        }
      });
    } else {
      console.error('Form is invalid');
    }

    this.router.navigate(['/product-listing']);
  }
  
  onCancel(): void {
    console.log('Cancel button clicked');
    this.router.navigate(['/product-listing']); // ✅ Now correctly uses the injected Router instance
  }
}
