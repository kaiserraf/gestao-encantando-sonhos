import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import {LucideCircleUserRound, LucideHome, LucideLogOut, LucidePlus, LucideTicket, LucideUsersRound} from '@lucide/angular'

@Component({
  imports: [LucideCircleUserRound, LucideLogOut, LucideTicket, LucideUsersRound, LucidePlus, LucideHome],
  selector: 'app-sidebar',
  styleUrl: './sidebar.css',
  templateUrl: './sidebar.html',
})
export class Sidebar {
  private router = inject(Router);

  goToPage(){
    this.router.navigate(['/newSale']);
  }

  logoImage: string = "sidebar-img/logo3.png";
  profileType: number = 0;
  userName: string = "Rafael Machado"
  userType: string = "Admin"
}
