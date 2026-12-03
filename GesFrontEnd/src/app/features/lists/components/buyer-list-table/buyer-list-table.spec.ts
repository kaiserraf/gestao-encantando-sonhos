import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { BuyerListTable } from './buyer-list-table';
import { BuyerService } from '../../../../core/services/buyer.service';
import { EmployeeService } from '../../../../core/services/employee.service';

describe('BuyerListTable', () => {
  let fixture: ComponentFixture<BuyerListTable>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BuyerListTable],
      providers: [
        {
          provide: BuyerService,
          useValue: {
            getBuyers: () =>
              of([
                {
                  id: 1,
                  name: 'Maria Silva',
                  phone: '11988887777',
                  employeeId: 10,
                  leadBuyerId: null,
                },
              ]),
          },
        },
        {
          provide: EmployeeService,
          useValue: {
            getEmployees: () => of([{ id: 10, name: 'João Vendedor' }]),
          },
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(BuyerListTable);
    fixture.detectChanges();
  });

  it('deve exibir o telefone do comprador formatado como (XX) X XXXX-XXXX', () => {
    const cells = fixture.nativeElement.querySelectorAll('tbody td') as NodeListOf<HTMLTableCellElement>;
    expect(cells[1].textContent?.trim()).toBe('(11) 9 8888-7777');
  });
});
