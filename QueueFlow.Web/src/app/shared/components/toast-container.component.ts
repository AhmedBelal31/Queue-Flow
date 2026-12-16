import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-toast-container',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="fixed bottom-5 end-5 z-50 flex flex-col gap-2.5 max-w-sm w-full pointer-events-none">
      @for (toast of toastService.toasts(); track toast.id) {
        <div
          class="animate-scale-pop pointer-events-auto rounded-2xl border px-4 py-3 shadow-xl backdrop-blur-md transition-all flex items-start justify-between gap-3"
          [class]="toast.type === 'success'
            ? 'bg-[#FFFFFF] border-[#1B4332]/25 text-[#1C1917]'
            : toast.type === 'error'
              ? 'bg-[#FFFFFF] border-[#B91C1C]/30 text-[#1C1917]'
              : 'bg-[#1B4332] border-[#1B4332] text-[#FBF9F5]'"
        >
          <div class="flex items-start gap-2.5">
            <span
              class="mt-1 h-2.5 w-2.5 rounded-full shrink-0"
              [class]="toast.type === 'success'
                ? 'bg-[#15803D]'
                : toast.type === 'error'
                  ? 'bg-[#B91C1C]'
                  : 'bg-[#D96B43]'"
            ></span>
            <div>
              <p class="text-sm font-semibold leading-tight">{{ toast.title }}</p>
              @if (toast.message) {
                <p class="mt-0.5 text-xs opacity-80 leading-relaxed">{{ toast.message }}</p>
              }
            </div>
          </div>
          <button
            type="button"
            (click)="toastService.dismiss(toast.id)"
            class="text-xs opacity-60 hover:opacity-100 cursor-pointer px-1"
            aria-label="Dismiss"
          >✕</button>
        </div>
      }
    </div>
  `
})
export class ToastContainerComponent {
  readonly toastService = inject(ToastService);
}
