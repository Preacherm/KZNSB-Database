import { Injectable } from '@angular/core';
import { Subject, Observable } from 'rxjs';

export interface NotificationMessage {
  id: string;
  type: 'success' | 'error' | 'warning' | 'info';
  title: string;
  message: string;
  duration?: number;
  persistent?: boolean;
  actions?: NotificationAction[];
}

export interface NotificationAction {
  label: string;
  action: () => void;
  style?: 'primary' | 'secondary' | 'danger';
}

@Injectable({
  providedIn: 'root'
})
export class NotificationService {
  private notificationSubject = new Subject<NotificationMessage>();
  public notifications$ = this.notificationSubject.asObservable();

  private activeNotifications: NotificationMessage[] = [];

  constructor() {}

  success(title: string, message: string, options?: Partial<NotificationMessage>): string {
    return this.show({
      type: 'success',
      title,
      message,
      duration: 5000,
      ...options
    });
  }

  error(title: string, message: string, options?: Partial<NotificationMessage>): string {
    return this.show({
      type: 'error',
      title,
      message,
      duration: 0, // Error messages persist until dismissed
      persistent: true,
      ...options
    });
  }

  warning(title: string, message: string, options?: Partial<NotificationMessage>): string {
    return this.show({
      type: 'warning',
      title,
      message,
      duration: 7000,
      ...options
    });
  }

  info(title: string, message: string, options?: Partial<NotificationMessage>): string {
    return this.show({
      type: 'info',
      title,
      message,
      duration: 5000,
      ...options
    });
  }

  private show(notification: Partial<NotificationMessage>): string {
    const id = this.generateId();
    const completeNotification: NotificationMessage = {
      id,
      type: 'info',
      title: '',
      message: '',
      duration: 5000,
      persistent: false,
      ...notification
    };

    this.activeNotifications.push(completeNotification);
    this.notificationSubject.next(completeNotification);

    // Auto-dismiss if duration is set and not persistent
    if (completeNotification.duration && completeNotification.duration > 0 && !completeNotification.persistent) {
      setTimeout(() => {
        this.dismiss(id);
      }, completeNotification.duration);
    }

    return id;
  }

  dismiss(id: string): void {
    this.activeNotifications = this.activeNotifications.filter(n => n.id !== id);
  }

  dismissAll(): void {
    this.activeNotifications = [];
  }

  getActiveNotifications(): NotificationMessage[] {
    return [...this.activeNotifications];
  }

  private generateId(): string {
    return Date.now().toString(36) + Math.random().toString(36).substr(2);
  }

  // Utility methods for common scenarios
  userCreated(userName: string): string {
    return this.success(
      'User Created',
      `${userName} has been successfully created and will receive login credentials via email.`,
      {
        actions: [
          {
            label: 'View User',
            action: () => {
              // Navigate to user profile - implement as needed
              console.log('Navigate to user profile');
            },
            style: 'primary'
          }
        ]
      }
    );
  }

  userUpdated(userName: string): string {
    return this.success(
      'User Updated',
      `${userName}'s profile has been successfully updated.`
    );
  }

  userDeactivated(userName: string): string {
    return this.warning(
      'User Deactivated',
      `${userName} has been deactivated and can no longer access the system.`
    );
  }

  userActivated(userName: string): string {
    return this.success(
      'User Activated',
      `${userName} has been activated and can now access the system.`
    );
  }

  passwordReset(userName: string): string {
    return this.info(
      'Password Reset',
      `A new password has been generated for ${userName}. They will receive it via email.`
    );
  }

  validationError(errors: string[]): string {
    return this.error(
      'Validation Error',
      `Please correct the following errors: ${errors.join(', ')}`
    );
  }

  networkError(): string {
    return this.error(
      'Connection Error',
      'Unable to connect to the server. Please check your internet connection and try again.',
      {
        actions: [
          {
            label: 'Retry',
            action: () => {
              window.location.reload();
            },
            style: 'primary'
          }
        ]
      }
    );
  }

  permissionDenied(): string {
    return this.error(
      'Access Denied',
      'You do not have permission to perform this action. Contact your administrator if you believe this is an error.'
    );
  }
}