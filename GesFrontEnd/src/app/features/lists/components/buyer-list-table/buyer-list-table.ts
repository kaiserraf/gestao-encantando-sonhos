import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { catchError, forkJoin, of } from 'rxjs';
import { BuyerService } from '../../../../core/services/buyer.service';
import { EmployeeService } from '../../../../core/services/employee.service';
import { Buttons } from '../../../../share/components/buttons/buttons';
import { BuyerListItem, BuyerResponse } from '../../../../share/models/buyer.model';
import { Employee } from '../../../../share/models/employee.model';
import { formatPhone } from '../../../../share/utils/phone.utils';
import { TicketListModal } from '../ticket-list-modal/ticket-list-modal';

const MAX_ITEMS_PER_PAGE = 20;

@Component({
  imports: [Buttons, TicketListModal],
  selector: 'app-buyer-list-table',
  styleUrl: '../list-table.css',
  templateUrl: './buyer-list-table.html',
})
export class BuyerListTable implements OnInit {
  private readonly buyerService = inject(BuyerService);
  private readonly employeeService = inject(EmployeeService);

  buyers = signal<BuyerListItem[]>([]);
  selectedBuyer = signal<BuyerListItem | null>(null);
  currentPage = signal<number>(1);
  isLoading = signal<boolean>(false);
  loadError = signal<string | null>(null);

  totalPages = computed(() => Math.max(1, Math.ceil(this.buyers().length / MAX_ITEMS_PER_PAGE)));

  visibleBuyers = computed(() => {
    const startIndex = (this.currentPage() - 1) * MAX_ITEMS_PER_PAGE;
    return this.buyers().slice(startIndex, startIndex + MAX_ITEMS_PER_PAGE);
  });

  ngOnInit(): void {
    this.loadBuyers();
  }

  /** Carrega os compradores e resolve nomes de vendedores e compradores líderes. */
  loadBuyers(): void {
    this.isLoading.set(true);
    this.loadError.set(null);

    forkJoin({
      buyers: this.buyerService.getBuyers(),
      employees: this.employeeService.getEmployees().pipe(catchError(() => of([] as Employee[]))),
    }).subscribe({
      next: ({ buyers, employees }) => {
        const employeeMap = new Map<number, string>(
          employees.map((employee) => [employee.id, employee.name]),
        );
        const buyerMap = new Map<number, string>(buyers.map((buyer) => [buyer.id, buyer.name]));

        const mappedBuyers: BuyerListItem[] = buyers.map((buyer: BuyerResponse) => ({
          id: buyer.id,
          name: buyer.name,
          phone: formatPhone(buyer.phone),
          employeeName: employeeMap.get(buyer.employeeId) ?? `#${buyer.employeeId}`,
          leadBuyerId: buyer.leadBuyerId ?? null,
          leadBuyerName:
            buyer.leadBuyerId != null
              ? (buyerMap.get(buyer.leadBuyerId) ?? `#${buyer.leadBuyerId}`)
              : null,
        }));

        this.buyers.set(mappedBuyers);
        this.currentPage.set(1);
        this.isLoading.set(false);
      },
      error: () => {
        this.loadError.set('Não foi possível carregar os compradores.');
        this.isLoading.set(false);
      },
    });
  }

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

  /** Abre a modal com os ingressos do comprador selecionado. */
  openTicketsModal(buyer: BuyerListItem): void {
    this.selectedBuyer.set(buyer);
  }

  /** Fecha a modal de ingressos do comprador. */
  closeTicketsModal(): void {
    this.selectedBuyer.set(null);
  }
}
