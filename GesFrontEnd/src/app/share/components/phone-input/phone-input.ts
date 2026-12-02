import { Component, model } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-phone-input',
  styleUrl: './phone-input.css',
  templateUrl: './phone-input.html',
})
export class PhoneInput {
  value = model<string>('');

  onInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.value.set(input.value);
  }
}
