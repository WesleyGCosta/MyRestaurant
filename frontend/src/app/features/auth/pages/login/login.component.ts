import { Component } from '@angular/core';
import { ContainerAdminComponent } from '../../components/container/container-admin.component';
import { ButtonComponent } from '../../../../shared/button/button.component';

@Component({
  imports: [ContainerAdminComponent, ButtonComponent],
  selector: 'app-login',
  styleUrl: './login.component.scss',
  templateUrl: './login.component.html',
})
export class LoginComponent { }
