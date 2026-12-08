import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
@Component({
  selector: 'app-home',
  imports: [FormsModule],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {
  productName = 'Laptop';
  price = 55000;
  quantity = 2;
  isDisabled = false;
imageUrl = 'https://placehold.co/200x120';
message = '';
ngOnInit(): void {
    console.log('Home component initialized!');
  }
  ngOnDestroy(): void {
    console.log('Home component destroyed!');
  }
buyProduct() {
  this.message = 'Product added successfully!';
}
count = 0;

increaseCount() {
  this.count++;
}
}