import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { defer } from 'rxjs';

@Component({
  imports: [RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  likeCount = signal(0);

  onLike() {
    this.likeCount.update(count => count + 1);
  }

  // @defer(hydrate on viewport){ // idle // interaction // hover // immediate // time(5s) // when // never
  //   <app-comments/>
  // }
}
