import { Component, inject } from '@angular/core';
import { AccountService } from '../../core/services/account-service';

@Component({
  imports: [],
  selector: 'app-admin',
  styleUrl: './admin.css',
  templateUrl: './admin.html',
})
export class Admin {
  protected accountService = inject(AccountService);
  activeTab = 'photos';
  tabs = [
    {label: 'Photo moderation', value: 'photos'},
    {label: 'User management', value: 'roles'}
  ]

  setTab(tab: string) {
    this.activeTab = tab;
  }
}
