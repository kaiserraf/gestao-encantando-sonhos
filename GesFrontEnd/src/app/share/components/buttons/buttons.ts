import { Component, Input } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-buttons',
  styleUrl: './buttons.css',
  templateUrl: './buttons.html',
})
export class Buttons {
  @Input() label: string = 'botão';
  @Input() disabled: boolean = false;
  @Input() type: 'button' | 'submit' = 'button';
}
