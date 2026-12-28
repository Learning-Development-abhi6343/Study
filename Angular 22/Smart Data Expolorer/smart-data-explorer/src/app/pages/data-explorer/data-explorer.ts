import { Component, DestroyRef, inject, signal, WritableSignal } from '@angular/core';
import { Subject, of, map, distinctUntilChanged, switchMap, tap, catchError, finalize, debounceTime } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { PostData, PostResponse } from '../../models/post.model';
import { Post } from '../../services/post';

interface PageRequest {
  search: string;
  cursor: string | null;
}

@Component({
  imports: [],
  selector: 'app-data-explorer',
  styleUrl: './data-explorer.css',
  templateUrl: './data-explorer.html',
})
export class DataExplorer {
  private postService: Post = inject<Post>(Post);
  private destroyRef: DestroyRef = inject<DestroyRef>(DestroyRef);

  posts: WritableSignal<PostData[]> = signal<PostData[]>([]);
  loading: WritableSignal<boolean> = signal<boolean>(false);
  error: WritableSignal<string> = signal<string>('');
  searchTerm: WritableSignal<string> = signal<string>('');
  nextCursor: WritableSignal<string | null> = signal<string | null>(null);
  hasMore: WritableSignal<boolean> = signal<boolean>(false);
  currentPage: WritableSignal<number> = signal<number>(1);
  // currentPage = signal(1);

  private cusrorHistory: (string | null)[] = [];
  private currentCursor: (string | null) = null;

  private searchSubject = new Subject<string>();
  private requestSubject = new Subject<PageRequest>();

  // debounceTime()
  constructor() {
    // Search pipeline: handles user input and avoids unnecessary API requests.
    this.searchSubject.pipe(
      // Waits for 300 milliseconds after the user stops typing.
      debounceTime(300),
      // Removes leading and trailing whitespace from the search value.
      map(value => value.trim()),
      // Emits only when the search value is different from the previous value.
      distinctUntilChanged(),
      // Automatically unsubscribes when the component is destroyed.
      takeUntilDestroyed(this.destroyRef),
    ).subscribe({
      next: (search) => {
        // Runs every time the Observable emits a new value
        this.searchTerm.set(search),
        this.cusrorHistory = [],
        this.currentPage.set(1),
        // Loads the first page of the filtered results.        
        this.loadPage(search, null);
      },
      error: (err) => {
        // Runs if an error occurs (halts the stream)
        console.error('Error:', err);
      },
      complete: () => {
        // Runs when the stream finishes emitting
        console.log('Stream complete');
      },
    });

    // API request pipeline: handles data fetching and response management.
    this.requestSubject.pipe(
      // Updates the loading state and clears any previous error.
      switchMap(request => {
        // Updates the loading state and clears any previous error.
        this.loading.set(true);
        this.error.set('');
        return this.postService.getPosts(request.search, request.cursor, 6).pipe(
          // Handles a successful API response and updates the UI signals.
          tap({
            next: response => {
              this.posts.set(response.data);
              this.nextCursor.set(response.nextCursor);
              this.hasMore.set(response.hasMore);
            },
            error: err => console.error('Request failed:', err),
            complete: () => console.log('Stream finished'),
          }),

          // Handles API errors and provides a fallback response.
          catchError(() => {
            this.error.set(
              'Unable to load posts. Please try again.'
            );
            this.posts.set([]);
            this.nextCursor.set(null);
            this.hasMore.set(false);

            // Returns an Observable with an empty response to keep the stream alive.
            return of<PostResponse>({
              data: [],
              nextCursor: null,
              hasMore: false,
            });
          }),

          // Executes when the request completes, errors, or is unsubscribed.
          // Resets the loading state regardless of how the request ends.
          finalize(() => {
            this.loading.set(false);
          })
        );
      }),

      // Automatically unsubscribes when the component is destroyed.
      takeUntilDestroyed(this.destroyRef),
    ).subscribe();

    this.loadPage('', null);
  }

  // Sends the search input value to the search pipeline.
  onSearch(value: string) {
    this.searchSubject.next(value);
  }

  // Sends a pagination request to the request pipeline.
  loadPage(search: string, cursor: string | null) {
    this.requestSubject.next({
      search,
      cursor,
    });
  }

  // Navigates to the next page using the next available cursor.
  nextPage() {
    // Prevents navigation when there are no more records or a request is in progress.
    if (!this.hasMore() || this.loading()) {
      return;
    }

    // Saves the current cursor so we can navigate back to this page.
    this.cusrorHistory.push(this.currentCursor);
    // Updates the cursor to fetch the next page.
    this.currentCursor = this.nextCursor();
    // Increments the current page number.
    this.currentPage.update(page => page + 1);

    // Loads the next page of records.
    this.loadPage(this.searchTerm(), this.currentCursor);
  }

  // Navigates to the previous page using the cursor history.
  previousPage() {
    // Prevents navigation when already on the first page or a request is in progress.
    if (this.currentPage() == 1 || this.loading()) {
      return;
    }

    // Retrieves the previous cursor from the history stack.
    const previousCursor = this.cusrorHistory.pop() ?? null;
    // Updates the current cursor.
    this.currentCursor = previousCursor;
    // Decrements the current page number.
    this.currentPage.update(page => page - 1);

     // Loads the previous page of records.
    this.loadPage(this.searchTerm(), previousCursor);
  }
}
