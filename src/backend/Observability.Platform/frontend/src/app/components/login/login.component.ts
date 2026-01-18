import { Component } from '@angular/core';
import { AuthService } from '../services/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent {
  username = '';
  password = '';
  loading = false;
  error: string | null = null;
  hidePassword = true;

  constructor(private authService: AuthService, private router: Router) { }

  login(): void {
    if (!this.username || !this.password) {
      this.error = 'Username and password are required';
      return;
    }

    this.loading = true;
    this.error = null;

    this.authService.login(this.username, this.password).subscribe({
      next: () => {
        this.loading = false;
        this.router.navigate(['/dashboard']);
      },
      error: (err) => {
        this.loading = false;
        this.error = 'Invalid credentials';
        console.error(err);
      }
    });
  }

  togglePasswordVisibility(): void {
    this.hidePassword = !this.hidePassword;
  }

  // Demo credentials
  demoAdmin(): void {
    this.username = 'admin';
    this.password = 'admin123';
    this.login();
  }

  demoOperator(): void {
    this.username = 'operator';
    this.password = 'operator123';
    this.login();
  }
}
