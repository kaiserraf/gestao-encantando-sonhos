import { Routes } from '@angular/router';

export const routes: Routes = [
    {
        path: '',
        loadComponent: () =>
            import('./features/home/pages/home/home').then((m) => m.Home),
    },
    {
        path: 'newSale',
        loadComponent: () =>
            import('./features/generate/pages/new-ticket-buyer/new-ticket-buyer').then(
                (m) => m.NewTicketBuyer
            ),
    },
    {
        path: 'buyers',
        loadComponent: () =>
            import('./features/lists/pages/list-buyers/list-buyers').then(
                (m) => m.ListBuyers
            ),
    },
    {
        path: 'tickets',
        loadComponent: () =>
            import('./features/lists/pages/list-ticket/list-ticket').then(
                (m) => m.ListTicket
            ),
    }
];
