import {
  ApplicationRef,
  ComponentRef,
  EnvironmentInjector,
  Injectable,
  createComponent
} from '@angular/core';
import { PasswordResetModalComponent } from './password-reset-modal.component';

export interface PasswordResetModalOptions {
  userName: string;
}

export interface PasswordResetResultOptions {
  userName: string;
  password: string;
  message?: string;
}

@Injectable({
  providedIn: 'root'
})
export class PasswordResetModalService {
  private componentRef: ComponentRef<PasswordResetModalComponent> | null = null;

  constructor(
    private appRef: ApplicationRef,
    private injector: EnvironmentInjector
  ) {}

  open(options: PasswordResetModalOptions): Promise<string | null> {
    return new Promise<string | null>((resolve) => {
      const instance = this.createModal();
      instance.mode = 'form';
      instance.userName = options.userName;
      instance.visible = true;

      instance.confirmed.subscribe((password) => {
        this.destroyModal();
        resolve(password);
      });

      instance.cancelled.subscribe(() => {
        this.destroyModal();
        resolve(null);
      });

      this.attachModal();
    });
  }

  showResult(options: PasswordResetResultOptions): Promise<void> {
    return new Promise<void>((resolve) => {
      const instance = this.createModal();
      instance.mode = 'result';
      instance.userName = options.userName;
      instance.password = options.password;
      instance.message = options.message || 'Password reset successfully.';
      instance.visible = true;

      instance.cancelled.subscribe(() => {
        this.destroyModal();
        resolve();
      });

      this.attachModal();
    });
  }

  private createModal(): PasswordResetModalComponent {
    this.destroyModal();

    this.componentRef = createComponent(PasswordResetModalComponent, {
      environmentInjector: this.injector
    });

    return this.componentRef.instance;
  }

  private attachModal(): void {
    if (!this.componentRef) return;

    this.appRef.attachView(this.componentRef.hostView);
    document.body.appendChild(this.componentRef.location.nativeElement);
  }

  private destroyModal(): void {
    if (this.componentRef) {
      this.appRef.detachView(this.componentRef.hostView);
      this.componentRef.destroy();
      this.componentRef = null;
    }
  }
}
