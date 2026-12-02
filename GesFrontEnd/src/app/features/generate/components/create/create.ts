import { Component, inject, signal } from '@angular/core';
import { finalize, of, switchMap } from 'rxjs';
import { Buttons } from '../../../../share/components/buttons/buttons';
import { TicketForms } from '../ticket-forms/ticket-forms';
import { BuyerForms } from '../buyer-forms/buyer-forms';
import { BuyerService } from '../../../../core/services/buyerConnection';
import { TicketService } from '../../../../core/services/ticket.service';
import { CreateTicketDto, Ticket } from '../../../../share/models/ticket.model';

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
          if (!this.createTicketCheckBox() || selectedTickets.length === 0) {
            return of([]);
          }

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

          return this.ticketService.createTicketsBatch(payload);
        }),
        finalize(() => this.isSubmitting.set(false))
      )
      .subscribe({
        next: (createdTickets) => {
          const count = createdTickets.length;
          this.successMessage.set(
            count > 0
              ? `Comprador e ${count} ingresso(s) cadastrados com sucesso!`
              : 'Comprador cadastrado com sucesso!'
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

  private resetForm(): void {
    this.buyerName.set('');
    this.buyerPhone.set('');
    this.employeeId.set(null);
    this.createTicketCheckBox.set(false);
    this.tickets.update((list) => list.map((item) => ({ ...item, quantity: 0 })));
  }
}
