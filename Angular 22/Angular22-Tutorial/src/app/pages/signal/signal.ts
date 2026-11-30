import { Component, computed, effect, inject, signal } from '@angular/core';
import { CartService } from '../../Services/cart-service';

@Component({
  imports: [],
  selector: 'app-signal',
  styleUrl: './signal.css',
  templateUrl: './signal.html',
})
export class Signal {

  cartService = inject(CartService);
  count = signal(0);

  // price = signal(100);
  // quantity = signal(2);
  // // total = computed(()=> this.price() * this.quantity());

  // isDiscountApplied = signal(false);

  // total = computed(()=> {
  //   if (this.isDiscountApplied()){
  //     return 0.9 * this.price() * this.quantity();
  //   }
  //   // console.log('Calculating total...');
  //   return this.price() * this.quantity()
  // });

  // theme = signal('light');

  // constructor() {
  //   effect(() => {
  //     // console.log(this.count());
  //     localStorage.setItem('theme', this.theme());
  //   });  
  // }
  
  // readonlyCount = this.count.asReadonly();

  // increment(){
  //   this.count.update(value => value + 1);
  // }

  // decrement(){
  //   this.count.update(value => value - 1);
  // }

  reset(){
    // this.total();
    // this.count.set(0);
    // this.price.set(200);
  }
}
