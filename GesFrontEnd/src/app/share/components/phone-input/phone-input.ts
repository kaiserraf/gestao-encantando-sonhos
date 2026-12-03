import { Component, computed, model } from '@angular/core';
import { extractPhoneDigits, formatPhone } from '../../utils/phone.utils';

@Component({
  imports: [],
  selector: 'app-phone-input',
  styleUrl: './phone-input.css',
  templateUrl: './phone-input.html',
})
export class PhoneInput {
  value = model<string>('');
  formattedValue = computed(() => formatPhone(this.value()));

  onInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    const digits = extractPhoneDigits(input.value);
    input.value = formatPhone(digits);
    this.value.set(digits);
  }
}
