import { Component, inject } from '@angular/core';
import { IconComponent } from '../icons/icon.component';
import { AuthService } from '@app/core/services/auth.service';


@Component({
  imports: [IconComponent],
  selector: 'app-header',
  styleUrl: './header.scss',
  templateUrl: './header.html',
})
export class Header {
  nameUser = inject(AuthService).getName();

}
