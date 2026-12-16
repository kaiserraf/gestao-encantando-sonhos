import { Component } from '@angular/core';
import { Sidebar } from '../../../../core/layout/sidebar/sidebar';
import { ProductCreate } from '../../components/product-create/product-create';

@Component({
  imports: [ProductCreate, Sidebar],
  selector: 'app-new-product',
  styleUrl: './new-product.css',
  templateUrl: './new-product.html',
})
export class NewProduct {}
