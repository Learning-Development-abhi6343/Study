import { ChangeDetectionStrategy, Component, computed, signal, ɵAcxChangeDetectionStrategy } from '@angular/core';
import { AngularForms } from '../angular-forms/angular-forms';
import { PristineChangeEvent } from '@angular/forms';

@Component({
  imports: [AngularForms],
  selector: 'app-performance-optimization',
  styleUrl: './performance-optimization.css',
  templateUrl: './performance-optimization.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PerformanceOptimization {
  // @for Control Flow Block with track

  users = signal([
    { id: 1, name: 'John' },
    { id: 2, name: 'Bob' },
    { id: 3, name: 'Peter' },
  ]);

  addUser() {
    this.users.update(users => [
      { id: 4, name: 'Mike' },
      ...users
    ]);
  }

  // Signals and Computed Values
  count = signal(1);
  doubleCount = computed(() => this.count() * 2);

  // Avoid Unnecessary Computations

  products = signal<any[]>([
    {id: 1, name: 'Laptop', price: 50000},
    {id: 2, name: 'Mobile', price: 20000},
    {id: 3, name: 'Headphones', price: 3000},
  ]);

  // calculateTotal(){
  //   this.products().reduce(
  //     (sum, product) => sum + product.price,
  //     0
  //   )
  // }

  total = computed(() =>{
    this.products().reduce(
      (sum, product) => sum + product.price,
      0
    )
  });
}
