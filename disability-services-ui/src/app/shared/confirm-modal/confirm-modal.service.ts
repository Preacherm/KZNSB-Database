import {
  Injectable,
  ApplicationRef,
  ComponentRef,
  createComponent,
  EnvironmentInjector
} from '@angular/core';
import { ConfirmModalComponent } from './confirm-modal.component';

export interface ConfirmModalOptions {
  title?: string;
  message?: string;
  confirmText?: string;
  cancelText?: string;
  type?: 'warning' | 'danger' | 'info' | 'success';
}

@Injectable({
  providedIn: 'root'
})
export class ConfirmModalService {
  private componentRef: ComponentRef<ConfirmModalComponent> | null = null;

  constructor(
    private appRef: ApplicationRef,
    private injector: EnvironmentInjector
  ) {}

  confirm(options: ConfirmModalOptions = {}): Promise<boolean> {
    return new Promise<boolean>((resolve) => {
      // Clean up any existing modal
      this.destroyModal();

      // Create the component
      this.componentRef = createComponent(ConfirmModalComponent, {
        environmentInjector: this.injector
      });

      const instance = this.componentRef.instance;
      instance.title = options.title ?? 'Unsaved Changes';
      instance.message = options.message ?? 'You have unsaved changes. Are you sure you want to leave this page?';
      instance.confirmText = options.confirmText ?? 'Yes, leave';
      instance.cancelText = options.cancelText ?? 'Stay';
      instance.type = options.type ?? 'warning';
      instance.visible = true;

      instance.confirmed.subscribe(() => {
        this.destroyModal();
        resolve(true);
      });

      instance.cancelled.subscribe(() => {
        this.destroyModal();
        resolve(false);
      });

      // Attach to the DOM
      this.appRef.attachView(this.componentRef.hostView);
      document.body.appendChild(this.componentRef.location.nativeElement);
    });
  }

  private destroyModal(): void {
    if (this.componentRef) {
      this.appRef.detachView(this.componentRef.hostView);
      this.componentRef.destroy();
      this.componentRef = null;
    }
  }
}
