import { ComponentFixture, TestBed } from '@angular/core/testing';
import { PhoneInput } from './phone-input';

describe('PhoneInput', () => {
  let fixture: ComponentFixture<PhoneInput>;
  let component: PhoneInput;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PhoneInput],
    }).compileComponents();

    fixture = TestBed.createComponent(PhoneInput);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('deve formatar o valor digitado como (XX) X XXXX-XXXX e armazenar apenas os dígitos', () => {
    const input = fixture.nativeElement.querySelector('input') as HTMLInputElement;

    input.value = '11988887777';
    input.dispatchEvent(new Event('input'));
    fixture.detectChanges();

    expect(input.value).toBe('(11) 9 8888-7777');
    expect(component.value()).toBe('11988887777');
  });

  it('deve limitar a entrada ao máximo de 11 dígitos e remover caracteres inválidos', () => {
    const input = fixture.nativeElement.querySelector('input') as HTMLInputElement;

    input.value = '(11) 9abc8888-7777999';
    input.dispatchEvent(new Event('input'));
    fixture.detectChanges();

    expect(input.value).toBe('(11) 9 8888-7777');
    expect(component.value()).toBe('11988887777');
  });

  it('deve exibir o telefone formatado quando value for alterado externamente', () => {
    component.value.set('21977776666');
    fixture.detectChanges();

    const input = fixture.nativeElement.querySelector('input') as HTMLInputElement;
    expect(input.value).toBe('(21) 9 7777-6666');
  });
});
