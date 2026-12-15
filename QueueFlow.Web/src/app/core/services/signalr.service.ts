import { Injectable, inject, signal } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { Subject } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AppNotification } from '../models/api-response.model';
import { AuthService } from './auth.service';
import { ToastService } from './toast.service';

@Injectable({ providedIn: 'root' })
export class SignalRService {
  private readonly auth = inject(AuthService);
  private readonly toast = inject(ToastService);

  private connection: signalR.HubConnection | null = null;
  readonly isConnected = signal(false);

  readonly notification$ = new Subject<AppNotification>();
  readonly ticketCalled$ = new Subject<unknown>();
  readonly queueStatusChanged$ = new Subject<unknown>();

  async start(): Promise<void> {
    if (this.connection || !this.auth.token()) return;

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(environment.hubUrl, {
        accessTokenFactory: () => this.auth.token() ?? ''
      })
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.Warning)
      .build();

    this.connection.on('ReceiveNotification', (payload: AppNotification) => {
      this.notification$.next(payload);
      this.toast.info(payload.title, payload.message);
    });

    this.connection.on('TicketCalled', (payload: unknown) => {
      this.ticketCalled$.next(payload);
    });

    this.connection.on('QueueStatusChanged', (payload: unknown) => {
      this.queueStatusChanged$.next(payload);
    });

    this.connection.onreconnected(() => this.isConnected.set(true));
    this.connection.onclose(() => this.isConnected.set(false));

    try {
      await this.connection.start();
      this.isConnected.set(true);
    } catch {
      this.isConnected.set(false);
    }
  }

  async joinQueueGroup(queueId: string): Promise<void> {
    if (this.connection?.state === signalR.HubConnectionState.Connected) {
      await this.connection.invoke('JoinQueueGroup', queueId);
    }
  }

  async leaveQueueGroup(queueId: string): Promise<void> {
    if (this.connection?.state === signalR.HubConnectionState.Connected) {
      await this.connection.invoke('LeaveQueueGroup', queueId);
    }
  }

  async stop(): Promise<void> {
    if (this.connection) {
      await this.connection.stop();
      this.connection = null;
      this.isConnected.set(false);
    }
  }
}
