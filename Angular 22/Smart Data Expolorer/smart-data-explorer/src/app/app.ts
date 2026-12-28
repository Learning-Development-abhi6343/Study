import { Component, signal } from '@angular/core';
import { RouterOutlet, RouterLinkWithHref, RouterLinkActive, RouterLink } from '@angular/router';
import { DataExplorer } from './pages/data-explorer/data-explorer';

@Component({
  imports: [RouterOutlet, DataExplorer, RouterLink, RouterLinkActive],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('smart-data-explorer');
}
