import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { PostService } from '../../Services/post-service';
import { TruncatePipe } from '../../pipes/truncate-pipe';
import { RolePipe } from '../../pipes/role-pipe';

@Component({
  imports: [CommonModule, TruncatePipe, RolePipe],
  selector: 'app-pipes',
  styleUrl: './pipes.css',
  templateUrl: './pipes.html',
})
export class Pipes {
  constructor() {
    // this.user = null;
  }

  // title = 'angular 22 course';
  title = 'ANGULAR 22 COURSE';

  // Async pipe
  public postService = inject(PostService);

  posts = this.postService.getPosts();

  // Currency pipe
  price = 1999;

  // Date pipe
  today = new Date();

  // Decimal

  // I18nPlural
  items = 2;

  //I18nSelect
  gender = 'male';

  // JSON pipe
  user : {name:string; age:number; email:string} | null = {
    name: 'Sanvi',
    age: 10,
    email: 'saanvi@gmail.com'
  }
  
  // KeyValue

  // Lowercase

  // Percent
  discount = 0.25;

  // Slice

  // Titlecase

  // Signal with pipes
  cost = signal(4999);

  quantity = signal(2);
  total = computed(() => this.cost() * this.quantity());

  // Custom Pipe - Truncate
  description = signal('Angular 22 introduces many modern features that make Angular development simpler and more efficient.');

  employees = [
    {id: 1, name: 'Saanvi', role: 'developer'},
    {id: 2, name: 'Navya', role: 'designer'},
    {id: 3, name: 'Pooja', role: 'manager'},
  ];
}