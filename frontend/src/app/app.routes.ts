import { Routes } from '@angular/router';
import { ProductListingComponent } from './product-listing/product-listing.component';
import { ProductFormComponent } from './product-form/product-form.component';

export const routes: Routes = [
  { path: '', component: ProductListingComponent }, // Default route
  { path: 'product-listing', component: ProductListingComponent }, // Default route
  { path: 'product-form', component: ProductFormComponent } // Route for product form
];
