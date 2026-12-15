import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AccountService } from '../../core/services/account-service';

@Component({
  selector: 'app-nav',
  imports : [FormsModule],
  styleUrl: './nav.css',
  templateUrl: './nav.html',
})
export class Nav {
  protected creds: any = {}
  protected accountService = inject(AccountService)

  login()
  {
    this.accountService.login(this.creds).subscribe({
      next: results => {
        console.log(results)
        this.creds = {};
      },
      error: error=> alert(error.message)      
    })
  }

  logout()
  {
    this.accountService.logout();
  }
}
