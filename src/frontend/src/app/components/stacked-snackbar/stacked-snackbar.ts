import { Component, Input } from '@angular/core';
import { SnackNfo, SnackService } from '../../services/snack-service';
import { MatIconModule } from "@angular/material/icon";
import { BasicModule } from '../../modules/basic/basic-module';

@Component({
  selector: 'app-stacked-snackbar',
  imports: [
    BasicModule,
    MatIconModule],
  templateUrl: './stacked-snackbar.html',
  styleUrl: './stacked-snackbar.scss'
})
export class StackedSnackbar {  
  constructor(public snackService: SnackService) {
  }

  snackClasses(snack: SnackNfo) {
    const res = ['snackbar-item', snack.className]

    if (snack.mouseInside === true)
      res.push('snackbar-item-highlight')

    return res
  }

  insideTimer: number | null = null

  snackMouseEntered(snack: SnackNfo) {
    if (this.insideTimer != null) {
      clearTimeout(this.insideTimer)
      this.insideTimer = null
    }
    snack.mouseInside = true    
  }

  snackMouseLeave(snack: SnackNfo) {
    this.insideTimer = setTimeout(async () => {
      await this.snackService.removeAsync(snack)
    }, 5000)
    snack.mouseInside = false    
  }

}
