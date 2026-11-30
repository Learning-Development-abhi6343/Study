import { Directive, ElementRef, HostBinding, inject } from '@angular/core';

@Directive({
  selector: '[appTextStyle]',
  standalone: true,
})
export class TextStyle {
  private el = inject(ElementRef);

  constructor(){
    this.el.nativeElement.style.color = 'orange';
    this.el.nativeElement.style.fontWeight = 'bold';
  }
}
