import { Component, input } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-buttons',
  styleUrl: './buttons.css',
  templateUrl: './buttons.html',
})
export class Buttons {
  label = input<string>('botão');
  disabled = input<boolean>(false);
  type = input<'button' | 'submit'>('button');
}
