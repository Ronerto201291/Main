import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent {
  title = 'Observability Platform';
  isLoggedIn = false;

  logout() {
    localStorage.removeItem('access_token');
    this.isLoggedIn = false;
  }
}
