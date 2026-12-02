import { Component } from '@angular/core';
import { IconComponent } from '../icons/icon.component';
import { RouterLink, RouterLinkActive } from '@angular/router';


@Component({
  imports: [IconComponent, RouterLink, RouterLinkActive],
  selector: 'app-sidebar',
  styleUrl: './sidebar.scss',
  templateUrl: './sidebar.html',
})
export class Sidebar { 
  private sizeIcon = 18;

}
