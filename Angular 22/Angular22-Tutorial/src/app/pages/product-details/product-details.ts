import { CommonModule } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';

@Component({
  imports: [RouterLink, CommonModule],
  selector: 'app-product-details',
  styleUrl: './product-details.css',
  templateUrl: './product-details.html',
})
export class ProductDetails { // implements OnInit {  
  private activatedRoute = inject(ActivatedRoute);

  // ngOnInit(): void {
  //     // throw new Error('Method not implemented.');

  //     // Reading route parameteres using routerLink
  //     this.activatedRoute.paramMap.subscribe(params => {
  //       const id = params.get('id');
  //       // console.log(id);

  //       // API call
  //     });
  // }

products = [
    { id: 1, name: 'Laptop', price: 55000, icon: '💻', description: 'Powerful laptop for work and entertainment.' },
    { id: 2, name: 'Smartphone', price: 25000, icon: '📱', description: 'Experience smart technology in your hands.' },
    { id: 3, name: 'Headphones', price: 3000, icon: '🎧', description: 'Enjoy immersive sound quality.' },
    { id: 4, name: 'Smart Watch', price: 5000, icon: '⌚', description: 'Track your daily activities with ease.' },
    { id: 5, name: 'Camera', price: 35000, icon: '📷', description: 'Capture your favorite moments.' },
    { id: 6, name: 'Keyboard', price: 2000, icon: '⌨️', description: 'A comfortable keyboard for everyday use.' }
  ];
  
  private routeParams = toSignal(
    this.activatedRoute.paramMap,
    { initialValue: this.activatedRoute.snapshot.paramMap }
  );

  product = computed(() => {
    const id = Number(this.routeParams().get('id'));
    return this.products.find(p => p.id === id);
  });


}
