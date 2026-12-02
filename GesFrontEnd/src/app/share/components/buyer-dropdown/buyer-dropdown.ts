import { Component, OnInit, computed, inject, input, model, signal } from '@angular/core';
import { EmployeeService } from '../../../core/services/employee.service';
import { Employee, EmployeeOption } from '../../models/employee.model';

@Component({
  imports: [],
  selector: 'app-buyer-dropdown',
  styleUrl: './buyer-dropdown.css',
  templateUrl: './buyer-dropdown.html',
})
export class BuyerDropdown implements OnInit {
  private readonly employeeService = inject(EmployeeService);

  value = model<number | null>(null);
  options = input<EmployeeOption[] | null>(null);

  loadedOptions = signal<EmployeeOption[]>([]);
  isLoading = signal<boolean>(false);
  loadError = signal<string | null>(null);

  readonly resolvedOptions = computed(() => this.options() ?? this.loadedOptions());

  ngOnInit(): void {
    if (this.options() === null) {
      this.loadEmployees();
    }
  }

  loadEmployees(): void {
    this.isLoading.set(true);
    this.loadError.set(null);

    this.employeeService.getEmployees().subscribe({
      next: (employees: Employee[]) => {
        this.loadedOptions.set(employees);
        this.isLoading.set(false);
      },
      error: () => {
        this.loadError.set('Não foi possível carregar os voluntários.');
        this.isLoading.set(false);
      },
    });
  }

  onChange(event: Event): void {
    const select = event.target as HTMLSelectElement;
    const raw = select.value;
    this.value.set(raw === '' ? null : Number(raw));
  }
}
