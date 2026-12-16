import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { DonationService } from '../../../../core/services/donation.service';
import { ProductService } from '../../../../core/services/product.service';
import { Buttons } from '../../../../share/components/buttons/buttons';
import { NameInput } from '../../../../share/components/name-input/name-input';
import { CreateDonationDto } from '../../../../share/models/donation.model';
import { ProductResponse } from '../../../../share/models/product.model';
import {
  extractCurrencyDigits,
  formatCurrencyInput,
  parseCurrencyDigitsToReais,
} from '../../../../share/utils/currency.utils';

const BUY_VALUE_PLACEHOLDER = 'R$XX,XX';
const MAX_QUANTITY_DIGITS = 9;

@Component({
  imports: [Buttons, NameInput],
  selector: 'app-donation-create',
  styleUrl: './donation-create.css',
  templateUrl: './donation-create.html',
})
export class DonationCreate implements OnInit {
  private readonly productService = inject(ProductService);
  private readonly donationService = inject(DonationService);

  readonly buyValuePlaceholder = BUY_VALUE_PLACEHOLDER;

  productId = signal<number | null>(null);
  quantityInput = signal<string>('');
  buyValueDigits = signal<string>('');
  formattedBuyValue = computed(() => formatCurrencyInput(this.buyValueDigits()));
  origin = signal<string>('');

  products = signal<ProductResponse[]>([]);
  isLoading = signal<boolean>(false);
  loadError = signal<string | null>(null);

  isSubmitting = signal<boolean>(false);
  errorMessage = signal<string | null>(null);
  successMessage = signal<string | null>(null);

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.isLoading.set(true);
    this.loadError.set(null);

    this.productService.getProducts().subscribe({
      next: (data) => {
        this.products.set(data);
        this.isLoading.set(false);
      },
      error: () => {
        this.loadError.set('Não foi possível carregar os produtos.');
        this.isLoading.set(false);
      },
    });
  }

  onProductChange(event: Event): void {
    const select = event.target as HTMLSelectElement;
    const raw = select.value;
    this.productId.set(raw === '' ? null : Number(raw));
  }

  onQuantityInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    const digits = input.value.replace(/\D/g, '').slice(0, MAX_QUANTITY_DIGITS);
    input.value = digits;
    this.quantityInput.set(digits);
  }

  onBuyValueInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    const digits = extractCurrencyDigits(input.value);
    this.buyValueDigits.set(digits);
    input.value = formatCurrencyInput(digits);
  }

  onSubmit(event: Event): void {
    event.preventDefault();
    if (this.isSubmitting()) {
      return;
    }

    this.errorMessage.set(null);
    this.successMessage.set(null);

    const selectedProductId = this.productId();
    if (selectedProductId === null || Number.isNaN(selectedProductId)) {
      this.errorMessage.set('Por favor, selecione um produto.');
      return;
    }

    const quantityAdded = Number(this.quantityInput());
    if (!this.quantityInput() || !Number.isInteger(quantityAdded) || quantityAdded <= 0) {
      this.errorMessage.set('Por favor, informe uma quantidade inteira maior que zero.');
      return;
    }

    const trimmedOrigin = this.origin().trim();
    if (!trimmedOrigin) {
      this.errorMessage.set('Por favor, informe a origem da doação.');
      return;
    }

    const payload: CreateDonationDto = {
      productId: selectedProductId,
      quantityAdded,
      buyValue: parseCurrencyDigitsToReais(this.buyValueDigits()),
      origin: trimmedOrigin,
    };

    this.isSubmitting.set(true);

    this.donationService
      .createDonation(payload)
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: () => {
          this.successMessage.set('Doação cadastrada com sucesso!');
          this.resetForm();
        },
        error: (err) => {
          const detail =
            typeof err?.error === 'string'
              ? err.error
              : err?.error?.message || err?.message || 'Erro ao enviar dados para o servidor.';
          this.errorMessage.set(`Falha ao cadastrar doação: ${detail}`);
        },
      });
  }

  private resetForm(): void {
    this.productId.set(null);
    this.quantityInput.set('');
    this.buyValueDigits.set('');
    this.origin.set('');
  }
}
