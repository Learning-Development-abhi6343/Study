import { afterEveryRender, afterNextRender, Component, DestroyRef, inject, input, OnChanges, OnInit, signal, SimpleChanges } from '@angular/core';
import { Eager } from '../eager/eager';
import { Onpush } from '../onpush/onpush';

@Component({
  imports: [Eager, Onpush],
  selector: 'app-lifecycle',
  styleUrl: './lifecycle.css',
  templateUrl: './lifecycle.html',
})
export class Lifecycle implements OnChanges, OnInit {
  constructor() {
    console.log('1. Inside constructor');

    // Both are render callbacks not lifecycle hooks
    afterNextRender(()=> {
      console.log('First render completed');
    });

    afterEveryRender(()=> {
      console.log('Angular render completed');
    });

    this.destroyRef.onDestroy(() => {
      console.log('Component destroyed!');
    })
  }

  // 1. ngOnChanges
  name = input('');
  ngOnChanges(changes: SimpleChanges): void {
    // throw new Error('Method not implemented.');
    console.log('1. ngOnChanges called', changes['name']);
  }

  // 2. ngOnInIt
  ngOnInit(): void {
    // throw new Error('Method not implemented.');
    console.log('2. ngOnInOt called');    
  }

  // 3. ngDoCheck
  ngDoCheck(): void {
    console.log('3. ngDoCheck called');    
  }

  // 4. ngAfterContentInIt
  ngAfterContentInIt(): void {
    console.log('4. ngAfterContentInIt called');   // <ng-content> 
  }

  // 5. ngAfterContentChecked
  ngAfterContentChecked(): void {
    console.log('5. ngAfterContentChecked called');    
  }

  // 6. ngAfterViewInIt
  ngAfterViewInIt(): void {
    console.log('6. ngAfterViewInIt called');    
  }

  // 7. ngAfterViewChecked
  ngAfterViewChecked(): void {
    console.log('7. ngAfterViewChecked called');    
  }

  // afterNextRender() and afterEveryRender()
  counter = signal(0);

  // 8. ngOnDestroy
  ngOnDestroy(): void {
    console.log('8. ngOnDestroy called');    
  }

  private destroyRef = inject(DestroyRef);





}
