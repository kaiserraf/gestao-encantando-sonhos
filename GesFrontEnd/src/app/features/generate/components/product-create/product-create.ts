import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { LucideX } from '@lucide/angular';
import { CategoryService } from '../../../../core/services/category.service';
import { ProductService } from '../../../../core/services/product.service';
import { Buttons } from '../../../../share/components/buttons/buttons';
import { NameInput } from '../../../../share/components/name-input/name-input';
import { Category } from '../../../../share/models/category.model';
import { CreateProductDto, ProductDisplayUnit } from '../../../../share/models/product.model';
import {
  extractConversionFactorDigits,
  formatConversionFactorInput,
  parseConversionFactorDigits,
} from '../../../../share/utils/conversion-factor.utils';
import {
  extractCurrencyDigits,
  formatCurrencyInput,
  parseCurrencyDigitsToReais,
} from '../../../../share/utils/currency.utils';

// Opções estáticas de exemplo para tipo de unidade; podem ser ajustadas posteriormente.
const UNIT_TYPE_OPTIONS: readonly string[] = [
  'Unidade',
  'Pacote',
  'Caixa',
  'Fardo',
  'Garrafa',
  'Lata',
  'Saco',
  'Quilograma',
  'Litro',
];

const DISPLAY_UNIT_OPTIONS: readonly ProductDisplayUnit[] = ['kg', 'g', 'ml', 'L', 'UN'];
const CONVERSION_FACTOR_PLACEHOLDER = '000000,0';
const SALE_VALUE_PLACEHOLDER = 'R$XX,XX';

@Component({
  imports: [Buttons, LucideX, NameInput],
  selector: 'app-product-create',
  styleUrl: './product-create.css',
  templateUrl: './product-create.html',
})
export class ProductCreate implements OnInit {
  private readonly categoryService = inject(CategoryService);
  private readonly productService = inject(ProductService);

  readonly unitTypeOptions = UNIT_TYPE_OPTIONS;
  readonly displayUnitOptions = DISPLAY_UNIT_OPTIONS;
  readonly conversionFactorPlaceholder = CONVERSION_FACTOR_PLACEHOLDER;
  readonly saleValuePlaceholder = SALE_VALUE_PLACEHOLDER;

  name = signal<string>('');
  selectedCategories = signal<string[]>([]);
  unitType = signal<string>('');
  unitExibe = signal<ProductDisplayUnit | ''>('');
  conversionFactorDigits = signal<string>('');
  formattedConversionFactor = computed(() =>
    formatConversionFactorInput(this.conversionFactorDigits())
  );
  saleValueDigits = signal<string>('');
  formattedSaleValue = computed(() => formatCurrencyInput(this.saleValueDigits()));

  categories = signal<Category[]>([]);
  isLoading = signal<boolean>(false);
  loadError = signal<string | null>(null);
  availableCategories = computed(() =>
    this.categories().filter((cat) => !this.selectedCategories().includes(cat.name))
  );

  isSubmitting = signal<boolean>(false);
  errorMessage = signal<string | null>(null);
  successMessage = signal<string | null>(null);

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.isLoading.set(true);
    this.loadError.set(null);

    this.categoryService.getCategories().subscribe({
      next: (data) => {
        this.categories.set(data);
        this.isLoading.set(false);
      },
      error: () => {
        this.loadError.set('Não foi possível carregar as categorias.');
        this.isLoading.set(false);
      },
    });
  }

  onCategorySelect(event: Event): void {
    const select = event.target as HTMLSelectElement;
    const value = select.value;
    if (!value) {
      return;
    }

    if (!this.selectedCategories().includes(value)) {
      this.selectedCategories.update((list) => [...list, value]);
    }
    select.value = '';
  }

  removeCategory(categoryName: string): void {
    this.selectedCategories.update((list) => list.filter((item) => item !== categoryName));
  }

  onUnitTypeChange(event: Event): void {
    const select = event.target as HTMLSelectElement;
    this.unitType.set(select.value);
  }

  onUnitExibeChange(event: Event): void {
    const select = event.target as HTMLSelectElement;
    this.unitExibe.set(select.value as ProductDisplayUnit | '');
  }

  onConversionFactorInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    const digits = extractConversionFactorDigits(input.value);
    this.conversionFactorDigits.set(digits);
    input.value = formatConversionFactorInput(digits);
  }

  onSaleValueInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    const digits = extractCurrencyDigits(input.value);
    this.saleValueDigits.set(digits);
    input.value = formatCurrencyInput(digits);
  }

  onSubmit(event: Event): void {
    event.preventDefault();
    if (this.isSubmitting()) {
      return;
    }

    this.errorMessage.set(null);
    this.successMessage.set(null);

    const trimmedName = this.name().trim();
    if (!trimmedName) {
      this.errorMessage.set('Por favor, preencha o nome do produto.');
      return;
    }

    if (this.selectedCategories().length === 0) {
      this.errorMessage.set('Por favor, selecione ao menos uma categoria.');
      return;
    }

    const selectedUnitType = this.unitType();
    if (!selectedUnitType) {
      this.errorMessage.set('Por favor, selecione o tipo de unidade.');
      return;
    }

    const selectedUnitExibe = this.unitExibe();
    if (!selectedUnitExibe) {
      this.errorMessage.set('Por favor, selecione a unidade de exibição.');
      return;
    }

    const payload: CreateProductDto = {
      name: trimmedName,
      categories: this.selectedCategories(),
      unitType: selectedUnitType,
      unitExibe: selectedUnitExibe,
      conversionFactor: parseConversionFactorDigits(this.conversionFactorDigits()),
      saleValue: parseCurrencyDigitsToReais(this.saleValueDigits()),
    };

    this.isSubmitting.set(true);

    this.productService
      .createProduct(payload)
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: () => {
          this.successMessage.set('Produto cadastrado com sucesso!');
          this.resetForm();
        },
        error: (err) => {
          const detail =
            typeof err?.error === 'string'
              ? err.error
              : err?.error?.message || err?.message || 'Erro ao enviar dados para o servidor.';
          this.errorMessage.set(`Falha ao cadastrar produto: ${detail}`);
        },
      });
  }

  private resetForm(): void {
    this.name.set('');
    this.selectedCategories.set([]);
    this.unitType.set('');
    this.unitExibe.set('');
    this.conversionFactorDigits.set('');
    this.saleValueDigits.set('');
  }
}
