import { ChangeDetectionStrategy, Component, input, ɵAcxChangeDetectionStrategy } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-onpush',
  styleUrl: './onpush.css',
  templateUrl: './onpush.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Onpush {
  count = input(0);
  
  get renderCheck():string{
    console.log('ONPUSH: Template evaluated');
    return 'ONPUSH: I am checked initially and skipped whenno relevant changes occur';
  }
}
