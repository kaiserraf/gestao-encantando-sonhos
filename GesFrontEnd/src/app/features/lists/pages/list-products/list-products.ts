import { Component } from '@angular/core';
import { Sidebar } from '../../../../core/layout/sidebar/sidebar';
import { ProductListTable } from '../../components/product-list-table/product-list-table';

@Component({
  imports: [Sidebar, ProductListTable],
  selector: 'app-list-products',
  styleUrl: './list-products.css',
  templateUrl: './list-products.html',
})
export class ListProducts {}
