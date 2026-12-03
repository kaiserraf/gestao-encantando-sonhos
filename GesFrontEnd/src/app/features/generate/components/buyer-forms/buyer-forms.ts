import { Component, model } from '@angular/core';
import { LucideTrash2 } from '@lucide/angular';
import { Buttons } from '../../../../share/components/buttons/buttons';
import { NameInput } from '../../../../share/components/name-input/name-input';
import { PhoneInput } from '../../../../share/components/phone-input/phone-input';
import { BuyerDropdown } from '../../../../share/components/buyer-dropdown/buyer-dropdown';

@Component({
  imports: [Buttons, LucideTrash2, NameInput, PhoneInput, BuyerDropdown],
  selector: 'app-buyer-forms',
  styleUrl: './buyer-forms.css',
  templateUrl: './buyer-forms.html',
})
export class BuyerForms {
  name = model<string>('');
  phone = model<string>('');
  employeeId = model<number | null>(null);
  createDependents = model<boolean>(false);
  dependentNames = model<string[]>([]);

  toggleCreateDependents(): void {
    const next = !this.createDependents();
    this.createDependents.set(next);

    if (next) {
      if (this.dependentNames().length === 0) {
        this.dependentNames.set(['']);
      }
      return;
    }

    this.dependentNames.set([]);
  }

  addDependent(): void {
    this.dependentNames.update((list) => [...list, '']);
  }

  updateDependentName(index: number, value: string): void {
    this.dependentNames.update((list) =>
      list.map((item, i) => (i === index ? value : item))
    );
  }

  removeDependent(index: number): void {
    if (this.dependentNames().length <= 1) {
      return;
    }

    this.dependentNames.update((list) => list.filter((_, i) => i !== index));
  }
}
