import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './profile.html',
  styleUrls: ['./profile.css']
})
export class ProfileComponent implements OnInit {

  name = '';
  email = '';

  constructor(private router: Router) {}

  ngOnInit(): void {
    const token = localStorage.getItem('token');
    if (!token) {
      this.router.navigate(['/login']);
      return;
    }

    const payload = JSON.parse(atob(token.split('.')[1]));

    this.name = payload[
      'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'
    ];

    this.email = payload[
      'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'
    ];
  }

  logout() {
    localStorage.removeItem('token');
    this.router.navigate(['/login']);
  }
}
