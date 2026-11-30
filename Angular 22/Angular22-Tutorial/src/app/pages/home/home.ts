import { Component, ViewChild, ElementRef, WritableSignal, signal } from '@angular/core';
import { Profile } from '../profile/profile';
import { TextStyle } from '../../text-style';
import { RouterLink } from '@angular/router';

@Component({
  imports: [Profile, TextStyle, RouterLink],
  selector: 'app-home',
  styleUrl: './home.css',
  templateUrl: './home.html',
})
export class Home {
  // count: WritableSignal<number> = signal(0)
  // count = signal(0);

  // setCount(){
  //   this.count.set(10);
  // }

  // updateCount(){
  //   this.count.update(value => value + 1);
  // }
  
  // console.log(this.count());

  // name = signal('abc');
  // isLoggedIn = signal(true);
  // item = signal<string[]>([]);
  // user = signal({
  //   nam: 'John',
  //   age: 40
  // });

  // title = 'Home Component';
  // price = 500;
  // quantity = 2;

  // @ViewChild('email') email! : ElementRef;
  // getMessage(){
  //   return 'Example of Template Expressions';
  // }

  // showMessage(event: Event){
  //   // console.log(event);
  //   console.log(event.target);
  // }

  // showMessage(name: string){
  //   // console.log(event);
  //   console.log(name);
  // }

  // getValue(event: Event){
  //   const value =(event.target as HTMLInputElement).value;
  //   console.log(value);
  // }

  // keyPressed(event: KeyboardEvent){
  //   console.log(event.key);
  // }

  // search(){
  //   console.log("inside search");
  // }

  // ShowName(value: string){
  //   console.log(value);
  // }

  // focusInput(){
  //   this.email.nativeElement.focus();
  // }


  showAnimationMsg = signal(false);
  toggleMsg(){
    this.showAnimationMsg.update(value => !value);
  }


}
