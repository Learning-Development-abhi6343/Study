import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-data-binding',
  styleUrl: './data-binding.css',
  templateUrl: './data-binding.html',
})
export class DataBinding {
  name:string = "FED Learning";
  topic:string = "4 Types of Data Binding..!";
  image:string = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQBwZA4thgPcOXQdbkdQCcPPigJUKHB9uc8a6eTEqmD3A&s=10";
  
  onSubmitClick(){
    alert("Data Saved Successfully.");
  }

  onCountryChange(){
    alert("Country has changed.");
  }
}
