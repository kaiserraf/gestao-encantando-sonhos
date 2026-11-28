import { Component } from '@angular/core';
import {LucideCircleUserRound, LucideLogOut, LucideTicket, LucideUsersRound} from '@lucide/angular'

@Component({
  imports: [LucideCircleUserRound, LucideLogOut, LucideTicket, LucideUsersRound],
  selector: 'app-sidebar',
  styleUrl: './sidebar.css',
  templateUrl: './sidebar.html',
})
export class Sidebar {
  logoImage: string = "sidebar-img/logo3.png";
  profileType: number = 0;
  userName: string = "Rafael Machado"
  userType: string = "Admin"
}
