import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { ProductService } from '../../../../core/services/product.service';
import { ProductResponse } from '../../../../share/models/product.model';
import { CURRENCY_FORMATTER } from '../../../../share/utils/currency.utils';
import { LucideInfo } from '@lucide/angular'


const MAX_ITEMS_PER_PAGE = 20;

@Component({
  imports: [ LucideInfo ],
  selector: 'app-product-list-table',
  styleUrl: '../list-table.css',
  templateUrl: './product-list-table.html',
})
export class ProductListTable implements OnInit {
  private readonly productService = inject(ProductService);

  products = signal<ProductResponse[]>([]);
  currentPage = signal<number>(1);
  isLoading = signal<boolean>(false);
  loadError = signal<string | null>(null);

  totalPages = computed(() =>
    Math.max(1, Math.ceil(this.products().length / MAX_ITEMS_PER_PAGE))
  );

  visibleProducts = computed(() => {
    const startIndex = (this.currentPage() - 1) * MAX_ITEMS_PER_PAGE;
    return this.products().slice(startIndex, startIndex + MAX_ITEMS_PER_PAGE);
  });

  ngOnInit(): void {
    this.loadProducts();
  }

  /** Carrega todos os produtos cadastrados no estoque. */
  loadProducts(): void {
    this.isLoading.set(true);
    this.loadError.set(null);

    this.productService.getProducts().subscribe({
      next: (data) => {
        this.products.set(data);
        this.currentPage.set(1);
        this.isLoading.set(false);
      },
      error: () => {
        this.loadError.set('Não foi possível carregar os produtos.');
        this.isLoading.set(false);
      },
    });
  }

  /** Formata o valor de venda em BRL ou retorna '-' quando ausente. */
  formatPrice(value: number | null | undefined): string {
    if (value === null || value === undefined || Number.isNaN(value)) {
      return '-';
    }

    return CURRENCY_FORMATTER.format(value);
  }

  /** Placeholder para abertura da modal de informações completas do produto. */
  openInfo(_product: ProductResponse): void {}

  /** Avança para a próxima página respeitando o total de páginas. */
  nextPage(): void {
    if (this.currentPage() < this.totalPages()) {
      this.currentPage.update((page) => page + 1);
    }
  }

  /** Retorna para a página anterior quando disponível. */
  previousPage(): void {
    if (this.currentPage() > 1) {
      this.currentPage.update((page) => page - 1);
    }
  }
}
