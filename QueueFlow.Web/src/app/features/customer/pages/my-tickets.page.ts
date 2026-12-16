import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { SignalRService } from '../../../core/services/signalr.service';
import { ToastService } from '../../../core/services/toast.service';
import { StatusBadgeComponent } from '../../../shared/components/status-badge.component';
import { TranslatePipe } from '../../../shared/pipes/translate.pipe';
import { TicketItem } from '../../provider/models/provider.models';
import { ProviderWorkspaceService } from '../../provider/services/provider-workspace.service';

@Component({
  selector: 'app-customer-tickets-page',
  standalone: true,
  imports: [DatePipe, StatusBadgeComponent, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="space-y-6">
      <div class="flex items-end justify-between">
        <div>
          <p class="text-xs font-bold uppercase tracking-widest text-[#D96B43]">{{ 'nav.myTickets' | t }}</p>
          <h1 class="text-3xl font-extrabold text-[#1C1917] mt-1">{{ 'tickets.title' | t }}</h1>
        </div>
        <button type="button" (click)="load()" class="rounded-xl border border-[#EAE5DC] bg-white px-4 py-2 text-xs font-semibold hover:border-[#1B4332] cursor-pointer">
          {{ 'common.refresh' | t }}
        </button>
      </div>

      @if (tickets().length === 0) {
        <div class="rounded-2xl border border-dashed border-[#EAE5DC] bg-white p-12 text-center text-sm text-[#78716C]">
          {{ 'tickets.noTickets' | t }}
        </div>
      } @else {
        <div class="grid md:grid-cols-2 gap-5">
          @for (t of tickets(); track t.id) {
            <div
              class="card-interactive animate-scale-pop rounded-3xl border bg-[#FFFFFF] p-6 space-y-4"
              [class]="t.status === 'Called' ? 'border-[#D96B43] ring-2 ring-[#D96B43]/25 shadow-lg' : 'border-[#EAE5DC]'"
            >
              <div class="flex items-start justify-between">
                <div>
                  <p class="text-xs font-semibold text-[#78716C]">{{ t.queueName }}</p>
                  <p class="text-4xl font-extrabold text-[#1B4332] tabular-nums mt-1">#{{ t.ticketNumber }}</p>
                </div>
                <app-status-badge [status]="t.status" />
              </div>

              @if (t.status === 'Waiting') {
                <div class="grid grid-cols-2 gap-3 rounded-2xl bg-[#FBF9F5] border border-[#EAE5DC] p-4">
                  <div>
                    <p class="text-xs text-[#78716C]">{{ 'tickets.peopleAhead' | t }}</p>
                    <p class="text-xl font-extrabold text-[#1C1917] tabular-nums">{{ t.peopleAhead }}</p>
                  </div>
                  <div>
                    <p class="text-xs text-[#78716C]">{{ 'tickets.estWait' | t }}</p>
                    <p class="text-xl font-extrabold text-[#D96B43] tabular-nums">~{{ t.estimatedWaitMinutes }} {{ 'common.minutes' | t }}</p>
                  </div>
                </div>
                <button
                  type="button"
                  (click)="cancel(t.id)"
                  class="w-full rounded-xl border border-[#EAE5DC] py-2 text-xs font-semibold text-[#991B1B] hover:bg-[#FEE2E2]/40 cursor-pointer"
                >
                  {{ 'tickets.cancelTicket' | t }}
                </button>
              } @else if (t.status === 'Called') {
                <div class="rounded-2xl bg-[#FCEEE8] border border-[#D96B43]/30 p-4 text-sm font-semibold text-[#C25832]">
                  {{ 'tickets.yourTurn' | t }}
                </div>
              }

              <p class="text-[11px] text-[#78716C]">{{ 'tickets.issued' | t }} {{ t.createdAt | date:'short' }}</p>
            </div>
          }
        </div>
      }
    </div>
  `
})
export class CustomerTicketsPage implements OnInit {
  private readonly service = inject(ProviderWorkspaceService);
  private readonly signalR = inject(SignalRService);
  private readonly toast = inject(ToastService);

  readonly tickets = signal<TicketItem[]>([]);

  ngOnInit(): void {
    this.load();
    this.signalR.ticketCalled$.subscribe(() => this.load());
    this.signalR.notification$.subscribe(() => this.load());
  }

  load(): void {
    this.service.getMyTickets().subscribe((list) => {
      this.tickets.set(list);
      list.forEach((t) => void this.signalR.joinQueueGroup(t.queueId));
    });
  }

  cancel(id: string): void {
    this.service.cancelTicket(id).subscribe(() => {
      this.toast.info('Ticket cancelled');
      this.load();
    });
  }
}
