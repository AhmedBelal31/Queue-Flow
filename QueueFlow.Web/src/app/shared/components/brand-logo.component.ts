import { ChangeDetectionStrategy, Component, input } from '@angular/core';

@Component({
  selector: 'app-brand-logo',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <span class="inline-flex items-center gap-2.5 group select-none">
      <svg
        [attr.width]="size()"
        [attr.height]="size()"
        viewBox="0 0 64 64"
        fill="none"
        xmlns="http://www.w3.org/2000/svg"
        class="shrink-0 transition-transform duration-300 ease-out group-hover:scale-105 group-hover:-rotate-3 drop-shadow-xs"
      >
        <rect width="64" height="64" rx="16" fill="#1B4332" />
        <path
          d="M17 31C17 23.268 23.268 17 31 17C38.732 17 45 23.268 45 31C45 38.732 38.732 45 31 45C23.268 45 17 38.732 17 31Z"
          stroke="#FBF9F5"
          stroke-width="5.5"
        />
        <path
          d="M38.5 39.5L49 50"
          stroke="#FBF9F5"
          stroke-width="5.5"
          stroke-linecap="round"
        />
        <circle cx="48.5" cy="16.5" r="5.5" fill="#D96B43" />
      </svg>
      @if (showWordmark()) {
        <span class="text-xl font-extrabold tracking-tight text-[#1C1917]">
          Queue<span class="text-[#1B4332]">Flow</span>
        </span>
      }
    </span>
  `
})
export class BrandLogoComponent {
  readonly size = input<number>(36);
  readonly showWordmark = input<boolean>(true);
}
