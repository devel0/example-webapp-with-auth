import { ChangeDetectorRef, inject, Injectable } from '@angular/core';
import { BehaviorSubject, firstValueFrom } from 'rxjs';

export interface SnackNfo {
  matIcon?: string,
  title: string,
  message?: string,
  className: string | null,
  mouseInside?: boolean
}

@Injectable({
  providedIn: 'root'
})
export class SnackService {
  private snacks = new BehaviorSubject<SnackNfo[]>([])
  snacks$ = this.snacks.asObservable()

  constructor() {

  }

  show(props: { title: string, message?: string, duration?: number, className?: string, matIcon?: string }) {
    const { title, message, duration, className, matIcon } = props

    this.snacks.next([...this.snacks.value, {
      title,
      message,
      className: className ?? null,
      matIcon
    }])

    setTimeout(async () => {
      const q = await firstValueFrom(this.snacks$)

      if (q.length > 0) {
        const snack = q[0]
        if (snack.mouseInside) return
      }

      q.shift()

      this.snacks.next(q)
    }, duration ?? 3000)
  }

  async removeAsync(snack: SnackNfo) {
    const q = await firstValueFrom(this.snacks)

    const idx = q.indexOf(snack)
    if (idx !== -1) {
      q.splice(idx, 1)
      this.snacks.next(q)
    }
  }

  showError(title: string, message?: string, duration = 3000) {
    this.show({ title, message, duration, className: 'snack-error', matIcon: 'dangerous' })
  }

  showWarning(title: string, message?: string, duration = 3000) {
    this.show({ title, message, duration, className: 'snack-warning', matIcon: 'warning' })
  }

  showInfo(title: string, message?: string, duration = 2000) {
    this.show({ title, message, duration, className: 'snack-info', matIcon: 'info' })
  }

  showSuccess(title: string, message?: string, duration = 2000) {
    this.show({ title, message, duration, className: 'snack-success', matIcon: 'check_circle' })
  }

}
