import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Shopping } from '../../Services/shopping';
import { CommonModule, CurrencyPipe } from '@angular/common';

@Component({
  imports: [RouterLink, CommonModule],
  selector: 'app-products',
  styleUrl: './products.css',
  templateUrl: './products.html',
})
export class Products {//implements OnInit{
  // private shoppingService = inject(Shopping);
  // addProducts(){
  //   this.shoppingService.addToCart();
  // }
  // private router = inject(Router);
  // private activatedRoute = inject(ActivatedRoute);

  // Reading Query parameters using routerLink
  // ngOnInit(): void {
  //   this.activatedRoute.queryParamMap.subscribe(params => {
  //     const category = params.get('category');
  //     const sort = params.get('sort');

  //     console.log(category);
  //     console.log(sort);
  //   });
  // }

  
  // Passing the route parameters using navigate
  // viewDetails(productId:number){
  //   this.router.navigate(['/pages/product-details', productId]);
  //   // console.log(productId);
  // }

  // Passing the query parameters using navigate
  // viewDetails(category:string){
  //   this.router.navigate(['/pages/product', {queryParams:{category : category} }]);
  //   console.log(category);
  // }


  products = signal([
    { id: 1, name: 'Laptop', price: 55000, icon: '💻' },
    { id: 2, name: 'Smartphone', price: 25000, icon: '📱' },
    { id: 3, name: 'Headphones', price: 3000, icon: '🎧' },
    { id: 4, name: 'Smart Watch', price: 5000, icon: '⌚' },
    { id: 5, name: 'Camera', price: 35000, icon: '📷' },
    { id: 6, name: 'Keyboard', price: 2000, icon: '⌨️' }
  ]);
}
