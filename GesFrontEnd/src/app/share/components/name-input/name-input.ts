import { Component, input, model } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-name-input',
  styleUrl: './name-input.css',
  templateUrl: './name-input.html',
})
export class NameInput {
  label = input<string>('Nome');
  value = model<string>('');

  onInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.value.set(input.value);
  }
}
