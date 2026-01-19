import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';

import { Registercustomer } from '../../../services/registercustomer';
import { ARegister } from '../../models/registercustomer';

@Component({
  selector: 'app-registerpagecustomer',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './registerpagecustomer.html',
  styleUrls: ['./registerpagecustomer.css'],
})
export class Registerpagecustomer {

  aregister: ARegister = new ARegister();
  showPassword: boolean = false;

  constructor(
    private registerService: Registercustomer,
    private router: Router
  ) {}

  togglePassword() {
    this.showPassword = !this.showPassword;
  }

  register() {
    this.registerService.registerCustomer(this.aregister).subscribe({
      next: () => {
        alert('Registration successful!');
        this.router.navigate(['/home']);
      },
      error: (err) => {
        alert('Registration failed');
        console.error(err);
      }
    });
  }
}
