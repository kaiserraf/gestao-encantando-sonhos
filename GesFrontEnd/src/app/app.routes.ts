import { Routes } from '@angular/router';

export const routes: Routes = [
    {
        path: '',
        loadComponent: () =>
            import('./features/home/pages/home/home').then((m) => m.Home),
    },
    {
        path: 'newTicketSale',
        loadComponent: () =>
            import('./features/generate/pages/new-ticket-buyer/new-ticket-buyer').then(
                (m) => m.NewTicketBuyer
            ),
    },
    {
        path: 'newProduct',
        loadComponent: () =>
            import('./features/generate/pages/new-product/new-product').then(
                (m) => m.NewProduct
            ),
    },
    {
        path: 'newDonation',
        loadComponent: () =>
            import('./features/generate/pages/new-donation/new-donation').then(
                (m) => m.NewDonation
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
    },
    {
        path: 'products',
        loadComponent: () =>
            import('./features/lists/pages/list-products/list-products').then(
                (m) => m.ListProducts
            ),
    },
    {
        path: 'donations',
        loadComponent: () =>
            import('./features/lists/pages/list-donations/list-donations').then(
                (m) => m.ListDonations
            ),
    }
];
