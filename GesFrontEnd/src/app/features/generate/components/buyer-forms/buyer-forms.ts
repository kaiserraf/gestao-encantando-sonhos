import { Component, model } from '@angular/core';
import { NameInput } from '../../../../share/components/name-input/name-input';
import { PhoneInput } from '../../../../share/components/phone-input/phone-input';
import { BuyerDropdown } from '../../../../share/components/buyer-dropdown/buyer-dropdown';

@Component({
  imports: [NameInput, PhoneInput, BuyerDropdown],
  selector: 'app-buyer-forms',
  styleUrl: './buyer-forms.css',
  templateUrl: './buyer-forms.html',
})
export class BuyerForms {
  name = model<string>('');
  phone = model<string>('');
  employeeId = model<number | null>(null);
}
