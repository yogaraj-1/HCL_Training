import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-demo',
  styleUrl: './demo.css',
  templateUrl: './demo.html',
})
export class Demo {
   name : string ='Rajadurai';
   age : number = 25;
   arr : string[] = ['Angular', 'React', 'Vue', 'Svelte'];
   data : any = {name: 'Rajadurai', age: 25, city: 'Chennai'};
}
