import { Injectable } from '@angular/core';
import { CanDeactivate } from '@angular/router';
import { ConfirmModalService } from '../../shared/confirm-modal/confirm-modal.service';

export interface HasUnsavedChanges {
  hasUnsavedChanges(): boolean;
}

@Injectable({
  providedIn: 'root'
})
export class UnsavedChangesGuard implements CanDeactivate<HasUnsavedChanges> {
  constructor(private confirmModal: ConfirmModalService) {}

  canDeactivate(component: HasUnsavedChanges): boolean | Promise<boolean> {
    if (component.hasUnsavedChanges && component.hasUnsavedChanges()) {
      return this.confirmModal.confirm({
        title: 'Unsaved Changes',
        message: 'You have unsaved changes that will be lost if you leave this page. Do you want to continue?',
        confirmText: 'Leave page',
        cancelText: 'Stay on page',
        type: 'warning'
      });
    }
    return true;
  }
}
