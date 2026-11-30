import { ChangeDetectionStrategy, Component, ɵAcxChangeDetectionStrategy } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-eager',
  styleUrl: './eager.css',
  templateUrl: './eager.html',
  changeDetection: ChangeDetectionStrategy.Eager
})
export class Eager {
  get renderCheck():string{
    console.log('EAGER: Template evaluated');
    return 'EAGER: I am checked whenever Angular checks my component';
  }
}
