import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { ApiError } from '../../../types/error';

@Component({
  selector: 'app-server-error',
  imports: [],
  templateUrl: './server-error.html',
  styleUrl: './server-error.css'
})
export class ServerError {
  private router = inject(Router);
  protected showDetails = false;
  protected error: ApiError;

  constructor(){
    const navigation = this.router.currentNavigation();
    this.error = navigation?.extras.state?.['error'];
  }

  toggleDetails(){
    this.showDetails = !this.showDetails;
  }

}
