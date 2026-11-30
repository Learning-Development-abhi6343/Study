import { Component, inject, signal, viewChild } from '@angular/core';
import { Child } from '../child/child';
import { CartService } from '../../Services/cart-service';

@Component({
  imports: [Child],
  selector: 'app-parent',
  styleUrl: './parent.css',
  templateUrl: './parent.html',
})
export class Parent {
  child = viewChild.required(Child);

  changeChildMessage(){
    this.child().showMessage();
  }

  resetChildMessage(){
    this.child().resetMessage();
  }

  cartService = inject(CartService);
  username = 'Vishal';
  quantity = 3;

  parentQuantity = 1;
  updateQuantity(value: number){
    this.parentQuantity = value;
  }

  // userName= 'Peter'; // 'Angular22_signal';
  // quantity = signal(1);
  
  // handleSave(){
  //   console.log('Saved event occured from child');    
  // }

  // handleSelection(user: string){
  //   console.log(user);    
  // }
}
