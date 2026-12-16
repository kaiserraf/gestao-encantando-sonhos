import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { catchError, forkJoin, of } from 'rxjs';
import { DonationService } from '../../../../core/services/donation.service';
import { ProductService } from '../../../../core/services/product.service';
import { DonationListItem, DonationResponse } from '../../../../share/models/donation.model';
import { ProductResponse } from '../../../../share/models/product.model';
import { CURRENCY_FORMATTER } from '../../../../share/utils/currency.utils';
import { LucideInfo } from '@lucide/angular'


const MAX_ITEMS_PER_PAGE = 20;

@Component({
  imports: [ LucideInfo ],
  selector: 'app-donation-list-table',
  styleUrl: '../list-table.css',
  templateUrl: './donation-list-table.html',
})
export class DonationListTable implements OnInit {
  private readonly donationService = inject(DonationService);
  private readonly productService = inject(ProductService);

  donations = signal<DonationListItem[]>([]);
  currentPage = signal<number>(1);
  isLoading = signal<boolean>(false);
  loadError = signal<string | null>(null);

  totalPages = computed(() =>
    Math.max(1, Math.ceil(this.donations().length / MAX_ITEMS_PER_PAGE))
  );

  visibleDonations = computed(() => {
    const startIndex = (this.currentPage() - 1) * MAX_ITEMS_PER_PAGE;
    return this.donations().slice(startIndex, startIndex + MAX_ITEMS_PER_PAGE);
  });

  ngOnInit(): void {
    this.loadDonations();
  }

  /** Carrega as doações e resolve o nome de cada produto. */
  loadDonations(): void {
    this.isLoading.set(true);
    this.loadError.set(null);

    forkJoin({
      donations: this.donationService.getDonations(),
      products: this.productService
        .getProducts()
        .pipe(catchError(() => of([] as ProductResponse[]))),
    }).subscribe({
      next: ({ donations, products }) => {
        const productMap = new Map<number, string>(
          products.map((product) => [product.id, product.name])
        );

        const mappedDonations: DonationListItem[] = donations.map((donation: DonationResponse) => ({
          id: donation.id,
          productName: productMap.get(donation.productId) ?? `#${donation.productId}`,
          quantityAdded: donation.quantityAdded,
          buyValue: donation.buyValue ?? null,
          origin: donation.origin?.trim() ? donation.origin : null,
          donationDate: donation.donationDate,
        }));

        this.donations.set(mappedDonations);
        this.currentPage.set(1);
        this.isLoading.set(false);
      },
      error: () => {
        this.loadError.set('Não foi possível carregar as doações.');
        this.isLoading.set(false);
      },
    });
  }

  /** Formata um valor monetário em BRL ou retorna '-' quando ausente. */
  formatCurrency(value: number | null | undefined): string {
    if (value === null || value === undefined || Number.isNaN(value)) {
      return '-';
    }

    return CURRENCY_FORMATTER.format(value);
  }

  /** Placeholder para abertura da modal de informações completas da doação. */
  openInfo(_donation: DonationListItem): void {}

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
