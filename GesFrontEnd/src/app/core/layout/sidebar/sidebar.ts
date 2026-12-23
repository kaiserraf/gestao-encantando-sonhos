import { Component, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import {
  LucideCircleUserRound,
  LucidePackagePlus,
  LucideLogOut,
  LucidePlus,
  LucideTicket,
  LucideUsersRound,
  LucidePackage,
  LucideHandHeart,
  LucideShoppingCartPlus
} from '@lucide/angular'

@Component({
  imports: [
    RouterLink,
    LucideCircleUserRound,
    LucideLogOut,
    LucideTicket,
    LucideUsersRound,
    LucidePlus,
    LucidePackagePlus,
    LucidePackage,
    LucideHandHeart,
    LucideShoppingCartPlus
],
  selector: 'app-sidebar',
  styleUrl: './sidebar.css',
  templateUrl: './sidebar.html',
})
export class Sidebar {
  private router = inject(Router);

  goToPage(){
    this.router.navigate(['/newTicketSale']);
  }

  logoImage: string = "sidebar-img/logo3.png";
  profileType: number = 0;
  userName: string = "Rafael Machado"
  userType: string = "Admin"
}
