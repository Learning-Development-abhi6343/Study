import { Component, signal } from '@angular/core';
import { DataBinding } from './data-binding/data-binding';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

@Component({
  // imports: [DataBinding, RouterOutlet],
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('Angular22-Tutorial');
}
