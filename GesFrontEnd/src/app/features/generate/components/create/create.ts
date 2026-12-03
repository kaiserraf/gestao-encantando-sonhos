import { Component, inject, signal } from '@angular/core';
import { finalize, forkJoin, of, switchMap } from 'rxjs';
import { Buttons } from '../../../../share/components/buttons/buttons';
import { TicketForms } from '../ticket-forms/ticket-forms';
import { BuyerForms } from '../buyer-forms/buyer-forms';
import { BuyerService } from '../../../../core/services/buyer.service';
import { TicketService } from '../../../../core/services/ticket.service';
import { Buyer, BuyerResponse } from '../../../../share/models/buyer.model';
import { CreateTicketDto, Ticket, TicketResponse } from '../../../../share/models/ticket.model';

@Component({
  imports: [Buttons, BuyerForms, TicketForms],
  selector: 'app-create',
  styleUrl: './create.css',
  templateUrl: './create.html',
})
export class Create {
  private readonly buyerService = inject(BuyerService);
  private readonly ticketService = inject(TicketService);

  buyerName = signal<string>('');
  buyerPhone = signal<string>('');
  employeeId = signal<number | null>(null);

  createDependentsCheckBox = signal<boolean>(false);
  dependentNames = signal<string[]>([]);

  createTicketCheckBox = signal<boolean>(false);
  tickets = signal<Ticket[]>([]);

  isSubmitting = signal<boolean>(false);
  errorMessage = signal<string | null>(null);
  successMessage = signal<string | null>(null);

  checkboxMark(): void {
    this.createTicketCheckBox.update((checked) => !checked);
  }

  onSubmit(): void {
    if (this.isSubmitting()) {
      return;
    }

    this.errorMessage.set(null);
    this.successMessage.set(null);

    const name = this.buyerName().trim();
    const phone = this.buyerPhone().trim();
    const empId = this.employeeId();

    if (!name) {
      this.errorMessage.set('Por favor, preencha o nome do comprador.');
      return;
    }

    if (!phone) {
      this.errorMessage.set('Por favor, preencha o telefone do comprador.');
      return;
    }

    if (empId === null || Number.isNaN(empId)) {
      this.errorMessage.set('Por favor, selecione o voluntário responsável.');
      return;
    }

    const trimmedDependents = this.dependentNames().map((dep) => dep.trim());
    if (
      this.createDependentsCheckBox() &&
      (trimmedDependents.length === 0 || trimmedDependents.some((dep) => !dep))
    ) {
      this.errorMessage.set(
        'Por favor, preencha o nome de todos os dependentes ou desmarque a opção "Cadastrar Dependentes".'
      );
      return;
    }

    const selectedTickets = this.tickets().filter((t) => t.quantity > 0);
    if (this.createTicketCheckBox() && selectedTickets.length === 0) {
      this.errorMessage.set(
        'Selecione ao menos um ingresso ou desmarque a opção "Cadastrar Ingressos".'
      );
      return;
    }

    this.isSubmitting.set(true);

    this.buyerService
      .postBuyers({
        name,
        phone,
        employeeId: empId,
      })
      .pipe(
        switchMap((createdBuyer) => {
          const dependents$ =
            this.createDependentsCheckBox() && trimmedDependents.length > 0
              ? this.buyerService.postBuyersBatch(
                  trimmedDependents.map(
                    (depName): Buyer => ({
                      name: depName,
                      phone,
                      employeeId: empId,
                      leadBuyerId: createdBuyer.id,
                    })
                  )
                )
              : of<BuyerResponse[]>([]);

          let tickets$ = of<TicketResponse[]>([]);
          if (this.createTicketCheckBox() && selectedTickets.length > 0) {
            const payload: CreateTicketDto[] = [];
            for (const item of selectedTickets) {
              for (let i = 0; i < item.quantity; i++) {
                payload.push({
                  cleared: false,
                  mealId: item.mealId,
                  buyerId: createdBuyer.id,
                });
              }
            }
            tickets$ = this.ticketService.createTicketsBatch(payload);
          }

          return forkJoin({ dependents: dependents$, tickets: tickets$ });
        }),
        finalize(() => this.isSubmitting.set(false))
      )
      .subscribe({
        next: ({ dependents, tickets }) => {
          this.successMessage.set(
            this.buildSuccessMessage(dependents.length, tickets.length)
          );
          this.resetForm();
        },
        error: (err) => {
          const detail =
            typeof err?.error === 'string'
              ? err.error
              : err?.error?.message || err?.message || 'Erro ao enviar dados para o servidor.';
          this.errorMessage.set(`Falha ao cadastrar: ${detail}`);
        },
      });
  }

  private buildSuccessMessage(dependentsCount: number, ticketsCount: number): string {
    if (dependentsCount > 0 && ticketsCount > 0) {
      return `Comprador, ${dependentsCount} dependente(s) e ${ticketsCount} ingresso(s) cadastrados com sucesso!`;
    }
    if (dependentsCount > 0) {
      return `Comprador e ${dependentsCount} dependente(s) cadastrados com sucesso!`;
    }
    if (ticketsCount > 0) {
      return `Comprador e ${ticketsCount} ingresso(s) cadastrados com sucesso!`;
    }
    return 'Comprador cadastrado com sucesso!';
  }

  private resetForm(): void {
    this.buyerName.set('');
    this.buyerPhone.set('');
    this.employeeId.set(null);
    this.createDependentsCheckBox.set(false);
    this.dependentNames.set([]);
    this.createTicketCheckBox.set(false);
    this.tickets.update((list) => list.map((item) => ({ ...item, quantity: 0 })));
  }
}
