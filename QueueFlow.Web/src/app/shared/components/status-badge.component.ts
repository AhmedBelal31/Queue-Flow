import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

@Component({
  selector: 'app-status-badge',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <span class="inline-flex items-center gap-1.5 rounded-full px-2.5 py-0.5 text-xs font-semibold tracking-wide" [class]="badgeClass()">
      <span class="h-1.5 w-1.5 rounded-full" [class]="dotClass()"></span>
      {{ status() }}
    </span>
  `
})
export class StatusBadgeComponent {
  readonly status = input.required<string>();

  readonly badgeClass = computed(() => {
    switch (this.status()) {
      case 'Open':
      case 'Confirmed':
      case 'Completed':
        return 'bg-[#E9F0EC] text-[#1B4332]';
      case 'Called':
      case 'InProgress':
        return 'bg-[#FCEEE8] text-[#C25832]';
      case 'Waiting':
      case 'Pending':
      case 'Paused':
        return 'bg-[#FEF3C7] text-[#92400E]';
      case 'Cancelled':
      case 'NoShow':
      case 'Expired':
      case 'Closed':
        return 'bg-[#FEE2E2] text-[#991B1B]';
      default:
        return 'bg-[#F4EFE6] text-[#78716C]';
    }
  });

  readonly dotClass = computed(() => {
    switch (this.status()) {
      case 'Open':
      case 'Confirmed':
      case 'Completed':
        return 'bg-[#1B4332]';
      case 'Called':
      case 'InProgress':
        return 'bg-[#D96B43]';
      case 'Waiting':
      case 'Pending':
      case 'Paused':
        return 'bg-[#D97706]';
      default:
        return 'bg-[#B91C1C]';
    }
  });
}
